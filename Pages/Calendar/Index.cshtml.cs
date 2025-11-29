using Microsoft.AspNetCore.Mvc.RazorPages;
using BloomAgenda.Data;
using BloomAgenda.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BloomAgenda.Pages.Calendar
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

        public DateTime CurrentMonth { get; set; }
        public DateTime PreviousMonth => CurrentMonth.AddMonths(-1);
        public DateTime NextMonth => CurrentMonth.AddMonths(1);

        public Dictionary<DateTime, List<AgendaEvent>> EventsByDay { get; set; }
            = new Dictionary<DateTime, List<AgendaEvent>>();

        public List<DateTime?> Days { get; set; } = new();

        public async Task OnGetAsync(string? month)
        {
            CurrentMonth = month != null
                ? DateTime.Parse(month + "-01")
                : new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

            var start = CurrentMonth;
            var end = CurrentMonth.AddMonths(1).AddDays(-1);

            int offset = ((int)start.DayOfWeek + 6) % 7;

            for (int i = 0; i < offset; i++) Days.Add(null);
            for (int day = 1; day <= end.Day; day++)
                Days.Add(new DateTime(start.Year, start.Month, day));

            var userId = _userManager.GetUserId(User);

            var events = await _context.AgendaEvents
                .Where(e => e.UserId == userId &&
                            e.Date >= start &&
                            e.Date <= end)
                .ToListAsync();

            foreach (var ev in events)
            {
                var date = ev.Date.Date;
                if (!EventsByDay.ContainsKey(date))
                    EventsByDay[date] = new List<AgendaEvent>();

                EventsByDay[date].Add(ev);
            }
        }
    }
}
