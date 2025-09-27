using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pc2_vargasmedinaRenatoSebastian.Data;
using pc2_vargasmedinaRenatoSebastian.Models;

namespace pc2_vargasmedinaRenatoSebastian.Controllers
{
    [Authorize]
    public class VisitasController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public VisitasController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Agendar(int inmuebleId)
        {
            var inmueble = await _context.Inmuebles
                .FirstOrDefaultAsync(i => i.Id == inmuebleId && i.Activo);

            if (inmueble == null)
            {
                return NotFound("Inmueble no encontrado");
            }

            var viewModel = new AgendarVisitaViewModel
            {
                InmuebleId = inmuebleId,
                InmuebleTitulo = inmueble.Titulo,
                InmuebleDireccion = inmueble.Direccion
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Agendar(AgendarVisitaViewModel model)
        {
            // Validaciones básicas del modelo
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Validación de fechas
            if (!model.EsFechaValida())
            {
                ModelState.AddModelError("", "La fecha de inicio debe ser posterior a ahora y anterior a la fecha de fin");
                return View(model);
            }

            // Validación de horario laboral
            if (!model.EsHorarioLaboral())
            {
                ModelState.AddModelError("", "Las visitas solo se pueden agendar en horario laboral (08:00 - 19:00)");
                return View(model);
            }

            // Verificar que el inmueble existe y está activo
            var inmueble = await _context.Inmuebles
                .FirstOrDefaultAsync(i => i.Id == model.InmuebleId && i.Activo);

            if (inmueble == null)
            {
                ModelState.AddModelError("", "El inmueble no existe o no está disponible");
                return View(model);
            }

            // Obtener usuario actual
            var userId = _userManager.GetUserId(User);

            // Verificar que no hay visitas solapadas para el mismo inmueble
            var visitasSolapadas = await _context.Visitas
                .Where(v => v.InmuebleId == model.InmuebleId 
                           && v.Estado != EstadoVisita.Cancelada
                           && ((v.FechaInicio <= model.FechaInicio && v.FechaFin > model.FechaInicio)
                              || (v.FechaInicio < model.FechaFin && v.FechaFin >= model.FechaFin)
                              || (v.FechaInicio >= model.FechaInicio && v.FechaFin <= model.FechaFin)))
                .AnyAsync();

            if (visitasSolapadas)
            {
                ModelState.AddModelError("", "Ya existe una visita agendada en ese horario para este inmueble");
                return View(model);
            }

            // Crear la nueva visita
            var nuevaVisita = new Visita
            {
                InmuebleId = model.InmuebleId,
                UsuarioId = userId!,
                FechaInicio = model.FechaInicio,
                FechaFin = model.FechaFin,
                Estado = EstadoVisita.Solicitada,
                Notas = model.Notas
            };

            _context.Visitas.Add(nuevaVisita);
            await _context.SaveChangesAsync();

            // Redirigir a confirmación
            return RedirectToAction("Confirmacion", new { 
                visitaId = nuevaVisita.Id, 
                tipo = "visita" 
            });
        }

        [HttpGet]
        public async Task<IActionResult> Confirmacion(int? visitaId, int? reservaId, string tipo = "visita")
        {
            var resultado = new ResultadoOperacionViewModel
            {
                Exitoso = true,
                TipoOperacion = tipo
            };

            if (visitaId.HasValue)
            {
                var visita = await _context.Visitas
                    .Include(v => v.Inmueble)
                    .FirstOrDefaultAsync(v => v.Id == visitaId.Value);

                if (visita != null)
                {
                    resultado.VisitaId = visita.Id;
                    resultado.InmuebleId = visita.InmuebleId;
                    resultado.InmuebleTitulo = visita.Inmueble.Titulo;
                    resultado.Mensaje = $"Tu visita ha sido agendada exitosamente para el {visita.FechaInicio:dd/MM/yyyy 'a las' HH:mm}";
                }
            }
            else if (reservaId.HasValue)
            {
                var reserva = await _context.Reservas
                    .Include(r => r.Inmueble)
                    .FirstOrDefaultAsync(r => r.Id == reservaId.Value);

                if (reserva != null)
                {
                    resultado.ReservaId = reserva.Id;
                    resultado.InmuebleId = reserva.InmuebleId;
                    resultado.InmuebleTitulo = reserva.Inmueble.Titulo;
                    resultado.Mensaje = $"Tu reserva ha sido creada exitosamente. Expira el {reserva.FechaExpiracion:dd/MM/yyyy 'a las' HH:mm}";
                }
            }

            return View(resultado);
        }
    }
}