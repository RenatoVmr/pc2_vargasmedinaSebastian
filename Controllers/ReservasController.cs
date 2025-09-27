using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pc2_vargasmedinaRenatoSebastian.Data;
using pc2_vargasmedinaRenatoSebastian.Models;

namespace pc2_vargasmedinaRenatoSebastian.Controllers
{
    [Authorize]
    public class ReservasController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ReservasController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reservar(int inmuebleId)
        {
            // Verificar que el inmueble existe y está activo
            var inmueble = await _context.Inmuebles
                .FirstOrDefaultAsync(i => i.Id == inmuebleId && i.Activo);

            if (inmueble == null)
            {
                TempData["Error"] = "El inmueble no existe o no está disponible";
                return RedirectToAction("Detalle", "Catalogo", new { id = inmuebleId });
            }

            // Obtener usuario actual
            var userId = _userManager.GetUserId(User);

            // Verificar que no existe una reserva activa para este inmueble
            var reservaActiva = await _context.Reservas
                .Where(r => r.InmuebleId == inmuebleId && r.FechaExpiracion > DateTime.Now)
                .FirstOrDefaultAsync();

            if (reservaActiva != null)
            {
                TempData["Error"] = "Este inmueble ya tiene una reserva activa";
                return RedirectToAction("Detalle", "Catalogo", new { id = inmuebleId });
            }

            // Crear nueva reserva (48 horas de duración)
            var nuevaReserva = new Reserva
            {
                InmuebleId = inmuebleId,
                UsuarioId = userId!,
                FechaCreacion = DateTime.Now,
                FechaExpiracion = DateTime.Now.AddHours(48)
            };

            _context.Reservas.Add(nuevaReserva);
            await _context.SaveChangesAsync();

            // Redirigir a confirmación
            return RedirectToAction("Confirmacion", "Visitas", new { 
                reservaId = nuevaReserva.Id, 
                tipo = "reserva" 
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(int reservaId)
        {
            var userId = _userManager.GetUserId(User);
            
            var reserva = await _context.Reservas
                .Include(r => r.Inmueble)
                .FirstOrDefaultAsync(r => r.Id == reservaId 
                                         && r.UsuarioId == userId 
                                         && r.FechaExpiracion > DateTime.Now);

            if (reserva == null)
            {
                TempData["Error"] = "Reserva no encontrada o ya expirada";
                return RedirectToAction("Index", "Catalogo");
            }

            // Cancelar la reserva (establecer fecha de expiración a ahora)
            reserva.FechaExpiracion = DateTime.Now;
            
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Reserva para {reserva.Inmueble.Titulo} cancelada exitosamente";
            return RedirectToAction("Detalle", "Catalogo", new { id = reserva.InmuebleId });
        }

        [HttpGet]
        public async Task<IActionResult> MisReservas()
        {
            var userId = _userManager.GetUserId(User);

            var reservas = await _context.Reservas
                .Include(r => r.Inmueble)
                .Where(r => r.UsuarioId == userId && r.FechaExpiracion > DateTime.Now)
                .OrderByDescending(r => r.FechaCreacion)
                .ToListAsync();

            return View(reservas);
        }
    }
}