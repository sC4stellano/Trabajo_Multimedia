using System.ComponentModel.DataAnnotations;

namespace PeliculasApi.DTOs
{
    public class PutPeliculaDTO
    {
        // Las validaciones lo que hacen es asegurarse de que los datos que se envían al actualizar una película son correctos
        // y funcionan de la siguiente manera: 
        // - [Required]: Indica que el campo es obligatorio y no puede estar vacío.
        // - [StringLength]: Establece una longitud máxima para el campo, evitando que se envíen cadenas demasiado largas.
        // - [Range]: Define un rango válido para valores numéricos, asegurando que el año de lanzamiento esté dentro de un rango con sentido
        // ya que una película no puede haber sido creada antes que la primera película ni después del año en el que estamos.
        // y si no se cumplen estas validaciones, se devolverán mensajes de error específicos para cada caso.
        // las llaves {0}, {1}, {2} en los mensajes de error se reemplazan automáticamente por el nombre del campo
        // y los valores especificados en los atributos.
        

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(100, ErrorMessage = "El campo {0} no debe exceder {1} caracteres.")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(100, ErrorMessage = "El campo {0} no puede tener más de  {1} caracteres.")]
        public string Director { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio.")]
        [Range(1895, 2026, ErrorMessage = "El año no puede ser inferior a {1} ni superior a {2}.")]
        public int AnhoLanzamiento { get; set; }

        [Required(ErrorMessage = "El campo {0} es obligatorio")]
        [StringLength(100, ErrorMessage = "El campo {0} no puede tener más {1} caracteres.")]
        public string Genero { get; set; }

        [StringLength(500, ErrorMessage = "La {0} no puede tener más de {1} caracteres.")]
        public string? Sinopsis { get; set; }
        public string? RutaImagen { get; set; }


    }
}
