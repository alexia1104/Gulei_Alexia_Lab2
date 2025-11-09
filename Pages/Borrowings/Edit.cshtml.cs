using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Gulei_Alexia_Lab2.Data;
using Gulei_Alexia_Lab2.Models;

namespace Gulei_Alexia_Lab2.Pages.Borrowings
{
    public class EditModel : PageModel
    {
        private readonly Gulei_Alexia_Lab2.Data.Gulei_Alexia_Lab2Context _context;

        public EditModel(Gulei_Alexia_Lab2.Data.Gulei_Alexia_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Borrowing Borrowing { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // var borrowing =  await _context.Borrowing.FirstOrDefaultAsync(m => m.ID == id);
            // if (borrowing == null)
            // {
            //     return NotFound();
            // }
            // Borrowing = borrowing;
            //ViewData["BookID"] = new SelectList(_context.Book, "ID", "ID");
            //ViewData["MemberID"] = new SelectList(_context.Member, "ID", "ID");
            // return Page();

            Borrowing = await _context.Borrowing
            .Include(b => b.Member)
            .Include(b => b.Book)
            .ThenInclude(b => b.Author)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.ID == id);

            if (Borrowing == null) return NotFound();

            var bookList = _context.Book
                .Include(b => b.Author)
                .Select(x => new
                {
                    x.ID,
                    BookFullName = x.Title + " - " + x.Author.LastName + " " + x.Author.FirstName
                })
                .ToList();

            ViewData["BookID"] = new SelectList(bookList, "ID", "BookFullName", Borrowing.BookID);

            ViewData["MemberID"] = new SelectList(_context.Member, "ID", "FullName", Borrowing.MemberID);

            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            //if (!ModelState.IsValid)
            //{
            //    return Page();
            //}

            //_context.Attach(Borrowing).State = EntityState.Modified;

            //try
            //{
            //    await _context.SaveChangesAsync();
            //}
            //catch (DbUpdateConcurrencyException)
            //{
            //    if (!BorrowingExists(Borrowing.ID))
            //    {
            //        return NotFound();
            //    }
            //    else
            //    {
            //        throw;
            //    }
            //}

            //return RedirectToPage("./Index");

            if (!ModelState.IsValid)
            {
                var bookList = _context.Book
                    .Include(b => b.Author)
                    .Select(x => new
                    {
                        x.ID,
                        BookFullName = x.Title + " - " + x.Author.LastName + " " + x.Author.FirstName
                    })
                    .ToList();

                ViewData["BookID"] = new SelectList(bookList, "ID", "BookFullName", Borrowing?.BookID);
                ViewData["MemberID"] = new SelectList(_context.Member, "ID", "FullName", Borrowing?.MemberID);
                return Page();
            }

            _context.Attach(Borrowing).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }

        private bool BorrowingExists(int id)
        {
            return _context.Borrowing.Any(e => e.ID == id);
        }
    }
}
