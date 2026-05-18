using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LocationBTP.Data;
using LocationBTP.Models.Entities;
using LocationBTP.Models.Enums;

namespace LocationBTP.Controllers
{
    public class CautionsController : Controller
    {
        private readonly AppDbContext _context;

        public CautionsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var cautions = await _context.Cautions
                .Include(c => c.Contrat)
                    .ThenInclude(c => c.Reservation)
                        .ThenInclude(r => r.Client)
                .Include(c => c.Contrat)
                    .ThenInclude(c => c.Reservation)
                        .ThenInclude(r => r.Machine)
                .OrderByDescending(c => c.Contrat.DateSignature)
                .ToListAsync();
            return View(cautions);
        }

        [HttpPost]
        public async Task<IActionResult> Rembourser(int id)
        {
            var caution = await _context.Cautions
                .Include(c => c.Contrat)
                    .ThenInclude(c => c.Reservation)
                        .ThenInclude(r => r.Machine)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (caution == null) return NotFound();

            caution.Statut = StatutCaution.Remboursee;
            caution.DateRemboursement = DateTime.Now;

            if (caution.Contrat?.Reservation?.Machine != null)
                caution.Contrat.Reservation.Machine.Statut = StatutMachine.Disponible;

            if (caution.Contrat != null)
                caution.Contrat.Statut = StatutContrat.Termine;

            if (caution.Contrat?.Reservation != null)
                caution.Contrat.Reservation.Statut = StatutReservation.Terminee;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Retenir(int id, string notes)
        {
            var caution = await _context.Cautions
                .Include(c => c.Contrat)
                    .ThenInclude(c => c.Reservation)
                        .ThenInclude(r => r.Machine)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (caution == null) return NotFound();

            caution.Statut = StatutCaution.Retenue;
            caution.Notes = notes;

            if (caution.Contrat?.Reservation?.Machine != null)
                caution.Contrat.Reservation.Machine.Statut = StatutMachine.Disponible;

            if (caution.Contrat != null)
                caution.Contrat.Statut = StatutContrat.Termine;

            if (caution.Contrat?.Reservation != null)
                caution.Contrat.Reservation.Statut = StatutReservation.Terminee;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var caution = await _context.Cautions
                .Include(c => c.Contrat)
                    .ThenInclude(c => c.Reservation)
                        .ThenInclude(r => r.Client)
                .Include(c => c.Contrat)
                    .ThenInclude(c => c.Reservation)
                        .ThenInclude(r => r.Machine)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (caution == null) return NotFound();
            return View(caution);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var caution = await _context.Cautions
                .Include(c => c.Contrat)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (caution == null) return NotFound();
            return View(caution);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var caution = await _context.Cautions.FindAsync(id);
            if (caution != null) _context.Cautions.Remove(caution);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CautionExists(int id)
        {
            return _context.Cautions.Any(e => e.Id == id);
        }
    }
}