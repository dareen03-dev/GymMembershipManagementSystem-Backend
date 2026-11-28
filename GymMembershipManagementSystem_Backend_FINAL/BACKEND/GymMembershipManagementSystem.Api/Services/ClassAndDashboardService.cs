using GymMembershipManagementSystem.Api.Data;
using GymMembershipManagementSystem.Api.DTOs;
using GymMembershipManagementSystem.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GymMembershipManagementSystem.Api.Services;

public class TrainerService : ITrainerService
{
    private readonly GymDbContext _db;

    public TrainerService(GymDbContext db) => _db = db;

    public async Task<List<TrainerDto>> GetAllTrainersAsync(bool activeOnly = false)
    {
        var query = _db.Trainers.AsNoTracking();
        if (activeOnly) query = query.Where(t => t.IsActive);

        return await query.OrderBy(t => t.FullName).Select(t => new TrainerDto
        {
            TrainerId = t.TrainerId,
            FullName = t.FullName,
            Email = t.Email,
            PhoneNumber = t.PhoneNumber,
            Specialty = t.Specialty,
            Certification = t.Certification,
            ExperienceYears = t.ExperienceYears,
            Bio = t.Bio,
            IsActive = t.IsActive
        }).ToListAsync();
    }

    public async Task<TrainerDto> CreateTrainerAsync(UpsertTrainerRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await _db.Trainers.AnyAsync(t => t.Email.ToLower() == email))
        {
            throw new InvalidOperationException("A trainer with this email already exists.");
        }

        var trainer = new Trainer
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PhoneNumber = request.PhoneNumber.Trim(),
            Specialty = request.Specialty.Trim(),
            Certification = request.Certification.Trim(),
            ExperienceYears = request.ExperienceYears,
            Bio = request.Bio.Trim(),
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        _db.Trainers.Add(trainer);
        await _db.SaveChangesAsync();

        return new TrainerDto
        {
            TrainerId = trainer.TrainerId,
            FullName = trainer.FullName,
            Email = trainer.Email,
            PhoneNumber = trainer.PhoneNumber,
            Specialty = trainer.Specialty,
            Certification = trainer.Certification,
            ExperienceYears = trainer.ExperienceYears,
            Bio = trainer.Bio,
            IsActive = trainer.IsActive
        };
    }

    public async Task<TrainerDto> UpdateTrainerAsync(int trainerId, UpsertTrainerRequest request)
    {
        var trainer = await _db.Trainers.FirstOrDefaultAsync(t => t.TrainerId == trainerId)
            ?? throw new KeyNotFoundException($"Trainer #{trainerId} was not found.");

        var email = request.Email.Trim().ToLowerInvariant();
        if (await _db.Trainers.AnyAsync(t => t.TrainerId != trainerId && t.Email.ToLower() == email))
        {
            throw new InvalidOperationException("Another trainer already uses this email address.");
        }

        trainer.FullName = request.FullName.Trim();
        trainer.Email = email;
        trainer.PhoneNumber = request.PhoneNumber.Trim();
        trainer.Specialty = request.Specialty.Trim();
        trainer.Certification = request.Certification.Trim();
        trainer.ExperienceYears = request.ExperienceYears;
        trainer.Bio = request.Bio.Trim();
        trainer.IsActive = request.IsActive;

        await _db.SaveChangesAsync();

        return new TrainerDto
        {
            TrainerId = trainer.TrainerId,
            FullName = trainer.FullName,
            Email = trainer.Email,
            PhoneNumber = trainer.PhoneNumber,
            Specialty = trainer.Specialty,
            Certification = trainer.Certification,
            ExperienceYears = trainer.ExperienceYears,
            Bio = trainer.Bio,
            IsActive = trainer.IsActive
        };
    }

    public async Task DeleteTrainerAsync(int trainerId)
    {
        var trainer = await _db.Trainers.Include(t => t.FitnessClasses).FirstOrDefaultAsync(t => t.TrainerId == trainerId)
            ?? throw new KeyNotFoundException($"Trainer #{trainerId} was not found.");

        if (trainer.FitnessClasses.Any())
        {
            throw new InvalidOperationException("Cannot delete trainer because fitness classes are assigned to them. Deactivate instead.");
        }

        _db.Trainers.Remove(trainer);
        await _db.SaveChangesAsync();
    }
}

public class FitnessClassService : IFitnessClassService
{
    private readonly GymDbContext _db;

    public FitnessClassService(GymDbContext db) => _db = db;

    public async Task<List<FitnessClassDto>> GetClassesAsync(string? classType, int? trainerId, string? scheduleDate, bool activeOnly = true)
    {
        var query = _db.FitnessClasses
            .AsNoTracking()
            .Include(c => c.Trainer)
            .Include(c => c.Bookings)
            .AsQueryable();

        if (activeOnly) query = query.Where(c => c.IsActive);
        if (!string.IsNullOrWhiteSpace(classType)) query = query.Where(c => c.ClassType == classType.Trim());
        if (trainerId.HasValue) query = query.Where(c => c.TrainerId == trainerId.Value);
        if (!string.IsNullOrWhiteSpace(scheduleDate))
        {
            if (!DateTime.TryParse(scheduleDate, System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out var parsedDate))
            {
                throw new ArgumentException("scheduleDate must be a valid date (e.g. 2026-12-01).");
            }

            var day = parsedDate.Date;
            query = query.Where(c => c.ClassDate.Date == day);
        }

        var classes = await query.OrderBy(c => c.ClassDate).ThenBy(c => c.StartTime).ToListAsync();
        return classes.Select(MapClassDto).ToList();
    }

    public async Task<FitnessClassDto> GetClassByIdAsync(int classId)
    {
        var cls = await _db.FitnessClasses
            .AsNoTracking()
            .Include(c => c.Trainer)
            .Include(c => c.Bookings)
            .FirstOrDefaultAsync(c => c.ClassId == classId)
            ?? throw new KeyNotFoundException($"Fitness class #{classId} was not found.");

        return MapClassDto(cls);
    }

    private static void ValidateSchedule(UpsertFitnessClassRequest request)
    {
        if (request.ClassDate.Date < new DateTime(2000, 1, 1))
        {
            throw new ArgumentException("A valid class date is required.");
        }

        // Both values already match HH:mm (DTO validation), so ordinal comparison is a time comparison.
        if (string.CompareOrdinal(request.EndTime, request.StartTime) <= 0)
        {
            throw new ArgumentException("EndTime must be later than StartTime.");
        }
    }

    public async Task<FitnessClassDto> CreateClassAsync(UpsertFitnessClassRequest request)
    {
        ValidateSchedule(request);

        var trainer = await _db.Trainers.FirstOrDefaultAsync(t => t.TrainerId == request.TrainerId && t.IsActive)
            ?? throw new KeyNotFoundException("Assigned trainer was not found or is inactive.");

        var cls = new FitnessClass
        {
            ClassName = request.ClassName.Trim(),
            ClassType = request.ClassType,
            Description = request.Description.Trim(),
            TrainerId = trainer.TrainerId,
            ClassDate = request.ClassDate.Date,
            StartTime = request.StartTime.Trim(),
            EndTime = request.EndTime.Trim(),
            StudioRoom = request.StudioRoom.Trim(),
            Capacity = request.Capacity,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        _db.FitnessClasses.Add(cls);
        await _db.SaveChangesAsync();
        cls.Trainer = trainer;
        return MapClassDto(cls);
    }

    public async Task<FitnessClassDto> UpdateClassAsync(int classId, UpsertFitnessClassRequest request)
    {
        ValidateSchedule(request);

        var cls = await _db.FitnessClasses
            .Include(c => c.Trainer)
            .Include(c => c.Bookings)
            .FirstOrDefaultAsync(c => c.ClassId == classId)
            ?? throw new KeyNotFoundException($"Fitness class #{classId} was not found.");

        var bookedCount = cls.Bookings.Count(b => b.Status is "Confirmed" or "Attended");
        if (request.Capacity < bookedCount)
        {
            throw new InvalidOperationException($"Capacity cannot be reduced below current confirmed bookings ({bookedCount}).");
        }

        var trainer = await _db.Trainers.FirstOrDefaultAsync(t => t.TrainerId == request.TrainerId)
            ?? throw new KeyNotFoundException("Assigned trainer was not found.");

        cls.ClassName = request.ClassName.Trim();
        cls.ClassType = request.ClassType;
        cls.Description = request.Description.Trim();
        cls.TrainerId = trainer.TrainerId;
        cls.Trainer = trainer;
        cls.ClassDate = request.ClassDate.Date;
        cls.StartTime = request.StartTime.Trim();
        cls.EndTime = request.EndTime.Trim();
        cls.StudioRoom = request.StudioRoom.Trim();
        cls.Capacity = request.Capacity;
        cls.IsActive = request.IsActive;

        await _db.SaveChangesAsync();
        return MapClassDto(cls);
    }

    public async Task DeleteClassAsync(int classId)
    {
        var cls = await _db.FitnessClasses.Include(c => c.Bookings).FirstOrDefaultAsync(c => c.ClassId == classId)
            ?? throw new KeyNotFoundException($"Fitness class #{classId} was not found.");

        if (cls.Bookings.Any())
        {
            throw new InvalidOperationException("Cannot delete class with existing bookings. Deactivate it instead.");
        }

        _db.FitnessClasses.Remove(cls);
        await _db.SaveChangesAsync();
    }

    private static FitnessClassDto MapClassDto(FitnessClass c)
    {
        var booked = c.Bookings.Count(b => b.Status is "Confirmed" or "Attended");
        return new FitnessClassDto
        {
            ClassId = c.ClassId,
            ClassName = c.ClassName,
            ClassType = c.ClassType,
            Description = c.Description,
            TrainerId = c.TrainerId,
            InstructorName = c.Trainer.FullName,
            ClassDate = c.ClassDate,
            StartTime = c.StartTime,
            EndTime = c.EndTime,
            StudioRoom = c.StudioRoom,
            Capacity = c.Capacity,
            BookedSeats = booked,
            AvailableSeats = Math.Max(0, c.Capacity - booked),
            IsActive = c.IsActive
        };
    }
}

public class ClassBookingService : IClassBookingService
{
    private readonly GymDbContext _db;

    public ClassBookingService(GymDbContext db) => _db = db;

    public async Task<BookedClassItemDto> CreateBookingAsync(CreateClassBookingRequest request)
    {
        var refNorm = request.ReferenceNumber.Trim().ToUpperInvariant();
        var emailNorm = request.Email.Trim().ToLowerInvariant();

        var membership = await _db.Memberships
            .Include(ms => ms.Member)
            .FirstOrDefaultAsync(ms => ms.ReferenceNumber.ToUpper() == refNorm && ms.Member.Email.ToLower() == emailNorm)
            ?? throw new KeyNotFoundException("No membership matched the provided reference number and email.");

        if (membership.Status != "Active")
        {
            throw new InvalidOperationException($"Only Active memberships can book classes. Current membership status: {membership.Status}.");
        }

        await using var transaction = await _db.Database.BeginTransactionAsync();

        // Serialize concurrent booking requests on the parent FITNESS_CLASSES row
        // (same row-lock strategy as LOCK_CLASS in the Oracle package PKG_BOOKING_MANAGEMENT).
        await _db.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT CLASS_ID FROM FITNESS_CLASSES WHERE CLASS_ID = {request.ClassId} FOR UPDATE");

        var fitnessClass = await _db.FitnessClasses
            .Include(c => c.Trainer)
            .Include(c => c.Bookings)
            .FirstOrDefaultAsync(c => c.ClassId == request.ClassId && c.IsActive)
            ?? throw new KeyNotFoundException("Fitness class was not found or is inactive.");

        var duplicate = fitnessClass.Bookings.Any(b => b.MemberId == membership.MemberId && b.Status != "Cancelled");
        if (duplicate)
        {
            throw new InvalidOperationException("You have already booked a seat in this fitness class.");
        }

        var bookedCount = fitnessClass.Bookings.Count(b => b.Status is "Confirmed" or "Attended");
        if (bookedCount >= fitnessClass.Capacity)
        {
            throw new InvalidOperationException("This fitness class is already full. No seats are available.");
        }

        var booking = new ClassBooking
        {
            BookingReference = $"BKG-{AmmanTime.Now:yyyy}-{Random.Shared.Next(100000, 999999)}",
            ClassId = fitnessClass.ClassId,
            MemberId = membership.MemberId,
            BookingDate = DateTime.UtcNow,
            Status = "Confirmed",
            CreatedAt = DateTime.UtcNow
        };

        _db.ClassBookings.Add(booking);
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        return new BookedClassItemDto
        {
            BookingId = booking.BookingId,
            BookingReference = booking.BookingReference,
            ClassId = fitnessClass.ClassId,
            ClassName = fitnessClass.ClassName,
            ClassType = fitnessClass.ClassType,
            InstructorName = fitnessClass.Trainer.FullName,
            ClassDate = fitnessClass.ClassDate,
            StartTime = fitnessClass.StartTime,
            EndTime = fitnessClass.EndTime,
            StudioRoom = fitnessClass.StudioRoom,
            Status = booking.Status,
            BookingDate = booking.BookingDate
        };
    }

    public async Task<List<ClassBookingAdminDto>> GetAllBookingsAsync()
    {
        return await _db.ClassBookings
            .AsNoTracking()
            .Include(b => b.FitnessClass)
            .Include(b => b.Member)
            .OrderByDescending(b => b.BookingDate)
            .Select(b => new ClassBookingAdminDto
            {
                BookingId = b.BookingId,
                BookingReference = b.BookingReference,
                ClassId = b.ClassId,
                ClassName = b.FitnessClass.ClassName,
                ClassType = b.FitnessClass.ClassType,
                ClassDate = b.FitnessClass.ClassDate,
                StartTime = b.FitnessClass.StartTime,
                MemberId = b.MemberId,
                MemberName = b.Member.FullName,
                MemberEmail = b.Member.Email,
                BookingDate = b.BookingDate,
                Status = b.Status
            }).ToListAsync();
    }

    public async Task<ClassBookingAdminDto> UpdateBookingStatusAsync(int bookingId, string status)
    {
        var booking = await _db.ClassBookings
            .Include(b => b.FitnessClass)
            .ThenInclude(c => c.Bookings)
            .Include(b => b.Member)
            .FirstOrDefaultAsync(b => b.BookingId == bookingId)
            ?? throw new KeyNotFoundException($"Booking #{bookingId} was not found.");

        if (status is "Confirmed" or "Attended" && booking.Status == "Cancelled")
        {
            var activeSeats = booking.FitnessClass.Bookings.Count(b => b.Status is "Confirmed" or "Attended");
            if (activeSeats >= booking.FitnessClass.Capacity)
            {
                throw new InvalidOperationException("Cannot reactivate booking because the class is already at full capacity.");
            }
        }

        booking.Status = status;
        await _db.SaveChangesAsync();

        return new ClassBookingAdminDto
        {
            BookingId = booking.BookingId,
            BookingReference = booking.BookingReference,
            ClassId = booking.ClassId,
            ClassName = booking.FitnessClass.ClassName,
            ClassType = booking.FitnessClass.ClassType,
            ClassDate = booking.FitnessClass.ClassDate,
            StartTime = booking.FitnessClass.StartTime,
            MemberId = booking.MemberId,
            MemberName = booking.Member.FullName,
            MemberEmail = booking.Member.Email,
            BookingDate = booking.BookingDate,
            Status = booking.Status
        };
    }
}

public class DashboardService : IDashboardService
{
    private readonly GymDbContext _db;

    public DashboardService(GymDbContext db) => _db = db;

    public async Task<DashboardStatsDto> GetStatsAsync()
    {
        var today = AmmanTime.Today;
        var soonThreshold = today.AddDays(14);

        var totalMembers = await _db.Members.CountAsync();
        var totalPlans = await _db.MembershipPlans.CountAsync();
        var totalClasses = await _db.FitnessClasses.CountAsync(c => c.IsActive);

        var memberships = await _db.Memberships
            .AsNoTracking()
            .Include(m => m.Plan)
            .ToListAsync();

        var activeMemberships = memberships.Count(m => m.Status == "Active");
        var expiredMemberships = memberships.Count(m => m.Status == "Expired");
        var expiringSoon = memberships.Count(m =>
            m.Status == "Active" && m.EndDate.Date >= today && m.EndDate.Date <= soonThreshold);

        var byPlan = memberships
            .Where(m => m.Status == "Active")
            .GroupBy(m => m.Plan.PlanName)
            .Select(g => new PlanChartItemDto { PlanName = g.Key, ActiveCount = g.Count() })
            .OrderByDescending(x => x.ActiveCount)
            .ToList();

        var popularClasses = await _db.FitnessClasses
            .AsNoTracking()
            .Include(c => c.Trainer)
            .Include(c => c.Bookings)
            .Where(c => c.IsActive)
            .Select(c => new PopularClassItemDto
            {
                ClassId = c.ClassId,
                ClassName = c.ClassName,
                ClassType = c.ClassType,
                InstructorName = c.Trainer.FullName,
                BookingsCount = c.Bookings.Count(b => b.Status != "Cancelled"),
                Capacity = c.Capacity
            })
            .OrderByDescending(c => c.BookingsCount)
            .Take(5)
            .ToListAsync();

        return new DashboardStatsDto
        {
            TotalMembers = totalMembers,
            TotalMembershipPlans = totalPlans,
            ActiveMemberships = activeMemberships,
            TotalFitnessClasses = totalClasses,
            ExpiredMemberships = expiredMemberships,
            ExpiringSoonMemberships = expiringSoon,
            ActiveMembershipsByPlan = byPlan,
            MostPopularClasses = popularClasses
        };
    }
}
