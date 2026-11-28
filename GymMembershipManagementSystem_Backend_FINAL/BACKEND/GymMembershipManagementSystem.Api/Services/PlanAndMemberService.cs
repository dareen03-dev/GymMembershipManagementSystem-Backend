using GymMembershipManagementSystem.Api.Data;
using GymMembershipManagementSystem.Api.DTOs;
using GymMembershipManagementSystem.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GymMembershipManagementSystem.Api.Services;

internal static class AmmanTime
{
    private static readonly TimeZoneInfo AmmanZone = ResolveZone();

    private static TimeZoneInfo ResolveZone()
    {
        foreach (var id in new[] { "Asia/Amman", "Jordan Standard Time" })
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
            catch (TimeZoneNotFoundException) { }
            catch (InvalidTimeZoneException) { }
        }
        return TimeZoneInfo.CreateCustomTimeZone("Asia/Amman", TimeSpan.FromHours(3), "Amman Time", "Amman Time");
    }

    public static DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, AmmanZone);
    public static DateTime Today => Now.Date;
}

public class PlanService : IPlanService
{
    private readonly GymDbContext _db;

    public PlanService(GymDbContext db) => _db = db;

    public async Task<List<MembershipPlanDto>> GetAllPlansAsync(bool includeUnavailable = true)
    {
        var query = _db.MembershipPlans.AsNoTracking();
        if (!includeUnavailable)
        {
            query = query.Where(p => p.IsAvailable);
        }

        var plans = await query.OrderBy(p => p.Price).ToListAsync();
        return plans.Select(MapPlanDto).ToList();
    }

    public async Task<MembershipPlanDto> GetPlanByIdAsync(int planId)
    {
        var plan = await _db.MembershipPlans.AsNoTracking().FirstOrDefaultAsync(p => p.PlanId == planId)
            ?? throw new KeyNotFoundException($"Membership plan #{planId} was not found.");
        return MapPlanDto(plan);
    }

    public async Task<MembershipPlanDto> CreatePlanAsync(UpsertPlanRequest request)
    {
        var code = request.PlanCode.Trim().ToUpperInvariant();
        var exists = await _db.MembershipPlans.AnyAsync(p => p.PlanName == request.PlanName.Trim() || p.PlanCode == code);
        if (exists)
        {
            throw new InvalidOperationException("A membership plan with this name or code already exists.");
        }

        var plan = new MembershipPlan
        {
            PlanName = request.PlanName.Trim(),
            PlanCode = code,
            BillingCycle = request.BillingCycle,
            DurationDays = request.DurationDays,
            Price = request.Price,
            Currency = "JOD",
            Description = request.Description.Trim(),
            Benefits = request.Benefits.Trim(),
            FacilitiesIncluded = request.FacilitiesIncluded.Trim(),
            TermsConditions = request.TermsConditions.Trim(),
            IsAvailable = request.IsAvailable,
            CreatedAt = DateTime.UtcNow
        };

        _db.MembershipPlans.Add(plan);
        await _db.SaveChangesAsync();
        return MapPlanDto(plan);
    }

    public async Task<MembershipPlanDto> UpdatePlanAsync(int planId, UpsertPlanRequest request)
    {
        var plan = await _db.MembershipPlans.FirstOrDefaultAsync(p => p.PlanId == planId)
            ?? throw new KeyNotFoundException($"Membership plan #{planId} was not found.");

        var code = request.PlanCode.Trim().ToUpperInvariant();
        var duplicate = await _db.MembershipPlans.AnyAsync(p =>
            p.PlanId != planId && (p.PlanName == request.PlanName.Trim() || p.PlanCode == code));
        if (duplicate)
        {
            throw new InvalidOperationException("Another membership plan already uses this name or code.");
        }

        plan.PlanName = request.PlanName.Trim();
        plan.PlanCode = code;
        plan.BillingCycle = request.BillingCycle;
        plan.DurationDays = request.DurationDays;
        plan.Price = request.Price;
        plan.Description = request.Description.Trim();
        plan.Benefits = request.Benefits.Trim();
        plan.FacilitiesIncluded = request.FacilitiesIncluded.Trim();
        plan.TermsConditions = request.TermsConditions.Trim();
        plan.IsAvailable = request.IsAvailable;

        await _db.SaveChangesAsync();
        return MapPlanDto(plan);
    }

    public async Task DeletePlanAsync(int planId)
    {
        var plan = await _db.MembershipPlans.Include(p => p.Memberships).FirstOrDefaultAsync(p => p.PlanId == planId)
            ?? throw new KeyNotFoundException($"Membership plan #{planId} was not found.");

        if (plan.Memberships.Any())
        {
            throw new InvalidOperationException("Cannot delete this plan because existing memberships reference it. Mark it unavailable instead.");
        }

        _db.MembershipPlans.Remove(plan);
        await _db.SaveChangesAsync();
    }

    private static MembershipPlanDto MapPlanDto(MembershipPlan plan)
    {
        var startDates = Enumerable.Range(0, 5)
            .Select(offset => AmmanTime.Today.AddDays(offset).ToString("yyyy-MM-dd"))
            .ToList();

        return new MembershipPlanDto
        {
            PlanId = plan.PlanId,
            PlanName = plan.PlanName,
            PlanCode = plan.PlanCode,
            BillingCycle = plan.BillingCycle,
            DurationDays = plan.DurationDays,
            Price = plan.Price,
            Currency = string.IsNullOrWhiteSpace(plan.Currency) ? "JOD" : plan.Currency,
            Description = plan.Description,
            Benefits = plan.Benefits.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList(),
            FacilitiesIncluded = plan.FacilitiesIncluded.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList(),
            TermsConditions = plan.TermsConditions,
            IsAvailable = plan.IsAvailable,
            AvailableStartDates = startDates
        };
    }
}

public class MemberService : IMemberService
{
    // A JSON body that omits a non-nullable DateTime binds to 0001-01-01; reject that and other implausible dates.
    private static readonly DateTime MinimumPlausibleDate = new(1900, 1, 1);

    private readonly GymDbContext _db;

    public MemberService(GymDbContext db) => _db = db;

    public async Task<MembershipConfirmationDto> RegisterMemberAsync(MemberRegistrationRequest request)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var normalizedPhone = request.PhoneNumber.Trim();

        var ammanToday = AmmanTime.Today;
        if (request.DateOfBirth.Date < MinimumPlausibleDate)
        {
            throw new ArgumentException("A valid date of birth is required.");
        }

        if (request.DateOfBirth.Date >= ammanToday.AddYears(-14))
        {
            throw new ArgumentException("Member must be at least 14 years old to register.");
        }

        if (request.PreferredStartDate.Date < ammanToday)
        {
            throw new ArgumentException("Preferred membership start date cannot be in the past.");
        }

        var emailExists = await _db.Members.FirstOrDefaultAsync(m => m.Email == normalizedEmail);

        if (emailExists != null)
        {
            throw new InvalidOperationException(
                "A member with this email address is already registered.");
        }

        var phoneExists = await _db.Members
            .FirstOrDefaultAsync(m => m.PhoneNumber == normalizedPhone);

        if (phoneExists != null)
        {
            throw new InvalidOperationException(
                "A member with this phone number is already registered.");
        }

        var plan = await _db.MembershipPlans.FirstOrDefaultAsync(p => p.PlanId == request.PlanId)
            ?? throw new KeyNotFoundException("Selected membership plan does not exist.");

        if (!plan.IsAvailable)
        {
            throw new InvalidOperationException("The selected membership plan is currently unavailable for registration.");
        }

        await using var transaction = await _db.Database.BeginTransactionAsync();

        var member = new Member
        {
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            PhoneNumber = normalizedPhone,
            DateOfBirth = request.DateOfBirth.Date,
            Gender = request.Gender,
            CreatedAt = DateTime.UtcNow
        };

        _db.Members.Add(member);
        await _db.SaveChangesAsync();

        var startDate = request.PreferredStartDate.Date;
        var endDate = startDate.AddDays(plan.DurationDays);
        var status = startDate > ammanToday ? "Pending" : "Active";
        var referenceNumber = $"APX-{AmmanTime.Now:yyyy}-{Random.Shared.Next(100000, 999999)}";

        var membership = new Membership
        {
            ReferenceNumber = referenceNumber,
            MemberId = member.MemberId,
            PlanId = plan.PlanId,
            StartDate = startDate,
            EndDate = endDate,
            PricePaid = plan.Price,
            Currency = string.IsNullOrWhiteSpace(plan.Currency) ? "JOD" : plan.Currency,
            Status = status,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Memberships.Add(membership);
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        return new MembershipConfirmationDto
        {
            ReferenceNumber = membership.ReferenceNumber,
            MemberId = member.MemberId,
            MemberName = member.FullName,
            Email = member.Email,
            PhoneNumber = member.PhoneNumber,
            DateOfBirth = member.DateOfBirth,
            Gender = member.Gender,
            PlanId = plan.PlanId,
            PlanName = plan.PlanName,
            BillingCycle = plan.BillingCycle,
            DurationDays = plan.DurationDays,
            Price = membership.PricePaid,
            Currency = membership.Currency,
            StartDate = membership.StartDate,
            EndDate = membership.EndDate,
            Status = membership.Status
        };
    }

    public async Task<List<MemberSummaryDto>> GetAllMembersAsync()
    {
        var members = await _db.Members
            .AsNoTracking()
            .Include(m => m.Memberships)
            .ThenInclude(ms => ms.Plan)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();

        return members.Select(m =>
        {
            var latest = m.Memberships.OrderByDescending(ms => ms.CreatedAt).FirstOrDefault();
            return new MemberSummaryDto
            {
                MemberId = m.MemberId,
                FullName = m.FullName,
                Email = m.Email,
                PhoneNumber = m.PhoneNumber,
                DateOfBirth = m.DateOfBirth,
                Gender = m.Gender,
                CreatedAt = m.CreatedAt,
                ActiveReferenceNumber = latest?.ReferenceNumber,
                CurrentPlanName = latest?.Plan.PlanName,
                MembershipStatus = latest?.Status
            };
        }).ToList();
    }

    public async Task<MemberSummaryDto> UpdateMemberAsync(int memberId, UpdateMemberRequest request)
    {
        var member = await _db.Members
            .Include(m => m.Memberships)
            .ThenInclude(ms => ms.Plan)
            .FirstOrDefaultAsync(m => m.MemberId == memberId)
            ?? throw new KeyNotFoundException($"Member #{memberId} was not found.");

        if (request.DateOfBirth.Date < MinimumPlausibleDate || request.DateOfBirth.Date >= AmmanTime.Today)
        {
            throw new ArgumentException("A valid date of birth in the past is required.");
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var duplicate = await _db.Members.AnyAsync(m =>
            m.MemberId != memberId && (m.Email.ToLower() == normalizedEmail || m.PhoneNumber == request.PhoneNumber.Trim()));
        if (duplicate)
        {
            throw new InvalidOperationException("Another member already uses this email or phone number.");
        }

        member.FullName = request.FullName.Trim();
        member.Email = normalizedEmail;
        member.PhoneNumber = request.PhoneNumber.Trim();
        member.DateOfBirth = request.DateOfBirth.Date;
        member.Gender = request.Gender;

        await _db.SaveChangesAsync();
        var latest = member.Memberships.OrderByDescending(ms => ms.CreatedAt).FirstOrDefault();

        return new MemberSummaryDto
        {
            MemberId = member.MemberId,
            FullName = member.FullName,
            Email = member.Email,
            PhoneNumber = member.PhoneNumber,
            DateOfBirth = member.DateOfBirth,
            Gender = member.Gender,
            CreatedAt = member.CreatedAt,
            ActiveReferenceNumber = latest?.ReferenceNumber,
            CurrentPlanName = latest?.Plan.PlanName,
            MembershipStatus = latest?.Status
        };
    }
}

public class MembershipService : IMembershipService
{
    private readonly GymDbContext _db;

    public MembershipService(GymDbContext db) => _db = db;

    public async Task<MemberPortalDto> LookupMemberPortalAsync(string referenceNumber, string email)
    {
        var refNorm = referenceNumber.Trim().ToUpperInvariant();
        var emailNorm = email.Trim().ToLowerInvariant();

        var membership = await _db.Memberships
            .AsNoTracking()
            .Include(ms => ms.Member)
            .Include(ms => ms.Plan)
            .FirstOrDefaultAsync(ms =>
                ms.ReferenceNumber.ToUpper() == refNorm &&
                ms.Member.Email.ToLower() == emailNorm)
            ?? throw new KeyNotFoundException("No membership matched the provided reference number and email address.");

        var bookings = await _db.ClassBookings
            .AsNoTracking()
            .Include(b => b.FitnessClass)
            .ThenInclude(c => c.Trainer)
            .Where(b => b.MemberId == membership.MemberId)
            .OrderByDescending(b => b.FitnessClass.ClassDate)
            .ToListAsync();

        return new MemberPortalDto
        {
            Membership = MapConfirmation(membership),
            BookedClasses = bookings.Select(b => new BookedClassItemDto
            {
                BookingId = b.BookingId,
                BookingReference = b.BookingReference,
                ClassId = b.ClassId,
                ClassName = b.FitnessClass.ClassName,
                ClassType = b.FitnessClass.ClassType,
                InstructorName = b.FitnessClass.Trainer.FullName,
                ClassDate = b.FitnessClass.ClassDate,
                StartTime = b.FitnessClass.StartTime,
                EndTime = b.FitnessClass.EndTime,
                StudioRoom = b.FitnessClass.StudioRoom,
                Status = b.Status,
                BookingDate = b.BookingDate
            }).ToList()
        };
    }

    public async Task<MembershipConfirmationDto> GetConfirmationByReferenceAsync(string referenceNumber)
    {
        var refNorm = referenceNumber.Trim().ToUpperInvariant();
        var membership = await _db.Memberships
            .AsNoTracking()
            .Include(ms => ms.Member)
            .Include(ms => ms.Plan)
            .FirstOrDefaultAsync(ms => ms.ReferenceNumber.ToUpper() == refNorm)
            ?? throw new KeyNotFoundException("Membership confirmation record not found.");

        return MapConfirmation(membership);
    }

    public async Task<List<MembershipAdminDto>> GetAllMembershipsAsync()
    {
        var list = await _db.Memberships
            .AsNoTracking()
            .Include(ms => ms.Member)
            .Include(ms => ms.Plan)
            .OrderByDescending(ms => ms.CreatedAt)
            .ToListAsync();

        var today = AmmanTime.Today;
        return list.Select(ms => new MembershipAdminDto
        {
            MembershipId = ms.MembershipId,
            ReferenceNumber = ms.ReferenceNumber,
            MemberId = ms.MemberId,
            MemberName = ms.Member.FullName,
            MemberEmail = ms.Member.Email,
            PlanId = ms.PlanId,
            PlanName = ms.Plan.PlanName,
            DurationDays = ms.Plan.DurationDays,
            PricePaid = ms.PricePaid,
            Currency = string.IsNullOrWhiteSpace(ms.Currency) ? "JOD" : ms.Currency,
            StartDate = ms.StartDate,
            EndDate = ms.EndDate,
            Status = ms.Status,
            DaysRemaining = (ms.EndDate.Date - today).Days
        }).ToList();
    }

    public async Task<MembershipAdminDto> UpdateStatusAsync(int membershipId, string status)
    {
        var ms = await _db.Memberships
            .Include(m => m.Member)
            .Include(m => m.Plan)
            .FirstOrDefaultAsync(m => m.MembershipId == membershipId)
            ?? throw new KeyNotFoundException($"Membership #{membershipId} was not found.");

        ms.Status = status;
        ms.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return new MembershipAdminDto
        {
            MembershipId = ms.MembershipId,
            ReferenceNumber = ms.ReferenceNumber,
            MemberId = ms.MemberId,
            MemberName = ms.Member.FullName,
            MemberEmail = ms.Member.Email,
            PlanId = ms.PlanId,
            PlanName = ms.Plan.PlanName,
            DurationDays = ms.Plan.DurationDays,
            PricePaid = ms.PricePaid,
            Currency = string.IsNullOrWhiteSpace(ms.Currency) ? "JOD" : ms.Currency,
            StartDate = ms.StartDate,
            EndDate = ms.EndDate,
            Status = ms.Status,
            DaysRemaining = (ms.EndDate.Date - AmmanTime.Today).Days
        };
    }

    public async Task<MembershipAdminDto> RenewMembershipAsync(int membershipId)
    {
        var ms = await _db.Memberships
            .Include(m => m.Member)
            .Include(m => m.Plan)
            .FirstOrDefaultAsync(m => m.MembershipId == membershipId)
            ?? throw new KeyNotFoundException($"Membership #{membershipId} was not found.");

        var today = AmmanTime.Today;
        var baseDate = ms.EndDate.Date >= today ? ms.EndDate.Date : today;
        ms.EndDate = baseDate.AddDays(ms.Plan.DurationDays);
        ms.Status = "Active";
        ms.PricePaid = ms.Plan.Price;
        ms.Currency = string.IsNullOrWhiteSpace(ms.Plan.Currency) ? "JOD" : ms.Plan.Currency;
        ms.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return new MembershipAdminDto
        {
            MembershipId = ms.MembershipId,
            ReferenceNumber = ms.ReferenceNumber,
            MemberId = ms.MemberId,
            MemberName = ms.Member.FullName,
            MemberEmail = ms.Member.Email,
            PlanId = ms.PlanId,
            PlanName = ms.Plan.PlanName,
            DurationDays = ms.Plan.DurationDays,
            PricePaid = ms.PricePaid,
            Currency = ms.Currency,
            StartDate = ms.StartDate,
            EndDate = ms.EndDate,
            Status = ms.Status,
            DaysRemaining = (ms.EndDate.Date - today).Days
        };
    }

    private static MembershipConfirmationDto MapConfirmation(Membership ms) => new()
    {
        ReferenceNumber = ms.ReferenceNumber,
        MemberId = ms.MemberId,
        MemberName = ms.Member.FullName,
        Email = ms.Member.Email,
        PhoneNumber = ms.Member.PhoneNumber,
        DateOfBirth = ms.Member.DateOfBirth,
        Gender = ms.Member.Gender,
        PlanId = ms.PlanId,
        PlanName = ms.Plan.PlanName,
        BillingCycle = ms.Plan.BillingCycle,
        DurationDays = ms.Plan.DurationDays,
        Price = ms.PricePaid,
        Currency = string.IsNullOrWhiteSpace(ms.Currency) ? "JOD" : ms.Currency,
        StartDate = ms.StartDate,
        EndDate = ms.EndDate,
        Status = ms.Status
    };
}
