using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SkillPledge.ViewModels;

public class InternshipApplicationViewModel
{
    public int InternshipId { get; set; }

    public string InternshipTitle { get; set; } = string.Empty;

    public string CompanyName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Unesite motivacijsko pismo.")]
    [StringLength(5000, MinimumLength = 20, ErrorMessage = "Motivacijsko pismo mora sadržavati između 20 i 5000 znakova.")]
    [Display(Name = "Motivacijsko pismo")]
    public string CoverLetter { get; set; } = string.Empty;

    [Display(Name = "Životopis (PDF, najviše 5 MB)")]
    public IFormFile? CvFile { get; set; }
}
