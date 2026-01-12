using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BloomAgenda.Data;
using BloomAgenda.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace BloomAgenda.Pages.Calendar
{
    [Authorize]
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public EditModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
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
            if (!ModelState.IsValid)
                return Page();

            var userId = _userManager.GetUserId(User);

          
            var ev = await _context.AgendaEvents
                .FirstOrDefaultAsync(e => e.Id == Event.Id && e.UserId == userId);

            if (ev == null)
                return NotFound();

           
            ev.Title = Event.Title;
            ev.Date = Event.Date;
            ev.Description = Event.Description;
            ev.StartTime = Event.StartTime;
            ev.EndTime = Event.EndTime;

         
            await _context.SaveChangesAsync();

            return RedirectToPage("View", new { date = Event.Date.ToString("yyyy-MM-dd") });
        }

    }
}
