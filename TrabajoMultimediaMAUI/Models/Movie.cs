using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace TrabajoMultimediaMAUI.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Titulo { get; set; } = string.Empty;
        [Required]
        public string Director { get; set; } = string.Empty;

        [Required]
        public int AnhoLanzamiento { get; set; } = 0;

        [Required]
        public string Genero { get; set; } = string.Empty;
        public string? Sinopsis { get; set; }
        public string? RutaImagen { get; set; }
    }
}
