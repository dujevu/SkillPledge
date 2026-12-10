using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Data;
using SkillPledge.Models;
using SkillPledge.ViewModels;

namespace SkillPledge.Controllers;

[Authorize]
public class ApplicationsController(
    ApplicationDbContext dbContext,
    UserManager<IdentityUser> userManager,
    IWebHostEnvironment environment,
    ILogger<ApplicationsController> logger) : Controller
{
    private const long MaximumCvSize = 5 * 1024 * 1024;
    private static readonly byte[] PdfSignature = [0x25, 0x50, 0x44, 0x46, 0x2D];

    [HttpGet]
    public async Task<IActionResult> Create(int internshipId, CancellationToken cancellationToken)
    {
        var internship = await FindOpenInternshipAsync(internshipId, cancellationToken);
        if (internship is null)
        {
            return NotFound();
        }

        return View(CreateViewModel(internship));
    }

    [HttpGet]
    public IActionResult Submitted()
    {
        var internshipTitle = TempData["SubmittedInternshipTitle"] as string;
        var companyName = TempData["SubmittedCompanyName"] as string;
        if (string.IsNullOrEmpty(internshipTitle) || string.IsNullOrEmpty(companyName))
        {
            return RedirectToAction("Internships", "Home");
        }

        return View(new InternshipApplicationViewModel
        {
            InternshipTitle = internshipTitle,
            CompanyName = companyName
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(MaximumCvSize + 128 * 1024)]
    public async Task<IActionResult> Create(InternshipApplicationViewModel model, CancellationToken cancellationToken)
    {
        var internship = await FindOpenInternshipAsync(model.InternshipId, cancellationToken);
        if (internship is null)
        {
            return NotFound();
        }

        model.InternshipTitle = internship.Title;
        model.CompanyName = internship.Company.Name;

        if (model.CvFile is null)
        {
            ModelState.AddModelError(nameof(model.CvFile), "Priložite životopis u PDF formatu.");
        }
        else if (model.CvFile.Length == 0 || model.CvFile.Length > MaximumCvSize ||
            !string.Equals(Path.GetExtension(model.CvFile.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(nameof(model.CvFile), "Životopis mora biti PDF datoteka veličine do 5 MB.");
        }
        else if (!await HasPdfSignatureAsync(model.CvFile, cancellationToken))
        {
            ModelState.AddModelError(nameof(model.CvFile), "Odabrana datoteka nije valjana PDF datoteka.");
        }

        var studentId = userManager.GetUserId(User);
        if (string.IsNullOrEmpty(studentId))
        {
            return Unauthorized();
        }

        var alreadyApplied = await dbContext.Applications
            .AnyAsync(application => application.StudentId == studentId && application.InternshipId == model.InternshipId, cancellationToken);
        if (alreadyApplied)
        {
            ModelState.AddModelError(string.Empty, "Već ste poslali prijavu za ovu praksu.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var cvReference = Guid.NewGuid().ToString("N");
        var cvDirectory = Path.Combine(environment.ContentRootPath, "App_Data", "Cvs");
        Directory.CreateDirectory(cvDirectory);
        var cvPath = Path.Combine(cvDirectory, $"{cvReference}.pdf");

        var cvFileWritten = false;
        try
        {
            await using var fileStream = new FileStream(
                cvPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 81920,
                useAsync: true);
            await model.CvFile!.CopyToAsync(fileStream, cancellationToken);
            cvFileWritten = true;
        }
        finally
        {
            if (!cvFileWritten)
            {
                TryDeleteCv(cvPath, cvReference);
            }
        }

        dbContext.Applications.Add(new Application
        {
            CoverLetter = model.CoverLetter,
            CvFileReference = cvReference,
            InternshipId = internship.Id,
            StudentId = studentId
        });

        var applicationSaved = false;
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            applicationSaved = true;
        }
        finally
        {
            if (!applicationSaved)
            {
                TryDeleteCv(cvPath, cvReference);
            }
        }

        TempData["SubmittedInternshipTitle"] = internship.Title;
        TempData["SubmittedCompanyName"] = internship.Company.Name;
        return RedirectToAction(nameof(Submitted));
    }

    private async Task<Internship?> FindOpenInternshipAsync(int internshipId, CancellationToken cancellationToken)
    {
        var now = DateTimeOffset.UtcNow;
        return await dbContext.Internships
            .AsNoTracking()
            .Include(internship => internship.Company)
            .FirstOrDefaultAsync(internship => internship.Id == internshipId &&
                internship.IsActive &&
                (!internship.ApplicationDeadline.HasValue || internship.ApplicationDeadline >= now), cancellationToken);
    }

    private static InternshipApplicationViewModel CreateViewModel(Internship internship) => new()
    {
        InternshipId = internship.Id,
        InternshipTitle = internship.Title,
        CompanyName = internship.Company.Name
    };

    private static async Task<bool> HasPdfSignatureAsync(IFormFile file, CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();
        var signature = new byte[PdfSignature.Length];
        var bytesRead = await stream.ReadAsync(signature, cancellationToken);
        return bytesRead == PdfSignature.Length && signature.AsSpan().SequenceEqual(PdfSignature);
    }

    private void TryDeleteCv(string cvPath, string cvReference)
    {
        try
        {
            System.IO.File.Delete(cvPath);
        }
        catch (IOException exception)
        {
            logger.LogError(exception, "Unable to remove the unreferenced CV file {CvReference}.", cvReference);
        }
        catch (UnauthorizedAccessException exception)
        {
            logger.LogError(exception, "Unable to remove the unreferenced CV file {CvReference}.", cvReference);
        }
    }
}
