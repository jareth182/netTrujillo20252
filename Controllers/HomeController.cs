using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using netTrujillo.Models;

namespace netTrujillo.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    [HttpPost]
    public IActionResult RegistrarJugador(JugadorLoL jugador)
    {
        if (ModelState.IsValid)
        {
            ViewData["mensaje"] = $"Gracias \"{jugador.Nombre}\" por haberte registrado a nuestro juego de LoL.";
        }
        return View("Index");
    }

    public IActionResult Index()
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
