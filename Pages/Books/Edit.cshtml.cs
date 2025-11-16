using Matei_Alessia_Lab2.Data;
using Matei_Alessia_Lab2.Models;
using Matei_Alessia_Lab2.Pages.Books; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Microsoft.AspNetCore.Authorization;

namespace Matei_Alessia_Lab2.Pages.Books
{
    [Authorize(Roles = "Admin")]
    public class EditModel : BookCategoriesPageModel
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
                .Include(b => b.BookCategories).ThenInclude(b => b.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Book == null)
                return NotFound();

            PopulateAssignedCategoryData(_context, Book);

            var authors = await _context.Author
                .Select(a => new
                {
                    ID = a.ID,
                    FullName = a.FirstName + " " + a.LastName
                })
                .AsNoTracking()
                .ToListAsync();

            var publishers = await _context.Publisher
                .AsNoTracking()
                .ToListAsync();

            ViewData["AuthorID"] = new SelectList(authors, "ID", "FullName", Book.AuthorID);
            ViewData["PublisherID"] = new SelectList(publishers, "ID", "PublisherName", Book.PublisherID);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id, string[] selectedCategories)
        {
            if (id == null)
                return NotFound();

            var bookToUpdate = await _context.Book
                .Include(i => i.Publisher)
                .Include(b => b.Author)
                .Include(i => i.BookCategories)
                    .ThenInclude(i => i.Category)
                .FirstOrDefaultAsync(s => s.ID == id);

            if (bookToUpdate == null)
                return NotFound();

            if (await TryUpdateModelAsync<Book>(
                bookToUpdate,
                "Book",
                i => i.Title, i => i.AuthorID,
                i => i.Price, i => i.PublishingDate, i => i.PublisherID))
            {
                UpdateBookCategories(_context, selectedCategories, bookToUpdate);
                await _context.SaveChangesAsync();
                return RedirectToPage("./Index");
            }

            UpdateBookCategories(_context, selectedCategories, bookToUpdate);
            PopulateAssignedCategoryData(_context, bookToUpdate);

          
            var authors = await _context.Author
                .Select(a => new
                {
                    ID = a.ID,
                    FullName = a.FirstName + " " + a.LastName
                })
                .AsNoTracking()
                .ToListAsync();

            var publishers = await _context.Publisher
                .AsNoTracking()
                .ToListAsync();

            ViewData["AuthorID"] = new SelectList(authors, "ID", "FullName", bookToUpdate.AuthorID);
            ViewData["PublisherID"] = new SelectList(publishers, "ID", "PublisherName", bookToUpdate.PublisherID);

            return Page();
        }

    }

}
