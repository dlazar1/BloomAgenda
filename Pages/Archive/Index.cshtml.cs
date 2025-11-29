using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BloomAgenda.Data;
using BloomAgenda.Models;
using Microsoft.AspNetCore.Identity;

namespace BloomAgenda.Pages.Archive
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public IndexModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<AgendaEvent> PastEvents { get; set; } = new();

        public async Task OnGetAsync()
        {
            var userId = _userManager.GetUserId(User);
            var today = DateTime.Now.Date;

            PastEvents = await _context.AgendaEvents
                .Where(e => e.UserId == userId && e.Date < today)
                .OrderByDescending(e => e.Date)
                .ToListAsync();
        }
    }
}
