using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mission6.Models;

namespace Mission6.Controllers;

public class HomeController : Controller
{
    private MoviesContext _context;

    public HomeController(MoviesContext temp)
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
        ViewBag.Majors = _context.Categories.ToList();
        return View();
    }

    [HttpPost]
    public IActionResult Form(Movies response)
    {
        _context.Movies.Add((response));
        _context.SaveChanges();
        
        return View("Index");
    }

    public IActionResult ViewMovies()
    {
        var applications = _context.Movies
            .Include(m => m.Categories)
            .OrderBy(x => x.Title).ToList();

        return View(applications);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var movie = _context.Movies.Find(id);
        if (movie == null) return RedirectToAction("ViewMovies");
        ViewBag.Majors = _context.Categories.ToList();
        return View(movie);
    }

    [HttpPost]
    public IActionResult Edit(Movies movie)
    {
        _context.Movies.Update(movie);
        _context.SaveChanges();
        return RedirectToAction("ViewMovies");
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var movie = _context.Movies.Find(id);
        if (movie != null)
        {
            _context.Movies.Remove(movie);
            _context.SaveChanges();
        }
        return RedirectToAction("ViewMovies");
    }
}