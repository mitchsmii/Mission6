using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission6.Models;

namespace Mission6.Controllers;

public class HomeController : Controller
{
    private FormContext _context;

    public HomeController(FormContext temp)
    {
        _context = temp;
    }
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult AboutJoel()
    {
        return View();
    }
    
    public IActionResult Form()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Form(Form response)
    {
        _context.Form.Add((response));
        _context.SaveChanges();
        
        return View("Index");
    }
    
}