using System.ComponentModel.DataAnnotations;

namespace pc2_vargasmedinaRenatoSebastian.Models
{
    public class AgendarVisitaViewModel
    {
        public int InmuebleId { get; set; }
        
        [Required(ErrorMessage = "La fecha de inicio es requerida")]
        [Display(Name = "Fecha y hora de inicio")]
        public DateTime FechaInicio { get; set; } = DateTime.Now.AddDays(1).Date.AddHours(9); // Mañana a las 9 AM por defecto
        
        [Required(ErrorMessage = "La fecha de fin es requerida")]
        [Display(Name = "Fecha y hora de fin")]
        public DateTime FechaFin { get; set; } = DateTime.Now.AddDays(1).Date.AddHours(10); // Mañana a las 10 AM por defecto
        
        [StringLength(500, ErrorMessage = "Las notas no pueden exceder 500 caracteres")]
        [Display(Name = "Notas adicionales")]
        public string? Notas { get; set; }
        
        // Para mostrar información del inmueble
        public string InmuebleTitulo { get; set; } = string.Empty;
        public string InmuebleDireccion { get; set; } = string.Empty;

        // Validaciones personalizadas
        public bool EsFechaValida()
        {
            return FechaInicio < FechaFin && FechaInicio > DateTime.Now;
        }

        public bool EsHorarioLaboral()
        {
            var horaInicio = FechaInicio.TimeOfDay;
            var horaFin = FechaFin.TimeOfDay;
            var inicioLaboral = new TimeSpan(8, 0, 0); // 08:00
            var finLaboral = new TimeSpan(19, 0, 0);   // 19:00

            return horaInicio >= inicioLaboral && horaFin <= finLaboral;
        }
    }

    public class ReservarInmuebleViewModel
    {
        public int InmuebleId { get; set; }
        public string InmuebleTitulo { get; set; } = string.Empty;
        public string InmuebleDireccion { get; set; } = string.Empty;
        public decimal InmueblePrecio { get; set; }
        public bool TieneReservaActiva { get; set; }
        public DateTime? FechaExpiracionReserva { get; set; }
    }

    public class ResultadoOperacionViewModel
    {
        public bool Exitoso { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public string TipoOperacion { get; set; } = string.Empty; // "Visita" o "Reserva"
        public int? VisitaId { get; set; }
        public int? ReservaId { get; set; }
        public int InmuebleId { get; set; }
        public string InmuebleTitulo { get; set; } = string.Empty;
    }
}