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

            var OpaHarald = new Person();
            OpaHarald.Vorname = "Harald";
            OpaHarald.Nachname = "Lehmann";
            OpaHarald.Geburtstdatum = new DateTime(1955, 5, 2);
            var model = new HomeViewModel();
            model.Personen.Add(OpaHarald);
            model.Titel = "Ein Titel";

            var OmaConny = new Person();
            OmaConny.Vorname = "Cornelia";
            OmaConny.Nachname = OpaHarald.Nachname;
            OmaConny.Geburtstdatum = new DateTime(1956, 6, 27);
            model.Personen.Add(OmaConny);

            var Milan = new Person();
            Milan.Vorname = "Milan";
            Milan.Nachname = "Ahmed - " + OpaHarald.Nachname;
            Milan.Geburtstdatum = new DateTime(2017, 5, 15);
            model.Personen.Add(Milan);

            var Franziska = new Person();
            Franziska.Vorname = "Franziska";
            Franziska.Nachname = OpaHarald.Nachname;
            Franziska.Geburtstdatum = new DateTime(1980, 11, 13);
            model.Personen.Add(Franziska);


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
