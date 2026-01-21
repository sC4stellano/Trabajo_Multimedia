using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TrabajoMultimediaMAUI.Models;


namespace TrabajoMultimediaMAUI.Services
{
    public interface IRestService
    {
        Task<List<Movie>> GetPeliculasAsync();
        Task<Movie> GetPeliculaAsync(int id);
        Task<Movie> AddPeliculaAsync(Movie pelicula);
        Task UpdatePeliculaAsync(int id, Movie pelicula);
        Task DeletePeliculaAsync(int id);
        Task<byte[]> GetPosterAsync(string ruta); // Para descargar póster
        Task<List<Movie>> BuscarPeliculasAsync(string? genero, int? ano, string? director);
        Task<byte[]> ExportarJsonAsync(); // Similar para CSV
    }
    public class RestService : IRestService
    {
        private readonly HttpClient _httpClient;

        public RestService(HttpClient client)
        {
            _httpClient = client;
        }

        public async Task<List<Movie>> GetPeliculasAsync()
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<List<Movie>>("peliculas") ?? new();
            }
            catch (Exception)
            {
                return new();
            }
        }

        public async Task<Movie> GetPeliculaAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Movie>($"peliculas/{id}") ?? new();
        }

        public async Task<Movie> AddPeliculaAsync(Movie pelicula)
        {
            var response = await _httpClient.PostAsJsonAsync("peliculas", pelicula);
            return await response.Content.ReadFromJsonAsync<Movie>() ?? new();
        }

        public async Task UpdatePeliculaAsync(int id, Movie pelicula)
        {
            await _httpClient.PutAsJsonAsync($"peliculas/{id}", pelicula);
        }

        public async Task DeletePeliculaAsync(int id)
        {
            await _httpClient.DeleteAsync($"peliculas/{id}");
        }

        public async Task<byte[]> GetPosterAsync(string ruta)
        {
            return await _httpClient.GetByteArrayAsync($"posters/{ruta}");
        }

        public async Task<List<Movie>> BuscarPeliculasAsync(string? genero, int? ano, string? director)
        {
            var query = $"?genero={genero}&ano={ano}&director={director}";
            return await _httpClient.GetFromJsonAsync<List<Movie>>($"peliculas{query}") ?? new();
        }

        public async Task<byte[]> ExportarJsonAsync()
        {
            return await _httpClient.GetByteArrayAsync("peliculas/export/json");
        }
    }
}


