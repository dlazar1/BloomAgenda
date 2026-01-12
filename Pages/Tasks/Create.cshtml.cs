using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BloomAgenda.Data;
using BloomAgenda.Models;
using Microsoft.AspNetCore.Authorization;

namespace BloomAgenda.Pages.Tasks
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
        public TodoItem Task { get; set; } = new();

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            var userId = _userManager.GetUserId(User);
            Task.UserId = userId;

            if (!ModelState.IsValid)
                return Page();

            _context.TodoItems.Add(Task);
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
