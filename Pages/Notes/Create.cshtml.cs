using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using BloomAgenda.Data;
using BloomAgenda.Models;
using Microsoft.AspNetCore.Authorization;

namespace BloomAgenda.Pages.Notes
{
    [Authorize]
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CreateModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public Note Note { get; set; } = new();

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            var userId = _userManager.GetUserId(User);
            Note.UserId = userId;

            if (!ModelState.IsValid)
                return Page();

            _context.Notes.Add(Note);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
