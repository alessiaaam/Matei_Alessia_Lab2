using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Matei_Alessia_Lab2.Data;
using Matei_Alessia_Lab2.Models;
using System.Linq;

namespace Matei_Alessia_Lab2.Pages.Books
{
    public class EditModel : PageModel
    {
        private readonly Matei_Alessia_Lab2Context _context;

        public EditModel(Matei_Alessia_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Book = await _context.Book
                        .Include(b => b.Publisher)
                        .Include(b => b.Author)
                        .FirstOrDefaultAsync(m => m.ID == id);

            if (Book == null)
                return NotFound();

           
            var authors = _context.Author
                .Select(a => new
                {
                    ID = a.ID,
                    FullName = a.FirstName + " " + a.LastName
                })
                .ToList();

            var publishers = _context.Publisher.ToList();

            ViewData["AuthorID"] = new SelectList(authors, "ID", "FullName", Book.AuthorID);
            ViewData["PublisherID"] = new SelectList(publishers, "ID", "PublisherName", Book.PublisherID);

            return Page();
        }


        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["AuthorID"] = new SelectList(_context.Author.ToList(), "ID", "FullName", Book.AuthorID);
                ViewData["PublisherID"] = new SelectList(_context.Publisher.ToList(), "ID", "PublisherName", Book.PublisherID);
                return Page();
            }

            _context.Attach(Book).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
