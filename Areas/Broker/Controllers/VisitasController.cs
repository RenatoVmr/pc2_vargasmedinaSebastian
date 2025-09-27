using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pc2_vargasmedinaRenatoSebastian.Data;
using pc2_vargasmedinaRenatoSebastian.Models;

namespace pc2_vargasmedinaRenatoSebastian.Areas.Broker.Controllers
{
    [Area("Broker")]
    [Authorize(Roles = "Broker")]
    public class VisitasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VisitasController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Agenda(DateTime? fecha)
        {
            var fechaSeleccionada = fecha ?? DateTime.Today;

            var visitas = await _context.Visitas
                .Include(v => v.Inmueble)
                .Include(v => v.Usuario)
                .Where(v => v.FechaInicio.Date == fechaSeleccionada.Date)
                .OrderBy(v => v.FechaInicio)
                .ToListAsync();

            ViewBag.FechaSeleccionada = fechaSeleccionada;
            return View(visitas);
        }

        [HttpPost]
        public async Task<IActionResult> Confirmar(int id)
        {
            var visita = await _context.Visitas
                .Include(v => v.Inmueble)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (visita == null)
            {
                return NotFound();
            }

            if (visita.Estado == EstadoVisita.Solicitada)
            {
                visita.Estado = EstadoVisita.Confirmada;
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Visita para {visita.Inmueble.Titulo} confirmada exitosamente";
            }
            else
            {
                TempData["Warning"] = "La visita ya fue procesada anteriormente";
            }

            return RedirectToAction(nameof(Agenda), new { fecha = visita.FechaInicio.Date });
        }

        [HttpPost]
        public async Task<IActionResult> Cancelar(int id)
        {
            var visita = await _context.Visitas
                .Include(v => v.Inmueble)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (visita == null)
            {
                return NotFound();
            }

            if (visita.Estado != EstadoVisita.Cancelada)
            {
                visita.Estado = EstadoVisita.Cancelada;
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Visita para {visita.Inmueble.Titulo} cancelada exitosamente";
            }
            else
            {
                TempData["Warning"] = "La visita ya estaba cancelada";
            }

            return RedirectToAction(nameof(Agenda), new { fecha = visita.FechaInicio.Date });
        }

        public async Task<IActionResult> Todas(int pagina = 1)
        {
            const int itemsPorPagina = 20;
            
            var query = _context.Visitas
                .Include(v => v.Inmueble)
                .Include(v => v.Usuario)
                .OrderByDescending(v => v.FechaInicio);

            var totalItems = await query.CountAsync();
            var totalPaginas = (int)Math.Ceiling((double)totalItems / itemsPorPagina);

            var visitas = await query
                .Skip((pagina - 1) * itemsPorPagina)
                .Take(itemsPorPagina)
                .ToListAsync();

            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalItems = totalItems;

            return View(visitas);
        }
    }
}