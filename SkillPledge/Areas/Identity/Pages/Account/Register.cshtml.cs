using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SkillPledge.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class RegisterModel(
    UserManager<IdentityUser> userManager,
    SignInManager<IdentityUser> signInManager) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public IActionResult OnGet(string? returnUrl = null)
    {
        ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : Url.Content("~/");
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : Url.Content("~/");
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = new IdentityUser
        {
            UserName = Input.Email,
            Email = Input.Email
        };
        var result = await userManager.CreateAsync(user, Input.Password);

        if (result.Succeeded)
        {
            await signInManager.SignInAsync(user, isPersistent: false);
            return LocalRedirect(ReturnUrl!);
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, GetLocalizedError(error.Code));
        }

        return Page();
    }

    private static string GetLocalizedError(string code) => code switch
    {
        "DuplicateEmail" or "DuplicateUserName" => "Račun s tom adresom e-pošte već postoji.",
        "InvalidEmail" => "Unesite valjanu adresu e-pošte.",
        "PasswordTooShort" => "Lozinka mora sadržavati najmanje 6 znakova.",
        "PasswordRequiresNonAlphanumeric" => "Lozinka mora sadržavati poseban znak.",
        "PasswordRequiresDigit" => "Lozinka mora sadržavati broj.",
        "PasswordRequiresLower" => "Lozinka mora sadržavati malo slovo.",
        "PasswordRequiresUpper" => "Lozinka mora sadržavati veliko slovo.",
        "PasswordRequiresUniqueChars" => "Lozinka mora sadržavati više različitih znakova.",
        _ => "Račun nije moguće izraditi. Provjerite unesene podatke i pokušajte ponovno."
    };

    public class InputModel
    {
        [Required(ErrorMessage = "Unesite adresu e-pošte.")]
        [EmailAddress(ErrorMessage = "Unesite valjanu adresu e-pošte.")]
        [Display(Name = "Adresa e-pošte")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Unesite lozinku.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Lozinka mora sadržavati najmanje {2} znakova.")]
        [DataType(DataType.Password)]
        [Display(Name = "Lozinka")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Potvrdite lozinku.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Lozinka i potvrda lozinke nisu jednake.")]
        [Display(Name = "Potvrdite lozinku")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
