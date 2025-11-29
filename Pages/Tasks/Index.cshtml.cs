using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using BloomAgenda.Data;
using BloomAgenda.Models;
using Microsoft.AspNetCore.Mvc;

namespace BloomAgenda.Pages.Tasks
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

        public IList<TodoItem> Tasks { get; set; } = new List<TodoItem>();

        public async Task OnGetAsync()
        {
            var userId = _userManager.GetUserId(User);

            Tasks = await _context.TodoItems
                .Where(t => t.UserId == userId)
                .OrderBy(t => t.IsDone)
                .ThenBy(t => t.DueDate)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostToggle(int id)
        {
            var task = await _context.TodoItems.FindAsync(id);

            if (task != null)
            {
                task.IsDone = !task.IsDone;
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}
