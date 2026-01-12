using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BloomAgenda.Data;
using BloomAgenda.Models;
using Microsoft.AspNetCore.Authorization;       

namespace BloomAgenda.Pages.Notes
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
        public Note Note { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var note = await _context.Notes.FindAsync(id);
            if (note == null)
                return NotFound();

            Note = note;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

        
            var existing = await _context.Notes
                .FirstOrDefaultAsync(n => n.Id == Note.Id);

            if (existing == null)
                return NotFound();

            existing.Title = Note.Title;
            existing.Content = Note.Content;

            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }

    }
}
