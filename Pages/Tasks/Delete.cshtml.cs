using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BloomAgenda.Data;
using BloomAgenda.Models;
using Microsoft.AspNetCore.Authorization;

namespace BloomAgenda.Pages.Tasks
{
    [Authorize]
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public TodoItem Task { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var task = await _context.TodoItems.FindAsync(id);

            if (task == null)
                return NotFound();

            Task = task;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var task = await _context.TodoItems.FindAsync(Task.Id);

            if (task == null)
                return NotFound();

            _context.TodoItems.Remove(task);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
