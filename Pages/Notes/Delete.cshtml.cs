using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BloomAgenda.Data;
using BloomAgenda.Models;
using Microsoft.AspNetCore.Authorization;

namespace BloomAgenda.Pages.Notes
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
            var note = await _context.Notes.FindAsync(Note.Id);
            if (note == null)
                return NotFound();

            _context.Notes.Remove(note);
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
