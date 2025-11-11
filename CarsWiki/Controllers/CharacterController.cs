using CarsWiki.Data;
using CarsWiki.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CarsWiki.Controllers
{
    public class CharacterController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ApplicationDbContext Context => this._context;

        public UserManager<IdentityUser> UserManager => this._userManager;

        public CharacterController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            this._context = context;
            this._userManager = userManager;
        }
        public ActionResult Index()
        {
            var query = Context.Characters.AsQueryable();

            return View(query.ToList());
        }

        public async Task<IActionResult> Details(int id)
        {
            if (id == null) return NotFound();

            var character = await _context.Characters
                .Include(c => c.CharacterAppearances)
                    .ThenInclude(ca => ca.Appearance)
                 .Include(c => c.CharacterLocations)
                 .ThenInclude(cl => cl.Location)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (character == null) return NotFound();

            return View(character);
        }


        [Authorize]
        public async Task<ActionResult> Create()
        {
            await LoadSelectLists();

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create(Character character, int firstAppearanceId, List<int> AppearanceIds, List<int> LocationIds, IFormFile imageFile)
        {
            //ModelState.Remove("FirstAppearance.Name");
            if (!ModelState.IsValid)
            {
                await LoadSelectLists();
                return View();
            }
            var user = await UserManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            character.Author = user;
            character.AuthorId = user.Id;

            if (imageFile != null && imageFile.Length > 0)
            {
                using var ms = new MemoryStream();
                await imageFile.CopyToAsync(ms);
                character.ImageData = ms.ToArray();
                character.ImageMimeType = imageFile.ContentType;
            }

            character.FirstAppearance = await Context.Appearances.FindAsync(firstAppearanceId);
            Context.Characters.Add(character);
            await Context.SaveChangesAsync();

            if (AppearanceIds != null)
            {
                foreach (var appearanceId in AppearanceIds)
                {
                    _context.CharacterAppearances.Add(new CharacterAppearance
                    {
                        CharacterId = character.Id,
                        AppearanceId = appearanceId
                    });
                }
            }

            if (LocationIds != null)
            {
                foreach(var locationId in LocationIds)
                {
                    _context.CharacterLocations.Add(new CharacterLocation
                    {
                        CharacterId = character.Id,
                        LocationId = locationId
                    });
                }
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadSelectLists()
        {
            ViewBag.Appearances = new SelectList(await Context.Appearances.ToListAsync(), "Id", "Title");
            ViewBag.FirstAppearances = new SelectList(await Context.Appearances.ToListAsync(), "Id", "Title");
            ViewBag.Authors = new SelectList(await Context.Users.ToListAsync(), "Id", "UserName");
            ViewBag.Locations = new SelectList(await Context.Locations.ToListAsync(), "Id", "Name");
        }

        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            var character = await Context.Characters
                .FirstOrDefaultAsync(c => c.Id == id);

            var currentUserId = _userManager.GetUserId(User);

            var isAdmin = User.IsInRole("Admin");

            if (character.AuthorId != currentUserId && !isAdmin)
            {
                return Forbid();
            }
            if (character == null)
            {
                return NotFound();
            }

            // Single select — FirstAppearance
            ViewBag.FirstAppearances = new SelectList(
                await Context.Appearances.ToListAsync(),
                "Id", "Title", character.FirstAppearance?.Id
            );

            // Multi-select — Appearances
            this.ViewBag.Appearances = new MultiSelectList(
                await Context.Appearances.ToListAsync(),
                "Id", "Title", character.CharacterAppearances?.Select(a => a.Appearance.Id)
            );

            // Multi-select — Locations
            ViewBag.Locations = new MultiSelectList(
                await Context.Locations.ToListAsync(),
                "Id", "Name", character.Locations?.Select(l => l.Id)
            );

            return View(character);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Character character, int firstAppearanceId, List<int> selectedAppearances, List<int> selectedLocations, IFormFile imageFile)
        {
            var existing = await Context.Characters.FindAsync(character.Id);
            if (existing == null)
            {
                return NotFound();
            }

            var currentUserId = _userManager.GetUserId(User);

            var isAdmin = User.IsInRole("Admin");

            if (existing.AuthorId != currentUserId && !isAdmin)
            {
                return Forbid();
            }

            var user = await UserManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            if (ModelState.IsValid)
            {
                existing.Description = character.Description;
                existing.Name = character.Name;
                existing.PrototypeVehicle = character.PrototypeVehicle;
                existing.VoiceActors = character.VoiceActors;

                if (imageFile != null && imageFile.Length > 0)
                {
                    using var ms = new MemoryStream();
                    await imageFile.CopyToAsync(ms);
                    existing.ImageData = ms.ToArray();
                    existing.ImageMimeType = imageFile.ContentType;
                }

                existing.FirstAppearance = await Context.Appearances.FindAsync(firstAppearanceId);

                if (selectedAppearances != null)
                {
                    var existingAppearances = _context.CharacterAppearances
                        .Where(ca => ca.CharacterId == character.Id);
                    _context.CharacterAppearances.RemoveRange(existingAppearances);
                    foreach (var appearanceId in selectedAppearances)
                    {
                        _context.CharacterAppearances.Add(new CharacterAppearance
                        {
                            CharacterId = character.Id,
                            AppearanceId = appearanceId
                        });
                    }
                }

                if (selectedLocations != null)
                {
                    var existingLocations = _context.CharacterLocations
                        .Where(cl => cl.CharacterId == character.Id);
                    _context.CharacterLocations.RemoveRange(existingLocations);
                    foreach (var locationId in selectedLocations)
                    {
                        _context.CharacterLocations.Add(new CharacterLocation
                        {
                            CharacterId = character.Id,
                            LocationId = locationId
                        });
                    }
                }

                await Context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(character);
        }

        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Delete(int id)
        {
            var character = await this.Context.Characters
            .FirstOrDefaultAsync(c => c.Id == id);

            if (character == null)
            {
                return NotFound();
            }

            return View(character); ;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var character = await Context.Characters.FindAsync(id);
            if (character != null)
            {
                Context.Characters.Remove(character);
                await Context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
