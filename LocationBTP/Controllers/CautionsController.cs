using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LocationBTP.Data;
using LocationBTP.Models.Entities;
using LocationBTP.Models.Enums;
using LocationBTP.Services;

namespace LocationBTP.Controllers
{
    public class CautionsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly EmailService _emailService;

        public CautionsController(AppDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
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
                .Include(c => c.Contrat)
                    .ThenInclude(c => c.Reservation)
                        .ThenInclude(r => r.Client)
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

            // Email remboursement au client
            var client = caution.Contrat?.Reservation?.Client;
            var machine = caution.Contrat?.Reservation?.Machine;

            if (client != null)
            {
                var corpsEmail = $@"
                <div style='font-family:Arial;max-width:600px;margin:auto;border:1px solid #eee;border-radius:8px;overflow:hidden;'>
                    <div style='background:#000;color:#fff;padding:24px;text-align:center;'>
                        <h1 style='margin:0;font-size:24px;'> LocationBTP</h1>
                        <p style='margin:4px 0 0;color:#aaa;font-size:13px;'>www.locationbtp.ma</p>
                    </div>
                    <div style='padding:30px;'>
                        <h2 style='color:#2fb344;'>&#9989; Votre caution a été remboursée !</h2>
                        <p>Bonjour <strong>{client.Prenom} {client.Nom}</strong>,</p>
                        <p>Nous avons le plaisir de vous informer que votre caution a été remboursée suite à la restitution de la machine dans un état conforme.</p>
                        <div style='background:#f8f9fa;border-radius:8px;padding:20px;margin:20px 0;'>
                            <h4 style='margin-top:0;color:#333;'>Détails du remboursement</h4>
                            <table style='width:100%;border-collapse:collapse;'>
                                <tr>
                                    <td style='padding:8px;border-bottom:1px solid #eee;color:#666;'>Machine</td>
                                    <td style='padding:8px;border-bottom:1px solid #eee;font-weight:bold;'>{machine?.Nom}</td>
                                </tr>
                                <tr>
                                    <td style='padding:8px;border-bottom:1px solid #eee;color:#666;'>Contrat</td>
                                    <td style='padding:8px;border-bottom:1px solid #eee;font-weight:bold;'>{caution.Contrat?.Numero}</td>
                                </tr>
                                <tr>
                                    <td style='padding:8px;border-bottom:1px solid #eee;color:#666;'>Montant remboursé</td>
                                    <td style='padding:8px;border-bottom:1px solid #eee;font-weight:bold;color:#2fb344;font-size:18px;'>{caution.Montant.ToString("N2")} DH</td>
                                </tr>
                                <tr>
                                    <td style='padding:8px;color:#666;'>Date</td>
                                    <td style='padding:8px;font-weight:bold;'>{DateTime.Now:dd/MM/yyyy}</td>
                                </tr>
                            </table>
                        </div>
                        <p>Merci de nous avoir fait confiance. Nous espérons vous revoir bientôt sur <strong>LocationBTP</strong> pour vos prochains projets.</p>
                        <div style='text-align:center;margin:24px 0;'>
                            <a href='https://www.locationbtp.ma'
                               style='background:#000;color:#fff;padding:12px 24px;
                                      text-decoration:none;border-radius:6px;font-weight:bold;'>
                                Voir notre catalogue
                            </a>
                        </div>
                        <p style='color:#666;font-size:13px;'>
                            Contact : <a href='mailto:contact@locationbtp.ma'>contact@locationbtp.ma</a>
                        </p>
                    </div>
                    <div style='background:#f8f9fa;padding:16px;text-align:center;border-top:1px solid #eee;'>
                        <p style='margin:0;color:#aaa;font-size:12px;'>
                            &copy; 2026 LocationBTP — www.locationbtp.ma<br/>
                            Location de machines de chantier professionnelles au Maroc
                        </p>
                    </div>
                </div>";

                await _emailService.EnvoyerAsync(
                    client.Email,
                    $"Remboursement de votre caution — {caution.Montant:N2} DH — LocationBTP",
                    corpsEmail
                );
            }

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