using HuellitasSPS.Application.Interfaces;
using HuellitasSPS.Infrastructure.Data;
using HuellitasSPS.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<HuellitasDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IEspecieRepository, EspecieRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
	app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

