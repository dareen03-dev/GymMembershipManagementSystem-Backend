using GymMembershipManagementSystem.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GymMembershipManagementSystem.Api.Data;

public class GymDbContext : DbContext
{
    public GymDbContext(DbContextOptions<GymDbContext> options) : base(options) { }

    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<MembershipPlan> MembershipPlans => Set<MembershipPlan>();
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Membership> Memberships => Set<Membership>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<FitnessClass> FitnessClasses => Set<FitnessClass>();
    public DbSet<ClassBooking> ClassBookings => Set<ClassBooking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Admin>(entity =>
        {
            entity.ToTable("ADMINS");
            entity.HasKey(e => e.AdminId);
            entity.Property(e => e.AdminId).HasColumnName("ADMIN_ID").ValueGeneratedOnAdd();
            entity.Property(e => e.Username).HasColumnName("USERNAME").HasMaxLength(50).IsRequired();
            entity.Property(e => e.Email).HasColumnName("EMAIL").HasMaxLength(150).IsRequired();
            entity.Property(e => e.FullName).HasColumnName("FULL_NAME").HasMaxLength(120).IsRequired();
            entity.Property(e => e.PasswordHash).HasColumnName("PASSWORD_HASH").HasMaxLength(255).IsRequired();
            entity.Property(e => e.Role).HasColumnName("ROLE").HasMaxLength(30).IsRequired();
            entity.Property(e => e.IsActive).HasColumnName("IS_ACTIVE").HasConversion<int>().IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("CREATED_AT").IsRequired();
            entity.Property(e => e.LastLoginAt).HasColumnName("LAST_LOGIN_AT");
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<MembershipPlan>(entity =>
        {
            entity.ToTable("MEMBERSHIP_PLANS");
            entity.HasKey(e => e.PlanId);
            entity.Property(e => e.PlanId).HasColumnName("PLAN_ID").ValueGeneratedOnAdd();
            entity.Property(e => e.PlanName).HasColumnName("PLAN_NAME").HasMaxLength(100).IsRequired();
            entity.Property(e => e.PlanCode).HasColumnName("PLAN_CODE").HasMaxLength(30).IsRequired();
            entity.Property(e => e.BillingCycle).HasColumnName("BILLING_CYCLE").HasMaxLength(20).IsRequired();
            entity.Property(e => e.DurationDays).HasColumnName("DURATION_DAYS").IsRequired();
            entity.Property(e => e.Price).HasColumnName("PRICE").HasColumnType("NUMBER(10,2)").IsRequired();
            entity.Property(e => e.Currency).HasColumnName("CURRENCY").HasMaxLength(10).HasDefaultValue("JOD").IsRequired();
            entity.Property(e => e.Description).HasColumnName("DESCRIPTION").HasMaxLength(500).IsRequired();
            entity.Property(e => e.Benefits).HasColumnName("BENEFITS").HasMaxLength(1000).IsRequired();
            entity.Property(e => e.FacilitiesIncluded).HasColumnName("FACILITIES_INCLUDED").HasMaxLength(1000).IsRequired();
            entity.Property(e => e.TermsConditions).HasColumnName("TERMS_CONDITIONS").HasMaxLength(1500).IsRequired();
            entity.Property(e => e.IsAvailable).HasColumnName("IS_AVAILABLE").HasConversion<int>().IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("CREATED_AT").IsRequired();
            entity.HasIndex(e => e.PlanName).IsUnique();
            entity.HasIndex(e => e.PlanCode).IsUnique();
        });

        modelBuilder.Entity<Member>(entity =>
        {
            entity.ToTable("MEMBERS");
            entity.HasKey(e => e.MemberId);
            entity.Property(e => e.MemberId).HasColumnName("MEMBER_ID").ValueGeneratedOnAdd();
            entity.Property(e => e.FullName).HasColumnName("FULL_NAME").HasMaxLength(120).IsRequired();
            entity.Property(e => e.Email).HasColumnName("EMAIL").HasMaxLength(150).IsRequired();
            entity.Property(e => e.PhoneNumber).HasColumnName("PHONE_NUMBER").HasMaxLength(30).IsRequired();
            entity.Property(e => e.DateOfBirth).HasColumnName("DATE_OF_BIRTH").HasColumnType("DATE").IsRequired();
            entity.Property(e => e.Gender).HasColumnName("GENDER").HasMaxLength(20).IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("CREATED_AT").IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.PhoneNumber).IsUnique();
        });

        modelBuilder.Entity<Membership>(entity =>
        {
            entity.ToTable("MEMBERSHIPS");
            entity.HasKey(e => e.MembershipId);
            entity.Property(e => e.MembershipId).HasColumnName("MEMBERSHIP_ID").ValueGeneratedOnAdd();
            entity.Property(e => e.ReferenceNumber).HasColumnName("REFERENCE_NUMBER").HasMaxLength(30).IsRequired();
            entity.Property(e => e.MemberId).HasColumnName("MEMBER_ID").IsRequired();
            entity.Property(e => e.PlanId).HasColumnName("PLAN_ID").IsRequired();
            entity.Property(e => e.StartDate).HasColumnName("START_DATE").HasColumnType("DATE").IsRequired();
            entity.Property(e => e.EndDate).HasColumnName("END_DATE").HasColumnType("DATE").IsRequired();
            entity.Property(e => e.PricePaid).HasColumnName("PRICE_PAID").HasColumnType("NUMBER(10,2)").IsRequired();
            entity.Property(e => e.Currency).HasColumnName("CURRENCY").HasMaxLength(10).HasDefaultValue("JOD").IsRequired();
            entity.Property(e => e.Status).HasColumnName("STATUS").HasMaxLength(20).IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("CREATED_AT").IsRequired();
            entity.Property(e => e.UpdatedAt).HasColumnName("UPDATED_AT").IsRequired();
            entity.HasIndex(e => e.ReferenceNumber).IsUnique();

            entity.HasOne(e => e.Member)
                .WithMany(m => m.Memberships)
                .HasForeignKey(e => e.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Plan)
                .WithMany(p => p.Memberships)
                .HasForeignKey(e => e.PlanId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Trainer>(entity =>
        {
            entity.ToTable("TRAINERS");
            entity.HasKey(e => e.TrainerId);
            entity.Property(e => e.TrainerId).HasColumnName("TRAINER_ID").ValueGeneratedOnAdd();
            entity.Property(e => e.FullName).HasColumnName("FULL_NAME").HasMaxLength(120).IsRequired();
            entity.Property(e => e.Email).HasColumnName("EMAIL").HasMaxLength(150).IsRequired();
            entity.Property(e => e.PhoneNumber).HasColumnName("PHONE_NUMBER").HasMaxLength(30).IsRequired();
            entity.Property(e => e.Specialty).HasColumnName("SPECIALTY").HasMaxLength(60).IsRequired();
            entity.Property(e => e.Certification).HasColumnName("CERTIFICATION").HasMaxLength(150).IsRequired();
            entity.Property(e => e.ExperienceYears).HasColumnName("EXPERIENCE_YEARS").IsRequired();
            entity.Property(e => e.Bio).HasColumnName("BIO").HasMaxLength(600).IsRequired();
            entity.Property(e => e.IsActive).HasColumnName("IS_ACTIVE").HasConversion<int>().IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("CREATED_AT").IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<FitnessClass>(entity =>
        {
            entity.ToTable("FITNESS_CLASSES");
            entity.HasKey(e => e.ClassId);
            entity.Property(e => e.ClassId).HasColumnName("CLASS_ID").ValueGeneratedOnAdd();
            entity.Property(e => e.ClassName).HasColumnName("CLASS_NAME").HasMaxLength(120).IsRequired();
            entity.Property(e => e.ClassType).HasColumnName("CLASS_TYPE").HasMaxLength(40).IsRequired();
            entity.Property(e => e.Description).HasColumnName("DESCRIPTION").HasMaxLength(500).IsRequired();
            entity.Property(e => e.TrainerId).HasColumnName("TRAINER_ID").IsRequired();
            entity.Property(e => e.ClassDate).HasColumnName("CLASS_DATE").HasColumnType("DATE").IsRequired();
            entity.Property(e => e.StartTime).HasColumnName("START_TIME").HasMaxLength(10).IsRequired();
            entity.Property(e => e.EndTime).HasColumnName("END_TIME").HasMaxLength(10).IsRequired();
            entity.Property(e => e.StudioRoom).HasColumnName("STUDIO_ROOM").HasMaxLength(60).IsRequired();
            entity.Property(e => e.Capacity).HasColumnName("CAPACITY").IsRequired();
            entity.Property(e => e.IsActive).HasColumnName("IS_ACTIVE").HasConversion<int>().IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("CREATED_AT").IsRequired();

            entity.HasOne(e => e.Trainer)
                .WithMany(t => t.FitnessClasses)
                .HasForeignKey(e => e.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ClassBooking>(entity =>
        {
            entity.ToTable("CLASS_BOOKINGS");
            entity.HasKey(e => e.BookingId);
            entity.Property(e => e.BookingId).HasColumnName("BOOKING_ID").ValueGeneratedOnAdd();
            entity.Property(e => e.BookingReference).HasColumnName("BOOKING_REFERENCE").HasMaxLength(30).IsRequired();
            entity.Property(e => e.ClassId).HasColumnName("CLASS_ID").IsRequired();
            entity.Property(e => e.MemberId).HasColumnName("MEMBER_ID").IsRequired();
            entity.Property(e => e.BookingDate).HasColumnName("BOOKING_DATE").IsRequired();
            entity.Property(e => e.Status).HasColumnName("STATUS").HasMaxLength(20).IsRequired();
            entity.Property(e => e.CreatedAt).HasColumnName("CREATED_AT").IsRequired();
            entity.HasIndex(e => e.BookingReference).IsUnique();
            entity.HasIndex(e => new { e.ClassId, e.MemberId });

            entity.HasOne(e => e.FitnessClass)
                .WithMany(c => c.Bookings)
                .HasForeignKey(e => e.ClassId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Member)
                .WithMany(m => m.ClassBookings)
                .HasForeignKey(e => e.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
