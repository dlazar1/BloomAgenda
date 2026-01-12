using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BloomAgenda.Data;
using BloomAgenda.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
namespace BloomAgenda.Pages.Calendar
{
    [Authorize]
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DeleteModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public AgendaEvent Event { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var ev = await _context.AgendaEvents.FindAsync(id);

            if (ev == null)
                return NotFound();

            Event = ev;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var ev = await _context.AgendaEvents.FindAsync(Event.Id);
            if (ev == null)
                return NotFound();

            _context.AgendaEvents.Remove(ev);
            await _context.SaveChangesAsync();

            return RedirectToPage("View", new { date = ev.Date.ToString("yyyy-MM-dd") });
        }

    }
}
