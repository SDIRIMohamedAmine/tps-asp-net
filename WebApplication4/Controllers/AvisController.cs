using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestoManager_X.Models.RestosModel;

namespace WebApplication4.Controllers
{
    public class AvisController : Controller
    {
        private readonly RestosDbContext _context;

        public AvisController(RestosDbContext context)
        {
            _context = context;
        }

        // GET: Avis
        public async Task<IActionResult> Index()
        {
            var restosDbContext = _context.Avis.Include(a => a.LeResto);
            return View(await restosDbContext.ToListAsync());
        }

        // GET: Avis/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var avis = await _context.Avis
                .Include(a => a.LeResto)
                .FirstOrDefaultAsync(m => m.CodeAvis == id);
            if (avis == null)
            {
                return NotFound();
            }

            return View(avis);
        }

        // GET: Avis/Create
        public IActionResult Create()
        {
            ViewData["NumResto"] = new SelectList(_context.Restaurants, "CodeResto", "NomResto");
            return View();
        }

        // POST: Avis/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        public async Task<IActionResult> Create(Avis avis)
        {
            try
            {
                // On s'assure que le restaurant existe avant d'ajouter
                var restoExists = _context.Restaurants.Any(r => r.CodeResto == avis.NumResto);
                if (!restoExists)
                {
                    return Content("Erreur : Le restaurant avec l'ID " + avis.NumResto + " n'existe pas.");
                }

                _context.Add(avis);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Regarde bien si l'erreur parle de "TAvis" ou de "admin.TAvis"
                return Content("Erreur lors de la création de l'avis : " + ex.InnerException?.Message ?? ex.Message);
            }
        }

        // GET: Avis/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var avis = await _context.Avis.FindAsync(id);
            if (avis == null)
            {
                return NotFound();
            }
            ViewData["NumResto"] = new SelectList(_context.Restaurants, "CodeResto", "NomResto", avis.NumResto);
            return View(avis);
        }
        private bool AvisExists(int id)
        {
            return _context.Avis.Any(e => e.CodeAvis == id);
        }

        // POST: Avis/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CodeAvis,NomPersonne,Note,Commentaire,NumResto")] Avis avis)
        {
            if (id != avis.CodeAvis)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(avis);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AvisExists(avis.CodeAvis))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["NumResto"] = new SelectList(_context.Restaurants, "CodeResto", "NomResto", avis.NumResto);
            return View(avis);
        }

        // GET: Avis/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var avis = await _context.Avis
                .Include(a => a.LeResto)
                .FirstOrDefaultAsync(m => m.CodeAvis == id);
            if (avis == null)
            {
                return NotFound();
            }

            return View(avis);
        }

        // POST: Avis/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var avis = await _context.Avis.FindAsync(id);
            if (avis != null)
            {
                _context.Avis.Remove(avis);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Avis/FiltrerParResto/5
        public async Task<IActionResult> FiltrerParResto(int? id)
        {
            if (id == null) return NotFound();

            // Requête LINQ pour récupérer les avis d'un resto précis
            var avis = await (from a in _context.Avis
                              where a.NumResto == id
                              select a).ToListAsync();

            ViewBag.RestoId = id;
            return View(avis);
        }
    }
}
