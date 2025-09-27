using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pc2_vargasmedinaRenatoSebastian.Data;
using pc2_vargasmedinaRenatoSebastian.Models;
using pc2_vargasmedinaRenatoSebastian.Services;

namespace pc2_vargasmedinaRenatoSebastian.Controllers
{
    [Authorize]
    public class InmuebleAdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ICacheService _cacheService;

        public InmuebleAdminController(ApplicationDbContext context, ICacheService cacheService)
        {
            _context = context;
            _cacheService = cacheService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var inmuebles = await _context.Inmuebles
                .OrderByDescending(i => i.Id)
                .ToListAsync();
            
            return View(inmuebles);
        }

        [HttpPost]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            var inmueble = await _context.Inmuebles.FindAsync(id);
            if (inmueble == null)
            {
                return NotFound();
            }

            // Cambiar estado
            inmueble.Activo = !inmueble.Activo;
            await _context.SaveChangesAsync();

            // Invalidar caché
            await InvalidarCacheInmuebles();

            TempData["Success"] = $"Estado del inmueble {inmueble.Titulo} cambiado a {(inmueble.Activo ? "Activo" : "Inactivo")}";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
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

        private async Task InvalidarCacheInmuebles()
        {
            try
            {
                // Invalidar todas las claves de caché relacionadas con inmuebles
                await _cacheService.RemoveByPatternAsync("*");
                
                // También se podría invalidar específicamente las claves conocidas
                var clavesComunes = new[]
                {
                    "inmuebles_catalogo_all_all_0_max_0_1_6",
                    "inmuebles_activos",
                    "ciudades_disponibles"
                };

                foreach (var clave in clavesComunes)
                {
                    await _cacheService.RemoveAsync(clave);
                }
            }
            catch (Exception ex)
            {
                // Log error but don't fail the operation
                // En producción se registraría el error apropiadamente
            }
        }
    }
}