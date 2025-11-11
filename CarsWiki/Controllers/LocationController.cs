using CarsWiki.Data;
using CarsWiki.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarsWiki.Controllers
{
    public class LocationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ApplicationDbContext Context => this._context;

        public UserManager<IdentityUser> UserManager => this._userManager;

        public LocationController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            this._context = context;
            this._userManager = userManager;
        }

        public ActionResult Index()
        {
            var query = this.Context.Locations.AsQueryable();

            return View(query.ToList());
        }

        public async Task<IActionResult> Details(int id)
        {
            var location = await this.Context.Locations
            .Include(l => l.Characters)
            .Include(l => l.LocationAppearances)
            .ThenInclude(n=>n.Appearance)
            .FirstOrDefaultAsync(c => c.Id == id);

            if (location == null)
            {
                return NotFound();
            }

            return View(location);
        }

        public ActionResult Create()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Location location, IFormFile ImageFile)
        {
            try
            {
                var currentUser = await this._userManager.GetUserAsync(this.User);
                if (currentUser == null)
                {
                    return Unauthorized();
                }

                location.AuthorId = currentUser.Id;
                location.Author = currentUser;
                if (this.ModelState.IsValid)
                {
                    if (ImageFile != null && ImageFile.Length > 0)
                    {
                        using var ms = new MemoryStream();
                        await ImageFile.CopyToAsync(ms);
                        location.ImageData = ms.ToArray();
                        location.ImageMimeType = ImageFile.ContentType;
                    }

                    _context.Add(location);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }

                return View(location);
            }
            catch
            {
                return View(location);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var location = await this.Context.Locations
            .FirstOrDefaultAsync(c => c.Id == id);

            var currentUserId = _userManager.GetUserId(User);

            var isAdmin = User.IsInRole("Admin");

            if (location?.AuthorId != currentUserId && !isAdmin)
            {
                return Forbid();
            }

            if (location == null)
            {
                return NotFound();
            }

            return View(location);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Location location, IFormFile? imageFile)
        {
            if (id != location.Id)
            {
                return NotFound();
            }

            var currentUserId = _userManager.GetUserId(User);

            var isAdmin = User.IsInRole("Admin");

            
            var existing = await _context.Locations.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }
            if (existing.AuthorId != currentUserId && !isAdmin)
            {
                return Forbid();
            }

            ModelState.Remove("Author");
            ModelState.Remove("AuthorId");
            if (ModelState.IsValid)
            {
                existing.Name = location.Name;
                existing.Description = location.Description;

                if (imageFile != null && imageFile.Length > 0)
                {
                    using var ms = new MemoryStream();
                    await imageFile.CopyToAsync(ms);
                    existing.ImageData = ms.ToArray();
                    existing.ImageMimeType = imageFile.ContentType;
                }

                await Context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(location);
        }

        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Delete(int id)
        {

            var locataion = await this.Context.Locations
            .FirstOrDefaultAsync(c => c.Id == id);

            if (locataion == null)
            {
                return NotFound();
            }

            return View(locataion);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var locataion = await Context.Locations.FindAsync(id);
            if (locataion != null)
            {
                Context.Locations.Remove(locataion);
                await Context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
