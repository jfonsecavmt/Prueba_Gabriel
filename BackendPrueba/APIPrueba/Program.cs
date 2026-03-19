using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Repositorio.DBContext;
using Repositorio.Contrato;
using Repositorio;
using Servicios.Contarto;
using Servicios;
using Servicios.Mapper;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSingleton<IMapper>(sp =>
{
    var config = new MapperConfiguration(cfg =>
    {
        cfg.AddProfile<AutoMapperProfile>();
    });
    return config.CreateMapper();
});
builder.Services.AddScoped<IPeliculaService, PeliculaService>();
builder.Services.AddScoped<ISalaService, SalaService>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<PruebaContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("PruebaConnection")));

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
