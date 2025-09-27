using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pc2_vargasmedinaRenatoSebastian.Data;
using pc2_vargasmedinaRenatoSebastian.Models;
using pc2_vargasmedinaRenatoSebastian.Services;

namespace pc2_vargasmedinaRenatoSebastian.Controllers
{
    public class CatalogoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ICacheService _cacheService;
        private readonly ISessionService _sessionService;

        public CatalogoController(ApplicationDbContext context, ICacheService cacheService, ISessionService sessionService)
        {
            _context = context;
            _cacheService = cacheService;
            _sessionService = sessionService;
        }

        public async Task<IActionResult> Index(FiltrosCatalogo? filtros)
        {
            // Si no se enviaron filtros, intentar restaurar de la sesión
            if (filtros == null || EsFiltroVacio(filtros))
            {
                var filtrosSesion = _sessionService.ObtenerFiltrosCatalogo();
                if (filtrosSesion != null)
                {
                    filtros = filtrosSesion;
                }
                else
                {
                    filtros = new FiltrosCatalogo();
                }
            }

            // Guardar filtros en sesión si son válidos
            if (filtros != null && !EsFiltroVacio(filtros))
            {
                _sessionService.GuardarFiltrosCatalogo(filtros);
            }

            // Validaciones server-side
            if (filtros.PrecioMin.HasValue && filtros.PrecioMin < 0)
            {
                ModelState.AddModelError("PrecioMin", "El precio mínimo debe ser mayor o igual a 0");
            }

            if (filtros.PrecioMax.HasValue && filtros.PrecioMax < 0)
            {
                ModelState.AddModelError("PrecioMax", "El precio máximo debe ser mayor o igual a 0");
            }

            if (filtros.DormitoriosMin.HasValue && filtros.DormitoriosMin < 0)
            {
                ModelState.AddModelError("DormitoriosMin", "El número de dormitorios debe ser mayor o igual a 0");
            }

            if (filtros.PrecioMin.HasValue && filtros.PrecioMax.HasValue && filtros.PrecioMin > filtros.PrecioMax)
            {
                ModelState.AddModelError("", "El precio mínimo no puede ser mayor al precio máximo");
            }

            // Generar clave de caché basada en filtros
            var cacheKey = GenerarClaveCacheInmuebles(filtros);
            
            // Intentar obtener de caché primero
            var viewModelCache = await _cacheService.GetAsync<CatalogoViewModel>(cacheKey);
            if (viewModelCache != null)
            {
                return View(viewModelCache);
            }

            // Si no está en caché, ejecutar consulta
            var query = _context.Inmuebles.Where(i => i.Activo);

            // Aplicar filtros
            if (!string.IsNullOrEmpty(filtros.Ciudad))
            {
                query = query.Where(i => i.Ciudad.Contains(filtros.Ciudad));
            }

            if (filtros.Tipo.HasValue)
            {
                query = query.Where(i => i.Tipo == filtros.Tipo.Value);
            }

            if (filtros.PrecioMin.HasValue)
            {
                query = query.Where(i => i.Precio >= filtros.PrecioMin.Value);
            }

            if (filtros.PrecioMax.HasValue)
            {
                query = query.Where(i => i.Precio <= filtros.PrecioMax.Value);
            }

            if (filtros.DormitoriosMin.HasValue)
            {
                query = query.Where(i => i.Dormitorios >= filtros.DormitoriosMin.Value);
            }

            // Paginación
            var totalElementos = await query.CountAsync();
            var totalPaginas = (int)Math.Ceiling((double)totalElementos / filtros.ElementosPorPagina);
            
            if (filtros.Pagina < 1) filtros.Pagina = 1;
            if (filtros.Pagina > totalPaginas && totalPaginas > 0) filtros.Pagina = totalPaginas;

            var inmuebles = await query
                .Skip((filtros.Pagina - 1) * filtros.ElementosPorPagina)
                .Take(filtros.ElementosPorPagina)
                .ToListAsync();

            // Obtener ciudades disponibles para el filtro
            var ciudadesDisponibles = await _context.Inmuebles
                .Where(i => i.Activo)
                .Select(i => i.Ciudad)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            var viewModel = new CatalogoViewModel
            {
                Inmuebles = inmuebles,
                Filtros = filtros,
                TotalItems = totalElementos,
                CiudadesDisponibles = ciudadesDisponibles
            };

            // Guardar en caché por 60 segundos
            await _cacheService.SetAsync(cacheKey, viewModel, TimeSpan.FromSeconds(60));

            return View(viewModel);
        }

        public async Task<IActionResult> Detalle(int id)
        {
            var inmueble = await _context.Inmuebles
                .FirstOrDefaultAsync(i => i.Id == id && i.Activo);

            if (inmueble == null)
            {
                return NotFound();
            }

            // Guardar como último inmueble visitado en sesión
            _sessionService.GuardarUltimoInmueble(inmueble.Id, inmueble.Titulo);

            // Verificar si tiene reserva activa
            var tieneReservaActiva = await _context.Reservas
                .AnyAsync(r => r.InmuebleId == id && r.FechaExpiracion > DateTime.Now);

            ViewBag.TieneReservaActiva = tieneReservaActiva;

            return View(inmueble);
        }

        private string GenerarClaveCacheInmuebles(FiltrosCatalogo filtros)
        {
            var partes = new[]
            {
                "inmuebles_catalogo",
                filtros.Ciudad ?? "all",
                filtros.Tipo?.ToString() ?? "all",
                filtros.PrecioMin?.ToString() ?? "0",
                filtros.PrecioMax?.ToString() ?? "max",
                filtros.DormitoriosMin?.ToString() ?? "0",
                filtros.Pagina.ToString(),
                filtros.ElementosPorPagina.ToString()
            };
            
            return string.Join("_", partes);
        }

        private bool EsFiltroVacio(FiltrosCatalogo filtros)
        {
            return string.IsNullOrEmpty(filtros.Ciudad) &&
                   !filtros.Tipo.HasValue &&
                   !filtros.PrecioMin.HasValue &&
                   !filtros.PrecioMax.HasValue &&
                   !filtros.DormitoriosMin.HasValue &&
                   filtros.Pagina <= 1;
        }
    }
}