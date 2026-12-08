using CIDM4390Final.Data;
using CIDM4390Final.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CIDM4390Final.Pages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Guestlist Guest { get; set; } = new();

    [BindProperty]
    public bool AcceptedTerms { get; set; }

    [TempData]
    public string? StatusMessage { get; set; }

    public void OnGet()
    {
        if (TempData["TermsAccepted"] is true)
        {
            AcceptedTerms = true;
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!AcceptedTerms)
        {
            ModelState.AddModelError(nameof(AcceptedTerms), "You must accept the Terms of Service before continuing.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        _db.Guestlist.Add(Guest);
        await _db.SaveChangesAsync();

        TempData["TermsAccepted"] = true;
        StatusMessage = Guest.MailerOptIn
            ? "Thank you! Access granted. You are opted in for marketing."
            : "Thank you! Access granted. You are not opted in for marketing.";

        return RedirectToPage();
    }
}
