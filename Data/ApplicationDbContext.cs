using Microsoft.EntityFrameworkCore;
using PeliculasApi.Models;
using System.Security.Cryptography.Xml;

namespace PeliculasApi.Data
{
    // Esta clase actua como puente entrre la base de datos real (SQLite) y el controlador
    public class ApplicationDbContext : DbContext // Al heredar de DbContext,
                                                  // esta clase obtiene todas las funcionalidades de
                                                  // Entity Framework Core
                                                  // como SaveChanges, Find, Add, Remove, etc.
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }
        public DbSet<Movie> Peliculas { get; set; } // representa la tabla Peliculas en la base de datos

    }
}
