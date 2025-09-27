using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace pc2_vargasmedinaRenatoSebastian.Models
{
    public enum EstadoVisita
    {
        Solicitada,
        Confirmada,
        Cancelada
    }

    public class Visita
    {
        public int Id { get; set; }
        
        [Required]
        public int InmuebleId { get; set; }
        
        [Required]
        public string UsuarioId { get; set; } = string.Empty;
        
        [Required]
        public DateTime FechaInicio { get; set; }
        
        [Required]
        public DateTime FechaFin { get; set; }
        
        [Required]
        public EstadoVisita Estado { get; set; } = EstadoVisita.Solicitada;
        
        [StringLength(500)]
        public string? Notas { get; set; }

        // Navegación
        public virtual Inmueble Inmueble { get; set; } = null!;
        public virtual IdentityUser Usuario { get; set; } = null!;
    }
}