using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Test261226.Model;
using Test261226_2.Models;
using Test261226_2.HomeViewModels;

namespace Test261226_2.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {

            var OpaHarald = new Opa();
            OpaHarald.Vorname = "Harald";
            OpaHarald.Nachname = "Lehmann";
            OpaHarald.Geburtstdatum = new DateTime(1955, 5, 2);
            var Alter = OpaHarald.getAlter();
            var model = new HomeViewModel();
            model.Opa = OpaHarald;
            model.Titel = "Ein Titel";

            return View(model);
        }

        public IActionResult Privacy()
        {

            var OpaHarald = new Opa();
            OpaHarald.Vorname = "Harald";
            OpaHarald.Nachname = "Lehmann";
            OpaHarald.Geburtstdatum = new DateTime(1955, 5, 2);
            var Alter = OpaHarald.getAlter();
            var model = new HomeViewModel();
            model.Opa = OpaHarald;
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
