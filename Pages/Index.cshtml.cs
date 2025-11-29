using BloomAgenda.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BloomAgenda.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public void OnGet()
        {

        }

        public List<TodoItem> TodayTasks { get; set; } = new();
        public List<Note> RecentNotes { get; set; } = new();
        public List<AgendaEvent> UpcomingEvents { get; set; } = new();


    }
}
