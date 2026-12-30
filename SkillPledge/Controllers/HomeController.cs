using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Data;
using SkillPledge.Models;
using System.Diagnostics;

namespace SkillPledge.Controllers
{
    public class HomeController(ApplicationDbContext dbContext) : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Internships()
        {
            try
            {
                var now = DateTimeOffset.UtcNow;
                var internships = await dbContext.Internships
                    .AsNoTracking()
                    .Where(internship => internship.IsActive &&
                        (!internship.ApplicationDeadline.HasValue || internship.ApplicationDeadline >= now))
                    .Include(internship => internship.Company)
                    .Include(internship => internship.RequiredSkills)
                    .OrderByDescending(internship => internship.PostedAt)
                    .ToListAsync();

                return View(internships);
            }
            catch
            {
                return View(new List<Internship>());
            }
        }

        public IActionResult Students()
        {
            return View();
        }

        public IActionResult Companies()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
