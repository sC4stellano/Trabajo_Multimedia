namespace PeliculasApi.DTOs
{

    // DTO de toda la información de las películas
    public class GetAllPeliculasDTO
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Director { get; set; }
        public int AnhoLanzamiento { get; set; }
        public string Genero { get; set; }
        public string? Sinopsis { get; set; }
        public string? RutaImagen { get; set; }

    }
}
