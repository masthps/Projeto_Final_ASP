using Microsoft.AspNetCore.Mvc;

namespace LocacaoMidias.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    // Sem restrição de verbo: o handler de exceções reexecuta a requisição original (GET ou POST).
    public IActionResult Error()
    {
        return View();
    }
}
