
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

// REGISTRO DE REPOSITORIOS Y SERVICIOS
builder.Services.AddScoped<IComunidadRepository, ComunidadRepository>();
builder.Services.AddScoped<IComunidadService, ComunidadService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IReporteUsuarioService, ReporteUsuarioService>();

// CONTROLADORES
builder.Services.AddControllers();

// SWAGGER
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// CREAR ROLES Y CUENTA PRINCIPAL
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var roleManager = services
        .GetRequiredService<RoleManager<IdentityRole>>();

    var userManager = services
        .GetRequiredService<UserManager<Usuario>>();

    // CREAR LOS ROLES
    await RoleSeeder.SeedRolesAsync(roleManager);

    // CREAR ADMINISTRADOR DEL SISTEMA
    await AdminSistemaSeeder.SeedAdminSistemaAsync(
        userManager,
        builder.Configuration);
}

// SWAGGER
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// AUTENTICACION Y AUTORIZACION
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
