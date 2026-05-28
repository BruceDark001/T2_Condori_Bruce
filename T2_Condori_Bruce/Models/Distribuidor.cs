using System.ComponentModel.DataAnnotations;

namespace T2_Condori_Bruce.Models
{
    public class Distribuidor
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ingresar el nombre del distribuidor es: obligatorio.")]
        [Display(Name = "Nombre del Distribuidor")]
        public string NombreDistribuidor { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese la razón social es: obligatoria.")]
        [Display(Name = "Razón Social")]
        public string RazonSocial { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el teléfono es: obligatorio.")]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; } = string.Empty;

        [Required(ErrorMessage = "El año de inicio de operación es obligatorio.")]
        [Range(1900, 3000, ErrorMessage = "El año debe estar entre 1900 y 3000.")]
        [Display(Name = "Año de Inicio de Operación")]
        public int AnioInicioOperacion { get; set; }

        [Required(ErrorMessage = "El nombre del contacto es obligatorio.")]
        [Display(Name = "Contacto")]
        public string Contacto { get; set; } = string.Empty;
    }
}