using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using UsedCarsApp.Models;
using UsedCarsApp;
using System;
using System.Diagnostics;

namespace UsedCarsApp.Controllers
{
    public class HomeController : Controller
    {

        IStringLocalizer<SharedResource> localizer;
        public HomeController(IStringLocalizer<SharedResource> localizer, ILogger<HomeController> logger)
        {
            this.localizer = localizer;
            _logger = logger;
        }

        private readonly ILogger<HomeController> _logger;


        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Kontakt()
        {
            ViewData["Title"] = localizer["Title_Contact"];
            return View();
        }

        public IActionResult SetCulture(string culture, string sourceUrl)
        {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new
             RequestCulture(culture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
                );
            return Redirect(sourceUrl);
        }

        [Authorize]
        public IActionResult Dodavanje(Auto auto)
        {
            if (string.IsNullOrEmpty(auto.Marka))
            {
                ModelState.AddModelError("Marka", localizer["Required_Marka"]);
            }

            if (string.IsNullOrEmpty(auto.Model))
            {
                ModelState.AddModelError("Model", localizer["Required_Model"]);
            }

            if (auto.Godiste == null)
            {
                ModelState.AddModelError("Godiste", localizer["Required_Godiste"]);
            }
            else if (auto.Godiste > DateTime.Now || auto.Godiste < DateTime.Now.AddYears(-150))
            {
                ModelState.AddModelError("Godiste", localizer["Invalid_Godiste"]);
            }

            if (string.IsNullOrEmpty(auto.Zapremina))
            {
                ModelState.AddModelError("Zapremina", localizer["Required_Zapremina"]);
            }

            if (string.IsNullOrEmpty(auto.Snaga))
            {
                ModelState.AddModelError("Snaga", localizer["Required_Snaga"]);
            }

            if (string.IsNullOrEmpty(auto.Gorivo))
            {
                ModelState.AddModelError("Gorivo", localizer["Required_Gorivo"]);
            }

            if (string.IsNullOrEmpty(auto.Karoserija))
            {
                ModelState.AddModelError("Karoserija", localizer["Required_Karoserija"]);
            }

            if (string.IsNullOrEmpty(auto.Opis))
            {
                ModelState.AddModelError("Opis", localizer["Required_Opis"]);
            }

            if (string.IsNullOrEmpty(auto.Cena))
            {
                ModelState.AddModelError("Cena", localizer["Required_Cena"]);
            }

            if (string.IsNullOrEmpty(auto.Kontakt))
            {
                ModelState.AddModelError("Kontakt", localizer["Required_Kontakt"]);
            }

            if (ModelState.IsValid)
            {
                Oglasi.AddOglas(auto);
                TempData["Marka"] = auto.Marka + " " + auto.Model;
                return RedirectToAction("Dodavanje");
            }
            else
            {
                return View();
            }
        }


        public IActionResult About()
        {
            ViewData["Title"] = localizer["Title_About"];
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var success = Oglasi.RemoveOglas(id);
            if (!success)
            {
                return NotFound();
            }

            TempData["Message"] = localizer["Message_Deleted"];

            return RedirectToAction("Index");
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
