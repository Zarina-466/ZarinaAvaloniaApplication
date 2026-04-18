using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ZarinaAvaloniaApplication.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Appointment> Appointments { get; set; }

    public virtual DbSet<Collection> Collections { get; set; }

    public virtual DbSet<MasterService> MasterServices { get; set; }

    public virtual DbSet<Qualification> Qualifications { get; set; }

    public virtual DbSet<QualificationRequest> QualificationRequests { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<ServiceCollection> ServiceCollections { get; set; }

    public virtual DbSet<ServiceType> ServiceTypes { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
        {
            return;
        }

        var connectionString =
            Environment.GetEnvironmentVariable("EXAM_DB_CONNECTION")
            ?? "Host=localhost;Port=5433;Database=exam;Username=postgres;Password=1234";

        optionsBuilder.UseNpgsql(connectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.AppointmentId).HasName("appointments_pkey");

            entity.ToTable("appointments");

            entity.HasIndex(e => new { e.MasterId, e.QueueDate, e.QueueNumber }, "appointments_master_id_queue_date_queue_number_key").IsUnique();

            entity.Property(e => e.AppointmentId).HasColumnName("appointment_id");
            entity.Property(e => e.AppointmentAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("appointment_at");
            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.MasterId).HasColumnName("master_id");
            entity.Property(e => e.QueueDate).HasColumnName("queue_date");
            entity.Property(e => e.QueueNumber).HasColumnName("queue_number");
            entity.Property(e => e.ServiceId).HasColumnName("service_id");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'planned'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Client).WithMany(p => p.AppointmentClients)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("appointments_client_id_fkey");

            entity.HasOne(d => d.Master).WithMany(p => p.AppointmentMasters)
                .HasForeignKey(d => d.MasterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("appointments_master_id_fkey");

            entity.HasOne(d => d.Service).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.ServiceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("appointments_service_id_fkey");
        });

        modelBuilder.Entity<Collection>(entity =>
        {
            entity.HasKey(e => e.CollectionId).HasName("collections_pkey");

            entity.ToTable("collections");

            entity.HasIndex(e => e.CollectionName, "collections_collection_name_key").IsUnique();

            entity.Property(e => e.CollectionId).HasColumnName("collection_id");
            entity.Property(e => e.CollectionName)
                .HasMaxLength(50)
                .HasColumnName("collection_name");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<MasterService>(entity =>
        {
            entity.HasKey(e => e.MasterServiceId).HasName("master_services_pkey");

            entity.ToTable("master_services");

            entity.HasIndex(e => new { e.MasterId, e.ServiceId }, "master_services_master_id_service_id_key").IsUnique();

            entity.Property(e => e.MasterServiceId).HasColumnName("master_service_id");
            entity.Property(e => e.MasterId).HasColumnName("master_id");
            entity.Property(e => e.ServiceId).HasColumnName("service_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Master).WithMany(p => p.MasterServices)
                .HasForeignKey(d => d.MasterId)
                .HasConstraintName("master_services_master_id_fkey");

            entity.HasOne(d => d.Service).WithMany(p => p.MasterServices)
                .HasForeignKey(d => d.ServiceId)
                .HasConstraintName("master_services_service_id_fkey");
        });

        modelBuilder.Entity<Qualification>(entity =>
        {
            entity.HasKey(e => e.QualificationId).HasName("qualifications_pkey");

            entity.ToTable("qualifications");

            entity.HasIndex(e => e.LevelNum, "qualifications_level_num_key").IsUnique();

            entity.HasIndex(e => e.QualificationName, "qualifications_qualification_name_key").IsUnique();

            entity.Property(e => e.QualificationId).HasColumnName("qualification_id");
            entity.Property(e => e.LevelNum).HasColumnName("level_num");
            entity.Property(e => e.QualificationName)
                .HasMaxLength(80)
                .HasColumnName("qualification_name");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<QualificationRequest>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("qualification_requests_pkey");

            entity.ToTable("qualification_requests");

            entity.Property(e => e.RequestId).HasColumnName("request_id");
            entity.Property(e => e.Comment).HasColumnName("comment");
            entity.Property(e => e.FromQualificationId).HasColumnName("from_qualification_id");
            entity.Property(e => e.MasterId).HasColumnName("master_id");
            entity.Property(e => e.ModeratorId).HasColumnName("moderator_id");
            entity.Property(e => e.ResolvedAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("resolved_at");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'new'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.ToQualificationId).HasColumnName("to_qualification_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.FromQualification).WithMany(p => p.QualificationRequestFromQualifications)
                .HasForeignKey(d => d.FromQualificationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("qualification_requests_from_qualification_id_fkey");

            entity.HasOne(d => d.Master).WithMany(p => p.QualificationRequestMasters)
                .HasForeignKey(d => d.MasterId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("qualification_requests_master_id_fkey");

            entity.HasOne(d => d.Moderator).WithMany(p => p.QualificationRequestModerators)
                .HasForeignKey(d => d.ModeratorId)
                .HasConstraintName("qualification_requests_moderator_id_fkey");

            entity.HasOne(d => d.ToQualification).WithMany(p => p.QualificationRequestToQualifications)
                .HasForeignKey(d => d.ToQualificationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("qualification_requests_to_qualification_id_fkey");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.ReviewId).HasName("reviews_pkey");

            entity.ToTable("reviews");

            entity.Property(e => e.ReviewId).HasColumnName("review_id");
            entity.Property(e => e.AppointmentId).HasColumnName("appointment_id");
            entity.Property(e => e.AuthorUserId).HasColumnName("author_user_id");
            entity.Property(e => e.MasterId).HasColumnName("master_id");
            entity.Property(e => e.Rating).HasColumnName("rating");
            entity.Property(e => e.ReviewText).HasColumnName("review_text");
            entity.Property(e => e.ServiceId).HasColumnName("service_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Appointment).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.AppointmentId)
                .HasConstraintName("reviews_appointment_id_fkey");

            entity.HasOne(d => d.AuthorUser).WithMany(p => p.ReviewAuthorUsers)
                .HasForeignKey(d => d.AuthorUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("reviews_author_user_id_fkey");

            entity.HasOne(d => d.Master).WithMany(p => p.ReviewMasters)
                .HasForeignKey(d => d.MasterId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("reviews_master_id_fkey");

            entity.HasOne(d => d.Service).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.ServiceId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("reviews_service_id_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.HasIndex(e => e.RoleName, "roles_role_name_key").IsUnique();

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.RoleName)
                .HasMaxLength(30)
                .HasColumnName("role_name");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.ServiceId).HasName("services_pkey");

            entity.ToTable("services");

            entity.HasIndex(e => new { e.ServiceTypeId, e.Title }, "services_service_type_id_title_key").IsUnique();

            entity.Property(e => e.ServiceId).HasColumnName("service_id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DurationMinutes).HasColumnName("duration_minutes");
            entity.Property(e => e.IsHoliday)
                .HasDefaultValue(false)
                .HasColumnName("is_holiday");
            entity.Property(e => e.PhotoUrl).HasColumnName("photo_url");
            entity.Property(e => e.Price)
                .HasPrecision(12, 2)
                .HasColumnName("price");
            entity.Property(e => e.ServiceTypeId).HasColumnName("service_type_id");
            entity.Property(e => e.Title)
                .HasMaxLength(120)
                .HasColumnName("title");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.ServiceType).WithMany(p => p.Services)
                .HasForeignKey(d => d.ServiceTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("services_service_type_id_fkey");
        });

        modelBuilder.Entity<ServiceCollection>(entity =>
        {
            entity.HasKey(e => e.ServiceCollectionId).HasName("service_collections_pkey");

            entity.ToTable("service_collections");

            entity.HasIndex(e => new { e.ServiceId, e.CollectionId }, "service_collections_service_id_collection_id_key").IsUnique();

            entity.Property(e => e.ServiceCollectionId).HasColumnName("service_collection_id");
            entity.Property(e => e.CollectionId).HasColumnName("collection_id");
            entity.Property(e => e.ServiceId).HasColumnName("service_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Collection).WithMany(p => p.ServiceCollections)
                .HasForeignKey(d => d.CollectionId)
                .HasConstraintName("service_collections_collection_id_fkey");

            entity.HasOne(d => d.Service).WithMany(p => p.ServiceCollections)
                .HasForeignKey(d => d.ServiceId)
                .HasConstraintName("service_collections_service_id_fkey");
        });

        modelBuilder.Entity<ServiceType>(entity =>
        {
            entity.HasKey(e => e.ServiceTypeId).HasName("service_types_pkey");

            entity.ToTable("service_types");

            entity.HasIndex(e => e.TypeName, "service_types_type_name_key").IsUnique();

            entity.Property(e => e.ServiceTypeId).HasColumnName("service_type_id");
            entity.Property(e => e.TypeName)
                .HasMaxLength(50)
                .HasColumnName("type_name");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "users_email_key").IsUnique();

            entity.HasIndex(e => e.Login, "users_login_key").IsUnique();

            entity.HasIndex(e => e.Phone, "users_phone_key").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Balance)
                .HasPrecision(12, 2)
                .HasColumnName("balance");
            entity.Property(e => e.Email)
                .HasMaxLength(120)
                .HasColumnName("email");
            entity.Property(e => e.FullName)
                .HasMaxLength(150)
                .HasColumnName("full_name");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.Login)
                .HasMaxLength(60)
                .HasColumnName("login");
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash");
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .HasColumnName("phone");
            entity.Property(e => e.QualificationId).HasColumnName("qualification_id");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Qualification).WithMany(p => p.Users)
                .HasForeignKey(d => d.QualificationId)
                .HasConstraintName("users_qualification_id_fkey");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("users_role_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
