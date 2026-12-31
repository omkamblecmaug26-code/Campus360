
using Campus360.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Campus360.Data
{
    public class ApplicationDbContext :
        IdentityDbContext<User, IdentityRole<int>, int>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Application tables

        public DbSet<Department> Departments { get; set; } = null!;

        public DbSet<Faculty> Faculties { get; set; } = null!;

        public DbSet<Student> Students { get; set; } = null!;

        public DbSet<Notice> Notices { get; set; } = null!;

        public DbSet<AttendanceSession> AttendanceSessions { get; set; } = null!;

        public DbSet<Attendance> Attendances { get; set; } = null!;

        public DbSet<Mark> Marks { get; set; } = null!;

        public DbSet<Subject> Subjects { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure Identity tables first
            base.OnModelCreating(modelBuilder);

            // Faculty - User (One to One)

            modelBuilder.Entity<Faculty>()
                .HasOne(f => f.User)
                .WithOne(u => u.Faculty)
                .HasForeignKey<Faculty>(f => f.UserId);

            // Faculty - Department (Many to One)

            modelBuilder.Entity<Faculty>()
                .HasOne(f => f.Department)
                .WithMany()
                .HasForeignKey(f => f.DepartmentId);

            // Student - User (One to One)

            modelBuilder.Entity<Student>()
                .HasOne(s => s.User)
                .WithOne(u => u.Student)
                .HasForeignKey<Student>(s => s.UserId);

            // Student - Department (Many to One)

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Department)
                .WithMany()
                .HasForeignKey(s => s.DepartmentId);

            // Notice - User

            modelBuilder.Entity<Notice>()
                .HasOne(n => n.CreatedBy)
                .WithMany()
                .HasForeignKey(n => n.CreatedByUserId);

            // AttendanceSession - Faculty

            modelBuilder.Entity<AttendanceSession>()
                .HasOne(a => a.Faculty)
                .WithMany()
                .HasForeignKey(a => a.FacultyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Attendance - AttendanceSession

            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.AttendanceSession)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.AttendanceSessionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Attendance - Student

            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Student)
                .WithMany()
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Unique QR token

            modelBuilder.Entity<AttendanceSession>()
                .HasIndex(a => a.QRToken)
                .IsUnique();

            // Prevent duplicate attendance

            modelBuilder.Entity<Attendance>()
                .HasIndex(a => new
                {
                    a.AttendanceSessionId,
                    a.StudentId
                })
                .IsUnique();
        }

        // Set audit fields for synchronous and asynchronous saves

        private void UpdateUserAuditFields()
        {
            var entries = ChangeTracker.Entries<User>();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedOn = DateTime.Now;
                    entry.Entity.UpdatedOn = null;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedOn = DateTime.Now;

                    entry.Property(x => x.CreatedOn).IsModified = false;
                }
            }
        }

        public override int SaveChanges()
        {
            UpdateUserAuditFields();

            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            UpdateUserAuditFields();

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
