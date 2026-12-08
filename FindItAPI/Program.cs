
using FindIt_Aplicacion.Interfaces;
using FindIt_Aplicacion.Services;
using FindIt_Dominio.Entities;
using FindIt_Infraestructura.Data;
using FindIt_Infraestructura.Repositories;
using FindIt_Infraestructura.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// CONEXION A POSTGRESQL
builder.Services.AddDbContext<FindItDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// CONFIGURACION DE IDENTITY
builder.Services.AddIdentity<Usuario, IdentityRole>()
    .AddEntityFrameworkStores<FindItDbContext>()
    .AddDefaultTokenProviders();

// CONFIGURACION JWT
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Falta configurar Jwt:Key");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultScheme =
        JwtBearerDefaults.AuthenticationScheme;

})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],

        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey)
        ),

        ClockSkew = TimeSpan.Zero
    };
});

// CONFIGURACION CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("FindItPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// REGISTRO DE REPOSITORIOS Y SERVICIOS
builder.Services.AddScoped<IComunidadRepository, ComunidadRepository>();
builder.Services.AddScoped<IComunidadService, ComunidadService>();
builder.Services.AddHttpClient<IEmailService, EmailService>(); 
builder.Services.AddScoped<IReporteUsuarioService, ReporteUsuarioService>();
builder.Services.AddScoped<IReporteRepository, ReporteRepository>();
builder.Services.AddScoped<IAlmacenamientoArchivos,CloudinaryStorageService>();
builder.Services.AddScoped<IReporteRepository, ReporteRepository>();
builder.Services.AddScoped<IReporteService, ReporteService>();
builder.Services.AddScoped<IAlmacenamientoArchivos, CloudinaryStorageService>();
builder.Services.AddScoped<IDispositivoNotificacionRepository, DispositivoNotificacionRepository>();
builder.Services.AddScoped<INotificacionService, NotificacionService>();

// ALMACENAMIENTO DE IMAGENES EN CLOUDINARY
builder.Services.AddScoped<
    IAlmacenamientoArchivos,
    CloudinaryStorageService
>();

// CONTROLADORES
builder.Services.AddControllers();

// SWAGGER
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Introduce tu token JWT. Ejemplo: Bearer eyJhbGciOi..."
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// SWAGGER HABILITADO EN TODOS LOS ENTORNOS
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

// ARCHIVOS ESTATICOS
app.UseStaticFiles();

// CORS
app.UseRouting();
app.UseCors("FindItPolicy");

// CREAR ROLES Y CUENTA PRINCIPAL
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var roleManager = services
        .GetRequiredService<RoleManager<IdentityRole>>();

    var userManager = services
        .GetRequiredService<UserManager<Usuario>>();

    await RoleSeeder.SeedRolesAsync(roleManager);

    await AdminSistemaSeeder.SeedAdminSistemaAsync(
        userManager,
        builder.Configuration);
}

// AUTENTICACION Y AUTORIZACION
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
