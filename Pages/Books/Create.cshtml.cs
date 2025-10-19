using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Matei_Alessia_Lab2.Data;
using Matei_Alessia_Lab2.Models;
using System.Linq;

namespace Matei_Alessia_Lab2.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly Matei_Alessia_Lab2Context _context;

        public CreateModel(Matei_Alessia_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        public IActionResult OnGet()
        {
            var authors = _context.Author
                .Select(a => new
                {
                    ID = a.ID,
                    FullName = a.FirstName + " " + a.LastName
                })
                .ToList();

            var publishers = _context.Publisher.ToList();

            Console.WriteLine($"Autori în DB: {authors.Count}, Edituri în DB: {publishers.Count}");

            ViewData["AuthorID"] = new SelectList(authors, "ID", "FullName");
            ViewData["PublisherID"] = new SelectList(publishers, "ID", "PublisherName");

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

            _context.Book.Add(Book);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}
