using Microsoft.AspNetCore.Mvc;
using EventEaseSystem.Data;
using EventEaseSystem.Models;
using EventEaseSystem.Services;
using System.IO;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace EventEaseSystem.Controllers
{
    public class VenueController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly AzureBlobStorageService _blobStorage;

        public VenueController(ApplicationDbContext context, AzureBlobStorageService blobStorage)
        {
            _context = context;
            _blobStorage = blobStorage;
        }

        
        public async Task<IActionResult> Index()
        {
            return View(await _context.Venues.ToListAsync());
        }

        
        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("VenueName,Location,Capacity,Description,ImageUrl")] Venue venue, IFormFile imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null)
                {
                    venue.ImageUrl = await _blobStorage.UploadImageAsync(imageFile.OpenReadStream(),
                        $"venues/{Guid.NewGuid()}-{Path.GetFileName(imageFile.FileName)}",
                        imageFile.ContentType);
                }
                _context.Add(venue);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(venue);
        }

        
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venue = await _context.Venues.FindAsync(id);
            if (venue == null)
            {
                return NotFound();
            }
            return View(venue);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("VenueId,VenueName,Location,Capacity,Description,ImageUrl")] Venue venue, IFormFile imageFile)
        {
            if (id != venue.VenueId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (imageFile != null)
                    {
                        
                        if (!string.IsNullOrEmpty(venue.ImageUrl))
                        {
                            var fileName = venue.ImageUrl.Split('/').Last();
                            await _blobStorage.DeleteImageAsync(fileName);
                        }
                        venue.ImageUrl = await _blobStorage.UploadImageAsync(imageFile.OpenReadStream(),
                            $"venues/{Guid.NewGuid()}-{Path.GetFileName(imageFile.FileName)}",
                            imageFile.ContentType);
                    }
                    _context.Update(venue);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VenueExists(venue.VenueId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(venue);
        }

        private bool VenueExists(int id)
        {
            return _context.Venues.Any(e => e.VenueId == id);
        }
    }
}