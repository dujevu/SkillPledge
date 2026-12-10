using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Models;

namespace SkillPledge.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Internship> Internships => Set<Internship>();

        public DbSet<Application> Applications => Set<Application>();

        public DbSet<Company> Companies => Set<Company>();

        public DbSet<Skill> Skills => Set<Skill>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Company>(entity =>
            {
                entity.HasIndex(company => company.OwnerId)
                    .IsUnique();

                entity.HasOne(company => company.Owner)
                    .WithOne()
                    .HasForeignKey<Company>(company => company.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(company => company.Internships)
                    .WithOne(internship => internship.Company)
                    .HasForeignKey(internship => internship.CompanyId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Internship>(entity =>
            {
                entity.HasIndex(internship => internship.IsActive);
                entity.HasIndex(internship => internship.ApplicationDeadline);
            });

            modelBuilder.Entity<Application>(entity =>
            {
                entity.HasIndex(application => new { application.StudentId, application.InternshipId })
                    .IsUnique();
                entity.HasIndex(application => application.InternshipId);

                entity.HasOne(application => application.Student)
                    .WithMany()
                    .HasForeignKey(application => application.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(application => application.Internship)
                    .WithMany(internship => internship.Applications)
                    .HasForeignKey(application => application.InternshipId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Skill>(entity =>
            {
                entity.HasIndex(skill => skill.Name)
                    .IsUnique();
            });

            modelBuilder.Entity<Internship>()
                .HasMany(internship => internship.RequiredSkills)
                .WithMany(skill => skill.Internships)
                .UsingEntity(join => join.ToTable("InternshipSkills"));
        }
    }
}
