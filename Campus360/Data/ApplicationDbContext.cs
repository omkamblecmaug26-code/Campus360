using Campus360.Models;
using Microsoft.EntityFrameworkCore;

namespace Campus360.Data
{
    public class ApplicationDbContext:DbContext
    {
       public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
           
        }

        public DbSet<Department> Departments { get; set; } = null!;
        public DbSet<Faculty> Faculties { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Notice> Notices { get; set; } = null!;
        public DbSet<AttendanceSession> AttendanceSessions { get; set; } = null!;
        public DbSet<Attendance> Attendances { get; set; } = null!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Faculty>()
                .HasOne(f => f.User)
                .WithOne(u => u.Faculty)
                .HasForeignKey<Faculty>(f => f.UserId);

            modelBuilder.Entity<Faculty>()
                .HasOne(f => f.Department)
                .WithMany()
                .HasForeignKey(f => f.DepartmentId);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.User)
                .WithOne(u => u.Student)
                .HasForeignKey<Student>(s => s.UserId);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Department)
                .WithMany()
                .HasForeignKey(s => s.DepartmentId);

            modelBuilder.Entity<Notice>()
                .HasOne(n => n.CreatedBy)
                .WithMany()
                .HasForeignKey(n => n.CreatedByUserId);
modelBuilder.Entity<AttendanceSession>()
    .HasOne(a => a.Faculty)
    .WithMany()
    .HasForeignKey(a => a.FacultyId)
    .OnDelete(DeleteBehavior.Restrict);

modelBuilder.Entity<Attendance>()
    .HasOne(a => a.AttendanceSession)
    .WithMany(s => s.Attendances)
    .HasForeignKey(a => a.AttendanceSessionId)
    .OnDelete(DeleteBehavior.Restrict);

modelBuilder.Entity<Attendance>()
    .HasOne(a => a.Student)
    .WithMany()
    .HasForeignKey(a => a.StudentId)
    .OnDelete(DeleteBehavior.Restrict);
modelBuilder.Entity<AttendanceSession>()
    .HasIndex(a => a.QRToken)
    .IsUnique();

modelBuilder.Entity<Attendance>()
    .HasIndex(a => new { a.AttendanceSessionId, a.StudentId })
    .IsUnique();
        }

        public override int SaveChanges()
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

                    // Prevent changing original creation date
                    entry.Property(x => x.CreatedOn).IsModified = false;
                }
            }

            return base.SaveChanges();
        }
    }

}
