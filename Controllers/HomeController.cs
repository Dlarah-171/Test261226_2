using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using Test261226_2.Data;
using Test261226_2.Models;
using Test261226_2.HomeViewModels;

namespace Test261226_2.Controllers
{
    public class HomeController : Controller
    {
        private readonly HaraldDbContext _dbContext;

        public HomeController(HaraldDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IActionResult> Index()
        {
            var model = new HomeViewModel
            {
                Titel = "Personen aus der Datenbank",
                Personen = await _dbContext.Personen.AsNoTracking().ToListAsync()
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            var model = new HomeViewModel();
            model.Titel = "Ein Titel";

            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
