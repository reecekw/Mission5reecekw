using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission5reecekw.Models;

namespace Mission5reecekw.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() //Index
    {
        return View();
    }

    public IActionResult Privacy() //Privacy ?
    {
        return View();
    }
    public IActionResult Calculator() //Calculator
    {
        return View();
    }
    
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}