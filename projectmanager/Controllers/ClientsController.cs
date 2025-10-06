using Microsoft.AspNetCore.Mvc;
namespace projectmanager.Controllers;

public class ClientsController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}