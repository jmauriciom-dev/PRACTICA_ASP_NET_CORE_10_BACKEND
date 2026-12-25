using ECommerceApi.Data;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using ECommerceApi.DTOs;
using ECommerceApi.Mappings;
using ECommerceApi.Services;
using ECommerceApi.Services.Interfaces;
using ECommerceApi.Middleware;
//=======================================
// PUNTO DE ENTRADA DE LA API 
//=======================================

var builder = WebApplication.CreateBuilder(args);

// Add services to the container

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at 
builder.Services.AddEndpointsApiExplorer(); 
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductoDto>();
builder.Services.AddAutoMapper(cfg => { },
    typeof(ProductoProfile));
builder.Services.AddScoped<IProductoservice, ProductoService>();
var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();  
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
