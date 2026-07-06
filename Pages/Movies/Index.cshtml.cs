using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MovieMayhem.DataAccess;

namespace MovieMayhem.Pages.Movies
{
    public class IndexModel : PageModel
    {
        private readonly MovieMayhem.DataAccess.MovieMayhemContext _context;

        public IndexModel(MovieMayhem.DataAccess.MovieMayhemContext context)
        {
            _context = context;
        }

        public IList<Movie> Movies { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Movies = await _context.Movies
                .Include(m => m.Genre)
                .ToListAsync();

            switch (Request.Query["sort"])
            {
                case "title":
                    Movies = Movies.OrderBy(m => m.Title).ToList();
                    break;
                case "director":
                    Movies = Movies.OrderBy(m => m.Director).ToList();
                    break;
                case "year":
                    Movies = Movies.OrderBy(m => m.Year).ToList();
                    break;
                case "genre":
                    Movies = Movies.OrderBy(m => m.Genre.Name).ToList();
                    break;
            }           
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
