using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkillPledge.Models;

namespace SkillPledge.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        await dbContext.Database.MigrateAsync(cancellationToken);

        var mono = await GetOrCreateCompanyAsync(
            dbContext,
            userManager,
            "demo-company-owner-mono",
            "Mono",
            "Tvrtka iz Osijeka koja razvija prilagođeni softver i AI proizvode.",
            "https://www.mono.software",
            cancellationToken);
        var inchoo = await GetOrCreateCompanyAsync(
            dbContext,
            userManager,
            "demo-company-owner-inchoo",
            "Inchoo",
            "Tvrtka iz Osijeka specijalizirana za razvoj e-trgovina i digitalnih rješenja.",
            "https://inchoo.hr",
            cancellationToken);

        var internships = new[]
        {
            new InternshipSeed(mono, ".NET Developer", "Sudjelujte u izradi demonstracijske web-aplikacije uz C#, ASP.NET Core i SQL Server.", "C#", "ASP.NET Core", "SQL Server"),
            new InternshipSeed(mono, "QA Automation Developer", "Upoznajte automatizirano testiranje web-aplikacija i izradite demonstracijske testove.", "C#", "Automatizirano testiranje", "Git"),
            new InternshipSeed(mono, "AI Software Developer", "Istražite demonstracijsku integraciju AI usluge u postojeću softversku aplikaciju.", "C#", "AI", "REST API"),
            new InternshipSeed(inchoo, "Frontend Developer za e-trgovinu", "Izradite demonstracijsko korisničko sučelje za internetsku trgovinu koristeći moderne web-tehnologije.", "JavaScript", "HTML", "CSS"),
            new InternshipSeed(inchoo, "E-commerce Software Developer", "Upoznajte arhitekturu demonstracijske e-trgovine, njezine integracije i razvoj prilagođenih funkcionalnosti.", "PHP", "E-trgovina", "Git")
        };

        var skillsByName = new Dictionary<string, Skill>(StringComparer.OrdinalIgnoreCase);
        foreach (var seed in internships)
        {
            var exists = await dbContext.Internships
                .AnyAsync(internship => internship.Title == seed.Title && internship.CompanyId == seed.Company.Id, cancellationToken);
            if (exists)
            {
                continue;
            }

            var skills = new List<Skill>();
            foreach (var skillName in seed.Skills)
            {
                if (!skillsByName.TryGetValue(skillName, out var skill))
                {
                    skill = await dbContext.Skills.SingleOrDefaultAsync(skill => skill.Name == skillName, cancellationToken);
                    if (skill is null)
                    {
                        skill = new Skill { Name = skillName };
                        dbContext.Skills.Add(skill);
                    }

                    skillsByName.Add(skillName, skill);
                }

                skills.Add(skill);
            }

            dbContext.Internships.Add(new Internship
            {
                Title = seed.Title,
                Description = seed.Description,
                Location = "Osijek, Hrvatska",
                EmploymentType = "Studentska praksa",
                IsActive = true,
                IsDemonstration = true,
                Company = seed.Company,
                RequiredSkills = skills
            });
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static async Task<Company> GetOrCreateCompanyAsync(
        ApplicationDbContext dbContext,
        UserManager<IdentityUser> userManager,
        string ownerUserName,
        string name,
        string description,
        string website,
        CancellationToken cancellationToken)
    {
        var company = await dbContext.Companies.SingleOrDefaultAsync(company => company.Name == name, cancellationToken);
        if (company is not null)
        {
            return company;
        }

        var owner = await userManager.FindByNameAsync(ownerUserName);
        if (owner is null)
        {
            owner = new IdentityUser { UserName = ownerUserName };
            var result = await userManager.CreateAsync(owner);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(error => $"{error.Code}: {error.Description}"));
                throw new InvalidOperationException($"Unable to create the demonstration owner for {name}: {errors}");
            }
        }

        company = new Company
        {
            Name = name,
            Description = description,
            Website = website,
            Location = "Osijek, Hrvatska",
            OwnerId = owner.Id
        };
        dbContext.Companies.Add(company);
        await dbContext.SaveChangesAsync(cancellationToken);
        return company;
    }

    private sealed record InternshipSeed(Company Company, string Title, string Description, params string[] Skills);
}
