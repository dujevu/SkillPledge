using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace SkillPledge.Models
{
    public class Company
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }

        [StringLength(2048)]
        [Url]
        public string? Website { get; set; }

        [StringLength(200)]
        public string? Location { get; set; }

        [Required]
        public string OwnerId { get; set; } = string.Empty;

        public IdentityUser Owner { get; set; } = null!;

        public ICollection<Internship> Internships { get; set; } = new List<Internship>();
    }
}
