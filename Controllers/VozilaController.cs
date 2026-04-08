using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UsedCarsApp.Models;

namespace UsedCarsApp.Controllers
{
    public class VozilaController : Controller
    {
        private readonly VozilaContext _context;

        public VozilaController(VozilaContext context)
        {
            _context = context;
        }

        // GET: Vozila
        public async Task<IActionResult> Index()
        {
            return View(await _context.Vozila.ToListAsync());
        }

        // GET: Vozila/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var vozilo = _context.Vozila
                .FirstOrDefault(a => a.Id == id);

            if (vozilo == null)
            {
                return NotFound();
            }

            return View( vozilo);
        }
    }
}
