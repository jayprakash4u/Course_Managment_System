using Microsoft.EntityFrameworkCore;
using Online_Course_Managment_System_Api.Entities;

namespace Online_Course_Managment_System_Api.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)
        {
           
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<Lesson> Lessons { get; set; }

        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===== User Entity Configuration =====
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.FullName)
                    .IsRequired()
                    .HasMaxLength(100);
                    
                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(255);
                    
                entity.Property(e => e.PasswordHash)
                    .IsRequired()
                    .HasMaxLength(500);
                    
                entity.Property(e => e.Role)
                    .IsRequired()
                    .HasMaxLength(50);
                    
                // Unique index on Email
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // ===== Course Entity Configuration =====
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(200);
                    
                entity.Property(e => e.Description)
                    .HasMaxLength(2000);
                    
                entity.Property(e => e.Price)
                    .HasPrecision(18, 2);
                    
                entity.Property(e => e.Level)
                    .IsRequired()
                    .HasMaxLength(50);
                    
                // Relationship: Course -> Instructor (User)
                entity.HasOne(e => e.Instructor)
                    .WithMany(u => u.Courses)
                    .HasForeignKey(e => e.InstructorId)
                    .OnDelete(DeleteBehavior.Restrict);
                    
                // Relationship: Course -> Modules
                entity.HasMany(e => e.Modules)
                    .WithOne(m => m.Course)
                    .HasForeignKey(m => m.CourseId)
                    .OnDelete(DeleteBehavior.Cascade);
                    
                // Relationship: Course -> Enrollments
                entity.HasMany(e => e.Enrollments)
                    .WithOne(en => en.Course)
                    .HasForeignKey(en => en.CourseId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== Module Entity Configuration =====
            modelBuilder.Entity<Module>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.CourseId)
                    .IsRequired();
                    
                // Relationship: Module -> Lessons
                entity.HasMany(e => e.Lessons)
                    .WithOne(l => l.Module)
                    .HasForeignKey(l => l.ModuleId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== Lesson Entity Configuration =====
            modelBuilder.Entity<Lesson>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.VideoUrl)
                    .IsRequired()
                    .HasMaxLength(500);
                    
                entity.Property(e => e.DurationMinutes)
                    .IsRequired();
                    
                entity.Property(e => e.ModuleId)
                    .IsRequired();
                    
                // Index for faster lookups
                entity.HasIndex(e => e.ModuleId);
            });

            // ===== Enrollment Entity Configuration =====
            modelBuilder.Entity<Enrollment>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                entity.Property(e => e.EnrolledAt)
                    .IsRequired();
                    
                entity.Property(e => e.PaymentsStatus)
                    .IsRequired();
                    
                entity.Property(e => e.StudentId)
                    .IsRequired();
                    
                entity.Property(e => e.CourseId)
                    .IsRequired();
                    
                // Relationship: Enrollment -> Student (User)
                entity.HasOne(e => e.Students)
                    .WithMany(u => u.Enrollments)
                    .HasForeignKey(e => e.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);
                    
                // Composite index for faster queries
                entity.HasIndex(e => new { e.StudentId, e.CourseId }).IsUnique();
            });
        }
    }
}
