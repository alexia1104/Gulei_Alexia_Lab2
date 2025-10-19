using Gulei_Alexia_Lab2.Data;
using Gulei_Alexia_Lab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Gulei_Alexia_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Gulei_Alexia_Lab2.Data.Gulei_Alexia_Lab2Context _context;

        public IndexModel(Gulei_Alexia_Lab2.Data.Gulei_Alexia_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get;set; } = default!;

        [BindProperty(SupportsGet = true)]
        public int? AuthorID { get; set; }
        public SelectList? AuthorsSL { get; set; }
        public async Task OnGetAsync()
        {

            var authors = await _context.Author.Select(a => new { a.ID, Name = a.FirstName + " " + a.LastName }).ToListAsync();

            AuthorsSL = new SelectList(authors, "ID", "Name", AuthorID);

            var query = _context.Book
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .AsNoTracking()
                .AsQueryable();

            if (AuthorID.HasValue)
            {
                query = query.Where(b => b.AuthorID == AuthorID.Value);
            }

            Book = await query.ToListAsync();
        }
    }
}
