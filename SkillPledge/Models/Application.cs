using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace SkillPledge.Models
{
    public enum ApplicationStatus
    {
        Submitted,
        Reviewing,
        Accepted,
        Rejected
    }

    public class Application
    {
        public int Id { get; set; }

        [Required]
        [StringLength(5000)]
        public string CoverLetter { get; set; } = string.Empty;

        [Required]
        [StringLength(512, MinimumLength = 1)]
        [RegularExpression(@"^[A-Za-z0-9_-]+$")]
        public string CvFileReference { get; set; } = string.Empty;

        public DateTimeOffset SubmittedAt { get; set; } = DateTimeOffset.UtcNow;

        public ApplicationStatus Status { get; set; } = ApplicationStatus.Submitted;

        public int InternshipId { get; set; }

        public Internship Internship { get; set; } = null!;

        [Required]
        public string StudentId { get; set; } = string.Empty;

        public IdentityUser Student { get; set; } = null!;
    }
}
