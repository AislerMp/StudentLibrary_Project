using Gestion.Controladores;
using Gestion.ControladoresRepositories;
using Gestion.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IEstudiante, EstudianteServicio>();
builder.Services.AddScoped<IEstudianteRepository, EstudianteRepository>();

builder.Services.AddScoped<ILibro, LibroServicio>();
builder.Services.AddScoped<ILibroRepository, LibroRepository>();

builder.Services.AddScoped<IPrestamo, PrestamoServicio>();
builder.Services.AddScoped<IPrestamoRepository, PrestamoRepository>();

builder.Services.AddScoped<ILibrosXPrestamo, LibrosXPrestamoServicio>();
builder.Services.AddScoped<ILibrosXPrestamoRepository, LibroxPrestamoRepository>();

//builder.Services.AddDbContext<MyDBContext>(options => 
//options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<MyDBContext>(options =>
  options.UseInMemoryDatabase("PersonasDB"));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
