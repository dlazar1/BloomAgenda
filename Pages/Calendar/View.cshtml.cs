using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BloomAgenda.Data;
using BloomAgenda.Models;
using Microsoft.AspNetCore.Identity;

namespace BloomAgenda.Pages.Calendar
{
    public class ViewModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ViewModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public DateTime Date { get; set; }
        public List<AgendaEvent> Events { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(string date)
        {
            if (string.IsNullOrEmpty(date))
                return RedirectToPage("Index");

            Date = DateTime.Parse(date);

            var userId = _userManager.GetUserId(User);

            Events = await _context.AgendaEvents
                .Where(e => e.UserId == userId && e.Date.Date == Date.Date)
                .OrderBy(e => e.StartTime)
                .ToListAsync();

            return Page();
        }
    }
}
