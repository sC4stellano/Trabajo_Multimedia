namespace PeliculasApi.DTOs
{

    // DTO de información básica (Id, Título, Género, Sinopsis)
    public class GetInfoBasicaDTO
    {

        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Genero { get; set; } = string.Empty;
        public string? Sinopsis { get; set; }

    }
}
