using Microsoft.AspNetCore.Mvc;
using MobileMech.Models;
using System.Diagnostics;

namespace MobileMech.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    /*public async Task<IActionResult> Index()
    {
        // Fetch photos from Google Places API
        var photos = await _placesService.GetPlacePhotosAsync(10);

        var viewModel = new PhotoGalleryViewModel
        {
            BusinessName = photos.DisplayName,
            Photos = photos.Photos.Select(p => new PRU.Models.PhotoViewModel
            {
                PhotoUri = p.PhotoUri,
                Attribution = p.Attribution
            }).ToList()
        };

        return View(viewModel);
    }*/

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult PhotoGallery()
    {
        return View();
    }

    public IActionResult FullGallery()
    {
        return View();
    }

    public IActionResult Services()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
