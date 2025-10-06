using Microsoft.AspNetCore.Mvc;
namespace projectmanager.Controllers;

public class ProjectsController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
    
    [HttpGet("Projects/Details/{id:int}")]
    public IActionResult Details([FromRoute] int id)
    {
        return View(id);
    }
}