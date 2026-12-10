using System.ComponentModel.DataAnnotations;

namespace SkillPledge.Models
{
    public class Internship
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(5000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Location { get; set; }

        [StringLength(100)]
        public string? EmploymentType { get; set; }

        public DateTimeOffset PostedAt { get; set; } = DateTimeOffset.UtcNow;

        public DateTimeOffset? ApplicationDeadline { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDemonstration { get; set; }

        public int CompanyId { get; set; }

        public Company Company { get; set; } = null!;

        public ICollection<Skill> RequiredSkills { get; set; } = new List<Skill>();

        public ICollection<Application> Applications { get; set; } = new List<Application>();
    }
}
