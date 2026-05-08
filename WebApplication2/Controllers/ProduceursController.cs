using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models.Cinema;
namespace WebApplication2.Controllers
{
    public class ProduceursController : Controller
    {
        private readonly CinemaDbContext _context;

        public ProduceursController(CinemaDbContext context)
        {
            _context = context;
        }
        // GET: ProduceursController
        public IActionResult Index()
        {
            var producers = _context.Produceurs.ToList();
            return View(producers);
 
        }

        // GET: ProduceursController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ProduceursController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ProduceursController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Produceur producer)
        {
            if (ModelState.IsValid)
            {
                _context.Add(producer);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(producer);
        }

        // GET: ProduceursController/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producer = _context.Produceurs.Find(id);

            if (producer == null)
            {
                return NotFound();
            }

            return View(producer);
        }

        // POST: ProduceursController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Produceur producer)
        {
            if (id != producer.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Update(producer);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(producer);
        }


        // GET: ProduceursController/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producer = _context.Produceurs.Find(id);

            if (producer == null)
            {
                return NotFound();
            }

            return View(producer);
        }

        // POST: ProduceursController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var producer = _context.Produceurs.Find(id);

            if (producer != null)
            {
                _context.Produceurs.Remove(producer);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> ProdsAndTheirMovies()
        {
            var producers = await _context.Produceurs.Include(p => p.Movies).ToListAsync();
            return View(producers);
        }
        public async Task<IActionResult> ProdsAndTheirMovies_UsingModel()
        {
            var result = from p in _context.Produceurs
                         join m in _context.Movies
                         on p.Id equals m.ProducerId
                         select new ProdMovie
                         {
                             pName = p.Name,
                             pNat = p.Nationality,
                             mTitle = m.Title,
                             mGenre = m.Genre
                         };

            return View(result.ToList());
        }
        public IActionResult Details(int? id)
{
    if (id == null)
    {
        return NotFound();
    }

    var producer = _context.Produceurs.Find(id);

    if (producer == null)
    {
        return NotFound();
    }

    return View(producer);
}


    }
}
