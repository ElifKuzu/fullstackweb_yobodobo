using Microsoft.AspNetCore.Mvc;

namespace Basics.Controllers;

public class BootcampController : Controller
{
    public IActionResult Index()
    {
        var kurslar = new List<Models.Bootcamp>
        {
            new Models.Bootcamp
            {
                Id = 1,
                Name = "Full Stack Web Development",
                Description = "Learn to build web applications using modern technologies.",
                Image = "1.png"
            },
            new Models.Bootcamp
            {
                Id = 2,
                Name = "Data Science",
                Description = "Learn to analyze and interpret complex data.",
                Image = "2.png"
            }
        };
        return View(kurslar);
    }
    public IActionResult List()
    {
        var kurslar = new List<Models.Bootcamp>
        {
            new Models.Bootcamp
            {
                Id = 1,
                Name = "Full Stack Web Development",
                Description = "Learn to build web applications using modern technologies."
                
            },
            new Models.Bootcamp
            {
                Id = 2,
                Name = "Data Science",
                Description = "Learn to analyze and interpret complex data."
            }
        };
        return View(kurslar);
    }
}