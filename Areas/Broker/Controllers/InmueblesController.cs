using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pc2_vargasmedinaRenatoSebastian.Data;
using pc2_vargasmedinaRenatoSebastian.Models;
using pc2_vargasmedinaRenatoSebastian.Services;

namespace pc2_vargasmedinaRenatoSebastian.Areas.Broker.Controllers
{
    [Area("Broker")]
    [Authorize(Roles = "Broker")]
    public class InmueblesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ICacheService _cacheService;

        public InmueblesController(ApplicationDbContext context, ICacheService cacheService)
        {
            _context = context;
            _cacheService = cacheService;
        }

        public async Task<IActionResult> Index()
        {
            var inmuebles = await _context.Inmuebles
                .OrderByDescending(i => i.Id)
                .ToListAsync();

            return View(inmuebles);
        }

        public IActionResult Crear()
        {
            return View(new Inmueble());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Inmueble inmueble)
        {
            if (ModelState.IsValid)
            {
                // Verificar código único
                var codigoExiste = await _context.Inmuebles
                    .AnyAsync(i => i.Codigo == inmueble.Codigo);

                if (codigoExiste)
                {
                    ModelState.AddModelError("Codigo", "Ya existe un inmueble con este código");
                    return View(inmueble);
                }

                _context.Inmuebles.Add(inmueble);
                await _context.SaveChangesAsync();

                // Invalidar caché
                await InvalidarCacheInmuebles();

                TempData["Success"] = $"Inmueble {inmueble.Titulo} creado exitosamente";
                return RedirectToAction(nameof(Index));
            }

            return View(inmueble);
        }

        public async Task<IActionResult> Editar(int id)
        {
            var inmueble = await _context.Inmuebles.FindAsync(id);
            if (inmueble == null)
            {
                return NotFound();
            }

            return View(inmueble);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Inmueble inmueble)
        {
            if (id != inmueble.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Verificar código único (excluyendo el actual)
                    var codigoExiste = await _context.Inmuebles
                        .AnyAsync(i => i.Codigo == inmueble.Codigo && i.Id != id);

                    if (codigoExiste)
                    {
                        ModelState.AddModelError("Codigo", "Ya existe un inmueble con este código");
                        return View(inmueble);
                    }

                    _context.Update(inmueble);
                    await _context.SaveChangesAsync();

                    // Invalidar caché
                    await InvalidarCacheInmuebles();

                    TempData["Success"] = $"Inmueble {inmueble.Titulo} actualizado exitosamente";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InmuebleExists(inmueble.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(inmueble);
        }

        [HttpPost]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            var inmueble = await _context.Inmuebles.FindAsync(id);
            if (inmueble == null)
            {
                return NotFound();
            }

            inmueble.Activo = !inmueble.Activo;
            await _context.SaveChangesAsync();

            // Invalidar caché
            await InvalidarCacheInmuebles();

            TempData["Success"] = $"Inmueble {inmueble.Titulo} {(inmueble.Activo ? "activado" : "desactivado")} exitosamente";
            return RedirectToAction(nameof(Index));
        }

        private bool InmuebleExists(int id)
        {
            return _context.Inmuebles.Any(e => e.Id == id);
        }

        private async Task InvalidarCacheInmuebles()
        {
            try
            {
                await _cacheService.RemoveByPatternAsync("inmuebles");
            }
            catch (Exception)
            {
                // Log error silently
            }
        }
    }
}