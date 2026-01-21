using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PeliculasApi.Data;
using PeliculasApi.DTOs;
using PeliculasApi.Models;
using System.Security.Cryptography.Xml;
using Microsoft.AspNetCore.Hosting;

namespace PeliculasApi.Controllers
{

    [ApiController] // Indica que la clase es un controlador API. Valida parámetros y genera respuestas como 400 si los datos no son correctos
    [Route("api/[controller]")] // Define la ruta base , el controller se sustituye por el nombre de la clase Movies


    public class PeliculasController : ControllerBase // Proporciona métodos utiles como BadRequest, Ok...
    {
        private readonly ApplicationDbContext _context; // Dependencia para acceder a la base de datos es la puetta de entrada a ella
        
        private readonly IWebHostEnvironment _env; // Dependencia para las rutas de imágenes. te dice donde está la app y te da acceso a rutas
                                                   // y lo uso para guardar y leer imágenes

        // Constructor que recibe el contexto de la base de datos
        public PeliculasController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;

        }



        // Métodos GET


        // Get all

        /// <summary>Devuelve todas las películas con la información completa</summary>
        /// <returns>Lista de todas las películas con información completa</returns>

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GetAllPeliculasDTO>>> GetAll()
        {
            // Consulta la DB y trae todos los elementos
            var peliculas = await _context.Peliculas.ToListAsync();

            // Mapea el modelo DB a DTO. Convertimos entidades Movie a GetAllPeliculasDTO y así no mostramos todos nuestro
            // contenido ya que el DTO solo tiene lo que queremos mostrar al cliente
            // Este mapeo sería un SELECT * FROM Peliculas y luego un mapeo a DTO
            var lista = peliculas.Select(a => new GetAllPeliculasDTO
            {
                Id = a.Id,
                Titulo = a.Titulo,
                Director = a.Director,
                AnhoLanzamiento = a.AnhoLanzamiento,
                Genero = a.Genero,
                Sinopsis = a.Sinopsis,
                RutaImagen = a.RutaImagen
            });

            return Ok(lista);
        }




        // Get por Id completo

        /// <summary>Devuelve la asignatura completa del ID que introduzcas</summary>
        /// <returns>Lista completa</returns>

        [HttpGet("{id}")]
        public async Task<ActionResult<GetAllPeliculasDTO>> GetById(int id)
        {
            var pelicula = await _context.Peliculas.FindAsync(id);

            if (pelicula == null)
            {
                return NotFound("No se ha encontrado ninguna película con ese Id");
            }


            var peliculaDto = new GetAllPeliculasDTO // Este mapeo se usa cuando se devuelve una lista
            {
                Id = pelicula.Id,
                Titulo = pelicula.Titulo,
                Director = pelicula.Director,
                AnhoLanzamiento = pelicula.AnhoLanzamiento,
                Genero = pelicula.Genero,
                Sinopsis = pelicula.Sinopsis,
                RutaImagen = pelicula.RutaImagen
            };

            return Ok(peliculaDto);

        }




        // Get info básica (Id, Título, Género y Sinopsis) por id

        /// <summary>Devuelve información básica: Id, Título, Género y Sinopsis</summary>
        /// <returns>Lista completa</returns>

        [HttpGet("{id}/infoBasica")]
        public async Task<ActionResult<GetInfoBasicaDTO>> GetInfoBasicaById(int id)
        {
            var pelicula = await _context.Peliculas.FindAsync(id); // Consulta la Base de datos y trae la película con el id indicado

            if (pelicula == null)
            {
                return NotFound("No se ha encontrado ninguna película con ese Id"); // Si no existe la película con ese id devuelve 404
            }

            var peliculaDto = new GetInfoBasicaDTO // Mapeamos la película a un DTO que solo tiene los campos básicos
            {
                Id = pelicula.Id,
                Titulo = pelicula.Titulo,
                Genero = pelicula.Genero,
                Sinopsis = pelicula.Sinopsis
            };

            return (peliculaDto); // Devolemos al cliente el DTO con la info básica
        }



        // Get por género

        /// <summary>Devuelve todas las películas que coincidan con el género introducido</summary>
        /// <returns>Lista completa</returns>


        [HttpGet("genero/{genero}")]
        public async Task<ActionResult<IEnumerable<GetAllPeliculasDTO>>> GetByGenero(string genero)
        {
            var peliculas = await _context.Peliculas // Esto lo que hace es acceder a la tabla de datos y filtrar por género
                .Where(p => p.Genero.ToLower().Contains(genero.ToLower()))// En el WHERE se hace una comparacion ignorando may y min entre
                                                                          // el genero de la base de datos y el que se pasa en la firma
                .ToListAsync();

            if (peliculas == null) // Comprobamos que existe
            {
                return NotFound("No se encontraron ninguna película con ese Id");
            }

            var lista = peliculas.Select(a => new GetAllPeliculasDTO // Mapeamos para devolver un DTO y no la entidad
            {
                Id = a.Id,
                Titulo = a.Titulo,
                Director = a.Director,
                AnhoLanzamiento = a.AnhoLanzamiento,
                Genero = a.Genero,
                Sinopsis = a.Sinopsis,
                RutaImagen = a.RutaImagen
            });

            return Ok(lista); // Retornamos la lista al cliente


        }




        // Get por año de publicación

        /// <summary>Devuelve todas las películas que coincidan con el Año que introduzcas</summary>
        /// <returns>Lista completa</returns>


        [HttpGet("anho/{anho}")]
        public async Task<ActionResult<IEnumerable<GetAllPeliculasDTO>>> GetByAnho(int anho)
        {
            var peliculas = await _context.Peliculas // Compara el año de lanzamiento de la BBDD con el que el cliente pasa en la firma
                .Where(p => p.AnhoLanzamiento == anho)
                .ToListAsync();

            if (anho > 2026 || anho < 1895) // Hago validación del año que introduce el cliente, ya que el DTO
                                            // que devolvemos, al ser un GET no tiene validación incorporada
            {
                return BadRequest("No puede haber una película superior a 2026 ni inferior a 1895");
            }

            if (peliculas == null) // Comprobamos que existe
            {
                return NotFound("El valor es null");
            }


            var lista = peliculas.Select(a => new GetAllPeliculasDTO //Mapeamos la entidad a DTO
            {
                Id = a.Id,
                Titulo = a.Titulo,
                Director = a.Director,
                AnhoLanzamiento = a.AnhoLanzamiento,
                Genero = a.Genero,
                Sinopsis = a.Sinopsis,
                RutaImagen = a.RutaImagen
            });

            return Ok(lista); // Devolvemos la lista al clientes
        }




        // Get por director

        /// <summary>Devuelve todas las películas que coincidan con el Director que introduzcas</summary>
        /// <returns>Lista completa</returns>

        [HttpGet("director/{director}")]
        public async Task<ActionResult<IEnumerable<GetAllPeliculasDTO>>> GetByDirector(string director)
        {
            var peliculas = await _context.Peliculas // Compara el Director de lanzamiento de la BBDD con el que el cliente pasa en la firma
                .Where(p => p.Director.ToLower().Contains(director.ToLower())) // Pasamos ambos autores a minúsculas y comprobamos
                                                                               // si el de la BBDD contiene el que pasa el cliente
                                                                               // sin importar si pone solo el nombre o el apellido o ambos
                .ToListAsync();

            if (!peliculas.Any()) // Verifica si la lista está vacía
            {
                return NotFound($"No se encontraron películas del director '{director}'");
            }


            var lista = peliculas.Select(a => new GetAllPeliculasDTO // Mapeamos la entidad a DTO
            {
                Id = a.Id,
                Titulo = a.Titulo,
                Director = a.Director,
                AnhoLanzamiento = a.AnhoLanzamiento,
                Genero = a.Genero,
                Sinopsis = a.Sinopsis,
                RutaImagen = a.RutaImagen
            });

            return Ok(lista); // Devolvemos la lista al clientes


        }






        // Método POST


        /// <summary>Crea una película nueva</summary>
        /// <returns>Lista completa</returns>
        [HttpPost]
        public async Task<ActionResult> PostPelicula(PostPeliculaDTO dto) // Recibe el DTO con el contenido de la nueva película
        {

            // Mapea del DTO de entrada al Modelo de DB (Movie)
            // Va a gacer que dto, pase de PostPeliculaDTO a Movie

            var pelicula = new Movie // Creo una nueva película y copio el contenido
                                     // del DTO a Movie.cs. Es el mapeo de datos
            {
                // No mapeamos el Id ya que se genera automáticamente por la DB
                Titulo = dto.Titulo,
                Director = dto.Director,
                AnhoLanzamiento = dto.AnhoLanzamiento,
                Genero = dto.Genero,
                Sinopsis = dto.Sinopsis,
                RutaImagen = dto.RutaImagen
            };

            // Usamos _context que hace puente con la ApplicationDbContext.cs y 
            // añadimos la nueva pelicula a la tabla Peliculas de ApplicationDbContext.cs
            _context.Peliculas.Add(pelicula);

            await _context.SaveChangesAsync(); // Guarda los cambios en la BBDD y le da ID a pelicula

            // Retorna el código 201 Created y la ubicación del nuevo recurso,
            // lo que le permite al cliente acceder a la nueva película creada
            // desde la ruta GetById. El último parámetro es el objeto creado
            return CreatedAtAction(nameof(GetById), new { id = pelicula.Id },
                pelicula);
        }





        // Método PUT

        /// <summary>Modifica una película según el ID</summary>
        /// <returns>Lista completa</returns>

        [HttpPut("{id}")]
        public async Task<ActionResult> putPelicula(int id, PutPeliculaDTO dto) // Recibe el id de la película a modificar y
                                                                                // el DTO con los nuevos datos
        {

            var pelicula = await _context.Peliculas.FindAsync(id); // Cargo las películas de
                                                                   // la Base de datos por id en una
                                                                   // variable pelicula

            if (pelicula == null) // Valido si existe la película con ese id
                return NotFound("No se encontró una película con ese Id");

            // Aquí el orden es diferente, ya que a esa película le voy a asignar los nuevos valores del DTO.
            // El motivo de hacer un DTO para esto es para validar los datos que el cliente envía.
            pelicula.Titulo = dto.Titulo;
            pelicula.Director = dto.Director;
            pelicula.AnhoLanzamiento = dto.AnhoLanzamiento;
            pelicula.Genero = dto.Genero;
            pelicula.Sinopsis = dto.Sinopsis;
            pelicula.RutaImagen = dto.RutaImagen;


            // Guardo los cambios
            await _context.SaveChangesAsync();

            // Devuelve no content que significa que se ha hecho correctamente pero no devuelve nada
            return NoContent();

        }



        // Método DELETE

        /// <summary>Elimina una película según el ID</summary>
        /// <returns>Lista completa</returns>

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePelicula(int id) // Recibe el id de la película a eliminar
        {
            var pelicula = await _context.Peliculas.FindAsync(id); // Cargo las películas de la Base de datos por id en una variable pelicula

            if (pelicula == null) // Valido si existe la película con ese id
                return NotFound();

            _context.Peliculas.Remove(pelicula); // Elimina la película de la base de datos

            await _context.SaveChangesAsync(); // Guarda los cambios en la base de datos

            return NoContent(); // Retorna 204 No Content, se ha realizado correctament epero no devuelve nada
        }






        // Subir imágenes

        /// <summary>Sube una imagen introduciendo el id
        /// de la película a la que quieres añadir la nueva imagen y la imagen en si</summary>
        /// <returns>Lista completa</returns>

        [HttpPost("{id}/imagen")]

        public async Task<ActionResult> SubirPoster(int id, IFormFile archivo) // Recibe el id y el archivo binario del poster
        {
            // 1. Buscar la Película
            var pelicula = await _context.Peliculas.FindAsync(id); // Cargo las películas de la BBDD
                                                                   // por id en una variable pelicula

            if (pelicula == null) // Valido si existe la película con ese id
            {
                return NotFound(); // Error 404
            }

            // Indico cual es la carpeta y el archivo.
            // ContentRootPath es la raíz del proyecto y es un método de la interfaz IWebHostEnvironment
            // que devuelve la ruta física del directorio raíz de la aplicación. Y lo que hago es combinar
            // esa ruta con la carpeta Posters donde se van a guardar las imágenes (Path.combine)
            var carpetaPosters = Path.Combine(_env.ContentRootPath, "Posters");


            if (!Directory.Exists(carpetaPosters)) // Compruebo que exista la carpeta y sino la creo
            {
                Directory.CreateDirectory(carpetaPosters);
            }

            // Creo un nombre para el archivo, en este caso uso el título de la película
            var nombreIgualitario = pelicula.Titulo
            .Replace(' ', '_') // Reemplazo los espacios por guiones bajos
            .ToLowerInvariant(); // Pone todo en minúsculas, a diferencia de toLower(), este método
                                 // No depende de la cultura o el idioma del usuario, sino que es una 
                                 // Convención fija para convertir caracteres a minúsculas


            // Esto es un método para eliminar caracteres inválidos en nombres de archivos como
            // por ejemplo / \ : ?...
            var caracteresInvalidos = Path.GetInvalidFileNameChars();

            //La siguiente línea reemplaza los caracteres inválidos por guiones bajos usando join y split
            // Join une con guiones bajos cada vez que split ha dividido por un caracter inválido
            nombreIgualitario = string.Join("_", nombreIgualitario.Split(caracteresInvalidos));

            // Aquí creo el nombre final del archivo, sin caracteres inválidos
            // y con el id y la extensión .png
            var nombreArchivo = $"{nombreIgualitario}_{pelicula.Id}.png";

            // Aquí defino la ruta completa del archivo
            var rutaCompletaArchivo = Path.Combine(carpetaPosters, nombreArchivo); // Crea la ruta


            // Esta validación de abajo elimina la imagen anterior si existiera
            if (!string.IsNullOrEmpty(pelicula.RutaImagen))
            {
                var rutaAntigua = Path.Combine(_env.ContentRootPath, pelicula.RutaImagen);
                if (System.IO.File.Exists(rutaAntigua))
                {
                    System.IO.File.Delete(rutaAntigua);
                }
            }

            // Guardo el archivo. La variable nuevoArchivo copia el contenido binario en la ruta definida
            using (var nuevoArchivo = new FileStream(rutaCompletaArchivo, FileMode.Create))
            {
                await archivo.CopyToAsync(nuevoArchivo); // Copia el contenido del archivo subido al nuevoArchivo
            }

            // Esta será la url relativa que se guardará en la DB y que usarán los clientes para acceder a la imagen
            var rutaRelativaBbDd = $"Posters/{nombreArchivo}";

            // Le pone a la película en la base de datos la ruta relativa
            pelicula.RutaImagen = rutaRelativaBbDd;

            // Guardo los cambios en la base de datos
            await _context.SaveChangesAsync();

            // Devuelve 200 OK con un mensaje y la ruta relativa en la base de datos
            return Ok(new { mensaje = "Imagen subida y actualizada con éxito.", ruta = rutaRelativaBbDd });
        }




        // Abrir imágenes

        /// <summary>Muestra la imagen del id de la película que indiques</summary>
        /// <returns>Lista completa</returns>

        [HttpGet("{id}/poster")]

        public async Task<ActionResult> Mostrarposter(int id) // Recibe el id de la película de la que se
                                                              // quiere descargar el póster
        {
            // Cargo las películas de la Base de datos por id en una variable peliculas
            var pelicula = await _context.Peliculas.FindAsync(id);

            // Valido que exista una película con ese Id y que tenga una ruta de imagen asignada
            if (pelicula == null || string.IsNullOrEmpty(pelicula.RutaImagen))
            {
                return NotFound("No se encontró la película o no tiene un póster asignado.");
            }

            // Extraemos la ruta de la imagen de la base de datos
            var rutaBaseDeDatos = pelicula.RutaImagen;

            // Defino la ruta completa con ContentRootPath que es la raiz del proyecto y rutaBaseDedatos
            // Que es la ruta que se gurada por ejemplo Posters/el_padrino_3.png
            var rutaCompletaArchivo = Path.Combine(_env.ContentRootPath, rutaBaseDeDatos);

            // Valida si existe el archivo, si no existe, retorna 404
            if (!System.IO.File.Exists(rutaCompletaArchivo))
            {
                return NotFound("No se encuentra ese poster");
            }


            // Determinamos el tipo de archivo que es, en este caso siempre png
            // para que el navegador sepa como mostrarlo.
            // más adelante usaré "application/octet-stream" para descargar
            string tipoImagen = "image/png";

            // FileStreamResult lee el archivo del disco y lo envía como respuesta HTTP.
            var fileStream = new FileStream(rutaCompletaArchivo, FileMode.Open, FileAccess.Read);

            // Devolvemos el archivo directamente, no un JSON.
            return File(fileStream, tipoImagen);
        }



        // Descargar imágenes

        /// <summary>Descarga la imagen del id de la película que indiques</summary>
        /// <returns>Archivo PNG descargable</returns>

        [HttpGet("{id}/descargar-poster")]
        public async Task<ActionResult> DescargarPoster(int id)
        {
            // Buscar la película en la base de datos
            var pelicula = await _context.Peliculas.FindAsync(id);

            // Validar que existe la película y tiene imagen
            if (pelicula == null || string.IsNullOrEmpty(pelicula.RutaImagen))
            {
                return NotFound("No se encontró la película o no tiene un póster asignado.");
            }

            // Construir la ruta completa al archivo
            var rutaCompletaArchivo = Path.Combine(_env.ContentRootPath, pelicula.RutaImagen);

            // Verificar que el archivo existe físicamente
            if (!System.IO.File.Exists(rutaCompletaArchivo))
            {
                return NotFound("No se encuentra ese poster");
            }

            // Leer el archivo como array de bytes
            var fileBytes = await System.IO.File.ReadAllBytesAsync(rutaCompletaArchivo);

            // Obtiene el nombre del archivo desde la ruta de la base de datos
            // para darle el nombre correcto al descargarlo
            var nombreArchivo = Path.GetFileName(pelicula.RutaImagen);

            // Return que descarga el archivo
            // "application/octet-stream" hace que el navegador descargue el archivo
            // en lugar de mostrarlo. El tercer parámetro (nombreArchivo)
            // es el nombre con el que se descargará el archivo
            return File(fileBytes, "application/octet-stream", nombreArchivo);
        }








        // Exportar a JSON

        /// <summary>Exportas todas las películas s JSON</summary>
        /// <returns>Lista completa</returns>


        [HttpGet("exportar/json")] // Hará un get y luego exportará a JSON
        public async Task<ActionResult> ExportarPeliculasAJson() // Método asíncrono que un ActionResult, es decir una acción http 
        {
            var peliculas = await _context.Peliculas.ToListAsync(); // Cargo las películas de la Base de datos en una variable peliculas

            var peliculasDto = peliculas.Select(a => new GetAllPeliculasDTO // Mapea las películas a DTO
            {
                Id = a.Id,
                Titulo = a.Titulo,
                Director = a.Director,
                AnhoLanzamiento = a.AnhoLanzamiento,
                Genero = a.Genero,
                Sinopsis = a.Sinopsis,
                RutaImagen = a.RutaImagen
            });

            var json = System.Text.Json.JsonSerializer.Serialize(peliculasDto, new System.Text.Json.JsonSerializerOptions
            {

                WriteIndented = true // Para que el JSON esté bien formateado

            }); // Convierte la lista de DTO a JSON (Serializar) con el metodo JsonSerializer

            var nombreArchivo = "peliculas_exportadas.json"; // Defino el nombre del archivo que se va a guardar
            
            var rutaCarpeta = Path.Combine(_env.ContentRootPath, "exportadoJson"); // Esta es la ruta a la que va a ir. Raíz del proyecto + carpeta exportadoJson

            if (!Directory.Exists(rutaCarpeta)) // Comprueba si existe la carpeta exportadoJson, si no existe la crea
            {
                Directory.CreateDirectory(rutaCarpeta);
            }

            var rutaCompletaArchivo = Path.Combine(rutaCarpeta, nombreArchivo); // Crea la ruta final del archivo

            await System.IO.File.WriteAllTextAsync(rutaCompletaArchivo, json); // Escribe el JSON en el archivo. Recibe la ruta(rutaCompletaArchivo) y el JSON (json)

            return Ok(new { mensaje = "Se han exportado las películas", ruta = $"exportadoJson/{nombreArchivo}" });
            // El return, devuelve un 200 (OK) y dos cosas, la primera un mensaje de que se ha exportado correctamente
            // y lo segundo la ruta donde está guardado el archivo
        }




        // Exportar a JSON por id

        /// <summary>Exportas únicamente a JSON la película con el Id que indiques</summary>
        /// <returns>Lista completa</returns>


        // El símbolo $ dignifica que el texto es interpolado, es decir, que puede tener {} dentro lo que significa que se pueden poner variables.
        // así puedo por ejemplo poner el nombre de una variable o el id para guardarlo de una forma específica
        [HttpGet("exportar/json/{id}")] // Hará un get y luego exportará a JSON
        public async Task<ActionResult> ExportarPeliculaPorIdAJson(int id) // Método asíncrono que un ActionResult, es decir una acción http 
        {
            var pelicula = await _context.Peliculas.FindAsync(id); // Cargo la película de la Base de datos en una variable pelicula

            if (pelicula == null) // Valido que existe una película con ese Id
            {
                return NotFound("No hay ninguna película con ese ID");
            }

            var peliculaDto = new GetAllPeliculasDTO // Mapea la película a DTO
            {
                Id = pelicula.Id,
                Titulo = pelicula.Titulo,
                Director = pelicula.Director,
                AnhoLanzamiento = pelicula.AnhoLanzamiento,
                Genero = pelicula.Genero,
                Sinopsis = pelicula.Sinopsis,
                RutaImagen = pelicula.RutaImagen
            };

            var json = System.Text.Json.JsonSerializer.Serialize(peliculaDto, new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true // Para que el JSON esté bien formateado y no esté todo en una linea

            }); // Convierte la lista de DTO a JSON (Serializar) con el metodo JsonSerializer

            var nombreArchivo = $"exportada_{id}.json"; // Defino el nombre del archivo que se va a guardar
            var rutaCarpeta = Path.Combine(_env.ContentRootPath, "exportadoJsonId"); // Esta es la ruta a la que va a ir. Raíz del proyecto + carpeta exportadoJson

            if (!Directory.Exists(rutaCarpeta)) // Comprueba si existe la carpeta exportadoJson, si no existe la crea
            {
                Directory.CreateDirectory(rutaCarpeta);
            }

            var rutaCompletaArchivo = Path.Combine(rutaCarpeta, nombreArchivo); // Crea la ruta final del archivo

            await System.IO.File.WriteAllTextAsync(rutaCompletaArchivo, json); // Escribe el JSON en el archivo.
                                                                               // Recibe la ruta(rutaCompletaArchivo) y el JSON (json)

            return Ok(new { mensaje = "Se ha exportado la película", ruta = $"exportadoJsonId/{nombreArchivo}" });
            // Esta variable ruta lo que hace es ayudar al cliente que lo ve donde está el archivo
        }



        // Exportar a CSV

        /// <summary>Exportas todas las películas a CSV</summary>

        [HttpGet("exportar/csv")] // Hará un get y luego exportará a CSV

        public async Task<ActionResult> ExportarPeliculasACsv() // Método asíncrono que un ActionResult, es decir una acción http 
        {
            var peliculas = await _context.Peliculas.ToListAsync(); // Cargo las películas de la Base de datos en una variable peliculas

            var peliculasDto = peliculas.Select(a => new GetAllPeliculasDTO // Mapea las películas a DTO
            {
                Id = a.Id,
                Titulo = a.Titulo,
                Director = a.Director,
                AnhoLanzamiento = a.AnhoLanzamiento,
                Genero = a.Genero,
                Sinopsis = a.Sinopsis,
                RutaImagen = a.RutaImagen
            });

            // Construyo la cabecera del CSV y luego voy añadiendo cada película
            var csv = "Id,Titulo,Director,AnhoLanzamiento,Genero,Sinopsis,RutaImagen\n";

            for (int i = 0; i < peliculasDto.Count(); i++)
            {
                var pelicula = peliculasDto.ElementAt(i);
                csv += $"{pelicula.Id},{pelicula.Titulo},{pelicula.Director},{pelicula.AnhoLanzamiento},{pelicula.Genero},{pelicula.Sinopsis},{pelicula.RutaImagen}\n";
            }

            var nombreArchivo = "peliculas_exportadas.csv"; // Defino el nombre del archivo que se va a guardar

            var rutaCarpeta = Path.Combine(_env.ContentRootPath, "exportadoCsv"); // Esta es la ruta a la que va a ir. Raíz del proyecto + carpeta exportadoCsv

            if (!Directory.Exists(rutaCarpeta)) // Comprueba si existe la carpeta exportadoCsv, si no existe la crea
            {
                Directory.CreateDirectory(rutaCarpeta);
            }

            var rutaCompletaArchivo = Path.Combine(rutaCarpeta, nombreArchivo); // Crea la ruta final del archivo

            await System.IO.File.WriteAllTextAsync(rutaCompletaArchivo, csv); // Escribe el CSV en el archivo. Recibe la ruta(rutaCompletaArchivo) y el CSV (csv)

            return Ok(new { mensaje = "Se han exportado las películas", ruta = $"exportadoCsv/{nombreArchivo}" });
            // El return, devuelve un 200 (OK) y dos cosas, la primera un mensaje de que se ha exportado correctamente
            // y lo segundo la ruta


        }
    }










}





