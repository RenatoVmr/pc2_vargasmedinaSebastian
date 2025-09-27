using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace pc2_vargasmedinaRenatoSebastian.Models
{
    public class Reserva
    {
        public int Id { get; set; }
        
        [Required]
        public int InmuebleId { get; set; }
        
        [Required]
        public string UsuarioId { get; set; } = string.Empty;
        
        [Required]
        public DateTime FechaExpiracion { get; set; }
        
        [Required]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        // Navegación
        public virtual Inmueble Inmueble { get; set; } = null!;
        public virtual IdentityUser Usuario { get; set; } = null!;
    }
}