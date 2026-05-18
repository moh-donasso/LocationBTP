using LocationBTP.Data;
using LocationBTP.Models.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LocationBTP.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Visiteur non connecté → catalogue public
            if (!User.Identity.IsAuthenticated)
            {
                ViewBag.MachinesDisponibles = await _context.Machines
                    .Include(m => m.Categorie)
                    .Where(m => m.Statut == StatutMachine.Disponible)
                    .ToListAsync();
                return View("IndexClient");
            }

            // Page Admin
            if (User.IsInRole("Admin"))
            {
                ViewBag.NbMachines = await _context.Machines.CountAsync();
                ViewBag.NbClients = await _context.Clients.CountAsync();
                ViewBag.NbReservations = await _context.Reservations.CountAsync();
                ViewBag.NbContrats = await _context.Contrats.CountAsync();

                ViewBag.NbMachinesDisponibles = await _context.Machines
                    .CountAsync(m => m.Statut == StatutMachine.Disponible);
                ViewBag.NbMachinesReservees = await _context.Machines
                    .CountAsync(m => m.Statut == StatutMachine.Reservee);
                ViewBag.NbMachinesMaintenance = await _context.Machines
                    .CountAsync(m => m.Statut == StatutMachine.EnMaintenance);

                ViewBag.NbReservationsEnAttente = await _context.Reservations
                    .CountAsync(r => r.Statut == StatutReservation.EnAttente);
                ViewBag.NbReservationsConfirmees = await _context.Reservations
                    .CountAsync(r => r.Statut == StatutReservation.Confirmee);

                ViewBag.NbCautionsARemborser = await _context.Cautions
                    .CountAsync(c => c.Statut == StatutCaution.ARemborser);

                ViewBag.ChiffreAffaires = await _context.Contrats
                    .Where(c => c.Statut == StatutContrat.Termine)
                    .SumAsync(c => c.MontantTotal);

                ViewBag.DernieresReservations = await _context.Reservations
                    .Include(r => r.Client)
                    .Include(r => r.Machine)
                    .OrderByDescending(r => r.DateCreation)
                    .Take(5)
                    .ToListAsync();

                ViewBag.MachinesDisponibles = await _context.Machines
                    .Include(m => m.Categorie)
                    .Where(m => m.Statut == StatutMachine.Disponible)
                    .Take(6)
                    .ToListAsync();

                ViewBag.CautionsARemborser = await _context.Cautions
                    .Include(c => c.Contrat)
                        .ThenInclude(c => c.Reservation)
                            .ThenInclude(r => r.Client)
                    .Include(c => c.Contrat)
                        .ThenInclude(c => c.Reservation)
                            .ThenInclude(r => r.Machine)
                    .Where(c => c.Statut == StatutCaution.ARemborser)
                    .ToListAsync();

                ViewBag.NbNotifications = await _context.Notifications
                    .CountAsync(n => !n.EstLue);

                return View("IndexAdmin");
            }

            // Page Technicien
            if (User.IsInRole("Technicien"))
            {
                ViewBag.MachinesEnMaintenance = await _context.Machines
                    .Include(m => m.Categorie)
                    .Where(m => m.Statut == StatutMachine.EnMaintenance)
                    .ToListAsync();

                ViewBag.MaintenancesEnCours = await _context.Maintenances
                    .Include(m => m.Machine)
                    .Where(m => m.Statut == "EnCours")
                    .ToListAsync();

                ViewBag.EtatsDesLieux = await _context.EtatsDesLieux
                    .Include(e => e.Contrat)
                        .ThenInclude(c => c.Reservation)
                            .ThenInclude(r => r.Machine)
                    .Include(e => e.Technicien)
                    .OrderByDescending(e => e.Date)
                    .Take(5)
                    .ToListAsync();

                ViewBag.ContratsATraiter = await _context.Contrats
                    .Include(c => c.Reservation)
                        .ThenInclude(r => r.Machine)
                    .Include(c => c.Reservation)
                        .ThenInclude(r => r.Client)
                    .Include(c => c.Caution)
                    .Include(c => c.EtatsDesLieux)
                    .Where(c => c.Caution != null
                        && c.Caution.Statut == StatutCaution.Versee
                        && !c.EtatsDesLieux.Any(e => e.Type == TypeEtatDesLieux.Depart))
                    .ToListAsync();

                ViewBag.ContratsEnCours = await _context.Contrats
                    .Include(c => c.Reservation)
                        .ThenInclude(r => r.Machine)
                    .Include(c => c.Reservation)
                        .ThenInclude(r => r.Client)
                    .Include(c => c.Caution)
                    .Include(c => c.EtatsDesLieux)
                    .Where(c => c.Caution != null
                        && c.Caution.Statut == StatutCaution.Versee
                        && c.EtatsDesLieux.Any(e => e.Type == TypeEtatDesLieux.Depart)
                        && !c.EtatsDesLieux.Any(e => e.Type == TypeEtatDesLieux.Retour))
                    .ToListAsync();

                return View("IndexTechnicien");
            }

            // Fallback → catalogue
            ViewBag.MachinesDisponibles = await _context.Machines
                .Include(m => m.Categorie)
                .Where(m => m.Statut == StatutMachine.Disponible)
                .ToListAsync();

            return View("IndexClient");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}