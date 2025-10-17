using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VideoLibrary.Models;
using VideoLibrary.MVC.Models;

namespace VideoLibrary.MVC.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public ViewResult RequestForm()
    {
        return View();
    }

    [HttpPost]

    public ViewResult RequestForm(VideoRequest videoRequest)
    {
        Repository.AddRequest(videoRequest);
        return View("Confirmation",videoRequest);
    }

    [HttpGet]
    public ViewResult AllVideosForm()
    {
        return View();
    }
    [HttpPost]
    public ViewResult AllVideosForm(AllVideos allVideos)
    {
        return View();
    }
    [HttpGet]
    public ViewResult AvailableVideosForm()
    {
        return View();
    }
    public ViewResult AvailableVideosForm(AvailableVideos availableVideos)
    {
        return View();
    }


    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
