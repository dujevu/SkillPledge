using System.ComponentModel.DataAnnotations;

namespace SkillPledge.Models
{
    public class Skill
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public ICollection<Internship> Internships { get; set; } = new List<Internship>();
    }
}
