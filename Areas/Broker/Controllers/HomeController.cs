using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pc2_vargasmedinaRenatoSebastian.Data;
using pc2_vargasmedinaRenatoSebastian.Models;
using pc2_vargasmedinaRenatoSebastian.Services;

namespace pc2_vargasmedinaRenatoSebastian.Areas.Broker.Controllers
{
    [Area("Broker")]
    [Authorize(Roles = "Broker")]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ICacheService _cacheService;

        public HomeController(ApplicationDbContext context, UserManager<IdentityUser> userManager, ICacheService cacheService)
        {
            _context = context;
            _userManager = userManager;
            _cacheService = cacheService;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            
            var dashboardData = new BrokerDashboardViewModel
            {
                // Estadísticas del día
                VisitasHoy = await _context.Visitas
                    .Where(v => v.FechaInicio.Date == today)
                    .CountAsync(),
                
                ReservasActivas = await _context.Reservas
                    .Where(r => r.FechaExpiracion > DateTime.Now)
                    .CountAsync(),
                
                InmueblesActivos = await _context.Inmuebles
                    .Where(i => i.Activo)
                    .CountAsync(),
                
                // Próximas visitas del día
                VisitasDelDia = await _context.Visitas
                    .Include(v => v.Inmueble)
                    .Include(v => v.Usuario)
                    .Where(v => v.FechaInicio.Date == today && v.Estado != EstadoVisita.Cancelada)
                    .OrderBy(v => v.FechaInicio)
                    .Take(10)
                    .ToListAsync(),
                
                // Reservas que expiran pronto (próximas 6 horas)
                ReservasPorExpirar = await _context.Reservas
                    .Include(r => r.Inmueble)
                    .Include(r => r.Usuario)
                    .Where(r => r.FechaExpiracion > DateTime.Now && r.FechaExpiracion < DateTime.Now.AddHours(6))
                    .OrderBy(r => r.FechaExpiracion)
                    .ToListAsync()
            };

            return View(dashboardData);
        }
    }

    public class BrokerDashboardViewModel
    {
        public int VisitasHoy { get; set; }
        public int ReservasActivas { get; set; }
        public int InmueblesActivos { get; set; }
        public List<Visita> VisitasDelDia { get; set; } = new List<Visita>();
        public List<Reserva> ReservasPorExpirar { get; set; } = new List<Reserva>();
    }
}