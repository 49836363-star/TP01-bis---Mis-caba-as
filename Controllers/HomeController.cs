using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Tp1Bis.Models;

namespace Tp1Bis.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        Complejo c1= new Complejo();
        ViewBag.Complejo= c1.DevolverCabañas();
        return View();
    }

    public IActionResult SelectCabaña(int id)
    {
        Complejo c1= new Complejo();
        ViewBag.cabaña = c1.GetCabaña(id);
        ViewBag.ID= id;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
