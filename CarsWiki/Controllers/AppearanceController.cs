using CarsWiki.Data;
using CarsWiki.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CarsWiki.Controllers
{
    public class AppearanceController : Controller
    {
        private readonly ApplicationDbContext _context; 
        private readonly UserManager<IdentityUser> _userManager;

        public ApplicationDbContext Context => this._context;

        public UserManager<IdentityUser> UserManager => this._userManager;

        public AppearanceController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            this._context = context;
            this._userManager = userManager;
        }
        public ActionResult Index()
        {
            var query = this.Context.Appearances.AsQueryable();
            var a = query.ToList();
            return View(query.ToList());
        }

        public async Task<IActionResult> Details(int id)
        {
            var appearance = await this.Context.Appearances
                .Include(a => a.Author)
                .Include(a => a.CharacterAppearances)
                    .ThenInclude(ca => ca.Character)
                .Include(a => a.LocationAppearances)
                    .ThenInclude(la => la.Location)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (appearance == null)
            {
                return NotFound();
            }

            return View(appearance);
        }
        [Authorize]
        public ActionResult Create()
        {
            ViewBag.Locations = new MultiSelectList(_context.Locations, "Id", "Name");
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Appearance appearance, List<int> LocationIds, IFormFile ImageFile)
        {
            try
            {
                var currentUser = await this._userManager.GetUserAsync(this.User);
                if (currentUser == null)
                {
                    return Unauthorized();
                }

                appearance.AuthorId = currentUser.Id;
                appearance.Author = currentUser;
                if (this.ModelState.IsValid)
                {
                    if (ImageFile != null && ImageFile.Length > 0)
                    {
                        using var ms = new MemoryStream();
                        await ImageFile.CopyToAsync(ms);
                        appearance.ImageData = ms.ToArray();
                        appearance.ImageMimeType = ImageFile.ContentType;
                    }

                    _context.Add(appearance);
                    await _context.SaveChangesAsync(); 
                    foreach (var locId in LocationIds)
                    {
                        var locApp = new LocationAppearance
                        {
                            AppearanceId = appearance.Id,
                            LocationId = locId
                        };
                        _context.LocationAppearances.Add(locApp);
                    }

                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }

                return View(appearance);
            }
            catch
            {
                return View(appearance);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var appearance = await Context.Appearances
                .Include(c => c.CharacterAppearances)
                .ThenInclude(f => f.Character)
                .FirstOrDefaultAsync(c => c.Id == id);

            var currentUserId = _userManager.GetUserId(User);

            var isAdmin = User.IsInRole("Admin");

            if (appearance?.AuthorId != currentUserId && !isAdmin)
            {
                return Forbid();
            }

            if (appearance == null)
            {
                return NotFound();
            }

            return View(appearance);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Appearance appearance, List<int> LocationIds, IFormFile? imageFile)
        {
            var currentUserId = _userManager.GetUserId(User);

            var existing = await Context.Appearances.FindAsync(id);

            if (existing == null)
            {
                return NotFound();
            }

            var isAdmin = User.IsInRole("Admin");

            if (existing.AuthorId != currentUserId && !isAdmin)
            {
                return Forbid();
            }

            if (id != existing.Id)
            {
                return NotFound();
            }

            ModelState.Remove("Author");
            ModelState.Remove("AuthorId");

            if (ModelState.IsValid)
            {
                existing.Name = appearance.Name;
                existing.Title = appearance.Title;
                existing.Description = appearance.Description;
                existing.Year = appearance.Year;

                if (imageFile != null && imageFile.Length > 0)
                {
                    using var ms = new MemoryStream();
                    await imageFile.CopyToAsync(ms);
                    existing.ImageData = ms.ToArray();
                    existing.ImageMimeType = imageFile.ContentType;
                }

                var existingAppearances = _context.LocationAppearances
                        .Where(ca => ca.AppearanceId == appearance.Id);
                _context.LocationAppearances.RemoveRange(existingAppearances);

                foreach (var locId in LocationIds)
                {
                    var locApp = new LocationAppearance
                    {
                        AppearanceId = appearance.Id,
                        LocationId = locId
                    };
                    _context.LocationAppearances.Add(locApp);
                }

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(appearance);
        }

        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var appearance = await this.Context.Appearances
            .FirstOrDefaultAsync(c => c.Id == id);

            if (appearance == null)
            {
                return NotFound();
            }

            return View(appearance);
        }
        [Authorize]
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var appearance = await Context.Appearances.FindAsync(id);
            if (appearance != null)
            {
                Context.Appearances.Remove(appearance);
                await Context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
