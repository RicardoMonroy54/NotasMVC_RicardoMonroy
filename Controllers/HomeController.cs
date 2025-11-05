// ---------------------------------------------------------------
//  CREADO POR RICARDO MONROY 
//
// Si estás leyendo esto, profe… sepa que no fue fácil.  
// Hubo lágrimas, desvelos, cafés fríos y más errores de compilación 
// que líneas de código. 
//
// Este proyecto sobrevivió a migraciones imposibles, 
// dependencias rebeldes y versiones que se negaban a coexistir.  
// Pero contra todo pronóstico... la nota definitiva fue calculada. 
//
// Algunos dirán que fue suerte, otros que fue ChatGPT…  
// la verdad es que fue una mezcla de fe, café y pura terquedad. 
//
// Si este código corre, es lógica.  
// Si calcula bien... es arte
//
// – Ricardo Monroy, programando con fe.
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NotasMVC.Models;

namespace NotasMVC.Controllers;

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
