using CarsWiki.Data;
using CarsWiki.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarsWiki.Controllers
{
    public class SearchController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SearchController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string search)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                return View(new SearchViewModel());
            }

            var characters = await _context.Characters
                .Where(c => c.Name.Contains(search) || c.Description.Contains(search))
                .ToListAsync();

            var appearances = await _context.Appearances
                .Where(a => a.Name.Contains(search) || a.Description.Contains(search) || a.Title.Contains(search))
                .ToListAsync();

            var locations = await _context.Locations
                .Where(l => l.Name.Contains(search) || l.Description.Contains(search))
                .ToListAsync();

            var model = new SearchViewModel
            {
                SearchTerm = search,
                Characters = characters,
                Appearances = appearances,
                Locations = locations
            };

            return View(model);
        }
    }
}
