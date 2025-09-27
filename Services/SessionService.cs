using Microsoft.AspNetCore.Http;
using System.Text.Json;
using pc2_vargasmedinaRenatoSebastian.Models;

namespace pc2_vargasmedinaRenatoSebastian.Services
{
    public interface ISessionService
    {
        void GuardarFiltrosCatalogo(FiltrosCatalogo filtros);
        FiltrosCatalogo? ObtenerFiltrosCatalogo();
        void GuardarUltimoInmueble(int inmuebleId, string titulo);
        (int Id, string Titulo)? ObtenerUltimoInmueble();
        void LimpiarSesion();
    }

    public class SessionService : ISessionService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<SessionService> _logger;

        private const string FILTROS_KEY = "FiltrosCatalogo";
        private const string ULTIMO_INMUEBLE_KEY = "UltimoInmueble";

        public SessionService(IHttpContextAccessor httpContextAccessor, ILogger<SessionService> logger)
        {
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        private ISession? Session => _httpContextAccessor.HttpContext?.Session;

        public void GuardarFiltrosCatalogo(FiltrosCatalogo filtros)
        {
            try
            {
                if (Session == null) return;

                var filtrosJson = JsonSerializer.Serialize(filtros);
                Session.SetString(FILTROS_KEY, filtrosJson);
                _logger.LogInformation("Filtros guardados en sesión");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error guardando filtros en sesión");
            }
        }

        public FiltrosCatalogo? ObtenerFiltrosCatalogo()
        {
            try
            {
                if (Session == null) return null;

                var filtrosJson = Session.GetString(FILTROS_KEY);
                if (string.IsNullOrEmpty(filtrosJson)) return null;

                return JsonSerializer.Deserialize<FiltrosCatalogo>(filtrosJson);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo filtros de sesión");
                return null;
            }
        }

        public void GuardarUltimoInmueble(int inmuebleId, string titulo)
        {
            try
            {
                if (Session == null) return;

                var inmuebleData = new { Id = inmuebleId, Titulo = titulo };
                var inmuebleJson = JsonSerializer.Serialize(inmuebleData);
                Session.SetString(ULTIMO_INMUEBLE_KEY, inmuebleJson);
                _logger.LogInformation("Último inmueble guardado: {InmuebleId} - {Titulo}", inmuebleId, titulo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error guardando último inmueble en sesión");
            }
        }

        public (int Id, string Titulo)? ObtenerUltimoInmueble()
        {
            try
            {
                if (Session == null) return null;

                var inmuebleJson = Session.GetString(ULTIMO_INMUEBLE_KEY);
                if (string.IsNullOrEmpty(inmuebleJson)) return null;

                var inmuebleData = JsonSerializer.Deserialize<dynamic>(inmuebleJson);
                if (inmuebleData == null) return null;

                var jsonElement = (JsonElement)inmuebleData;
                var id = jsonElement.GetProperty("Id").GetInt32();
                var titulo = jsonElement.GetProperty("Titulo").GetString() ?? "";

                return (id, titulo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error obteniendo último inmueble de sesión");
                return null;
            }
        }

        public void LimpiarSesion()
        {
            try
            {
                if (Session == null) return;

                Session.Remove(FILTROS_KEY);
                Session.Remove(ULTIMO_INMUEBLE_KEY);
                _logger.LogInformation("Sesión limpiada");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error limpiando sesión");
            }
        }
    }
}