using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BloomAgenda.Data;
using BloomAgenda.Models;
using Microsoft.AspNetCore.Authorization;

namespace BloomAgenda.Pages.Tasks
{
    [Authorize]
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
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
            if (!ModelState.IsValid)
                return Page();

            var existing = await _context.TodoItems
                .FirstOrDefaultAsync(t => t.Id == Task.Id);

            if (existing == null)
                return NotFound();

            
            existing.Title = Task.Title;
            existing.Description = Task.Description;
            existing.DueDate = Task.DueDate;
            existing.IsDone = Task.IsDone;

            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }

    }
}
