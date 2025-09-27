using Microsoft.AspNetCore.Mvc;
using pc2_vargasmedinaRenatoSebastian.Services;

namespace pc2_vargasmedinaRenatoSebastian.ViewComponents
{
    public class UltimoInmuebleViewComponent : ViewComponent
    {
        private readonly ISessionService _sessionService;

        public UltimoInmuebleViewComponent(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public IViewComponentResult Invoke()
        {
            var ultimoInmueble = _sessionService.ObtenerUltimoInmueble();
            return View(ultimoInmueble);
        }
    }
}