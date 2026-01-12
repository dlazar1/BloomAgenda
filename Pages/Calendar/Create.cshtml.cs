using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BloomAgenda.Data;
using BloomAgenda.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
namespace BloomAgenda.Pages.Calendar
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
        public AgendaEvent Event { get; set; } = new();

        public void OnGet(string date)
        {
            // Daca intri pe Create din View, data vine în route
            Event.Date = DateTime.Parse(date);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Event.UserId = _userManager.GetUserId(User);

            if (!ModelState.IsValid)
                return Page();

            _context.AgendaEvents.Add(Event);
            await _context.SaveChangesAsync();

            // dupa adaugare → mergem la lista zilei respective
            return RedirectToPage("View", new { date = Event.Date.ToString("yyyy-MM-dd") });
        }
    }
}
