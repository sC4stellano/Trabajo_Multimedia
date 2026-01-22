using Microsoft.EntityFrameworkCore;
using PeliculasApi.Data;
using System.Reflection;
using static System.Net.Mime.MediaTypeNames;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
options.UseSqlite("Data Source=peliculas.db"));


builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "PeliculasApi", Version = "v1" });

    c.AddSecurityDefinition("basic", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization", // Nombre del header de autorización
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "basic", // Se define el basic, que es un estandard de autenticación HTTP
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Autenticación básica: Usuario: <b>admin</b>, Contraseña: <b>password</b>"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "basic"
                }
            },
            new string[] {}
        }
    });



    // Esto es para ver los comentarios XML en swagger
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
 
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); // Genera l JSON en swagger

    app.UseSwaggerUI(c => // Interfaz web en swagger
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Peliculas API V1");

    });

    
}

app.UseHttpsRedirection();

app.Use(async (context, next) =>
{

    var path = context.Request.Path;


    // Para que elos metodos sepan que requieren auntenticación, si no psan el if, 401
    // es decir, verifica si la petición tiene el header de autenticación
    if (!context.Request.Headers.ContainsKey("Authorization"))
    {
        context.Response.StatusCode = 401;
        await context.Response.WriteAsync("Se requiere autenticación");
        return;
    }

    // Obtener el valor del header de autenticación
    // Es decir: Authorization: "Basic anVhbjoxMjM=", la variable authHeader guarda
    // "Basic anVhbjoxMjM="

    var authHeader = context.Request.Headers["Authorization"].ToString();

    

    if (authHeader.StartsWith("Basic ")) // Verifica que empieza por Basic
                                         // que es el formato correcto de
                                         // autenticación HTTP
    {

        // Extraer la parte codificada, es decir se quedaría con anVhbjoxMjM=
        // (Sería como un Hash en java)

        var encodedCredentials = authHeader["Basic ".Length..];


        // Decodificar la cadena para obtener el usuario y la contraseña
        var descodificarContrasenha = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(encodedCredentials));

        // Por ejemplo decodedCredentials = "juan:123"

        // Separar el usuario y la contraseña como en java user:contrasenha del proyecto
        var partesContrasenha = descodificarContrasenha.Split(':', 2);

        // Verifica que hay un user y una contraseña y que son correctos y harcodeados compruebo que son "juan" y "123"
        if (partesContrasenha.Length == 2 && partesContrasenha[0] == "juan" && partesContrasenha[1] == "123")
        {
            await next(); // La autenticación es exitosa.
            return;
        }
    }

    context.Response.StatusCode = 401; // Si se ha fallado la autenticación
    await context.Response.WriteAsync("Credenciales inválidas");
});


app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
