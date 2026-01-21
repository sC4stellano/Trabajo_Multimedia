using System.ComponentModel.DataAnnotations;

namespace PeliculasApi.DTOs
{

    // DTO para crear una película (POST). Incluye las validaciones, tanto de los campos requeridos
    // como de las reglas que se deben de seguir a la hora de postear en cuanto a máximos y mínimos
    // de caracteres o rango de años
    public class PostPeliculaDTO
    {

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(100, ErrorMessage = "El campo {0} no debe exceder {1} caracteres.")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(100, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string Director { get; set; } = string.Empty;

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Range(1895, 2026, ErrorMessage = "El año no puede ser inferior a {1} ni superior a {2}.")]
        public int AnhoLanzamiento { get; set; } = 0;

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(100, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres.")]
        public string Genero { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "La {0} no puede tener más de {1} caracteres.")]
        public string? Sinopsis { get; set; }
        public string? RutaImagen {  get; set; }



    }
}
