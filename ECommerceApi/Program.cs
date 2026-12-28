using ECommerceApi.Data;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using ECommerceApi.DTOs;
using ECommerceApi.Mappings;
using ECommerceApi.Services;
using ECommerceApi.Services.Interfaces;
using ECommerceApi.Middleware;
using ECommerceApi.Services.Auth;
using ECommerceApi.Services.Interfaces.User;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;


//=======================================
// PUNTO DE ENTRADA DE LA API 
//=======================================

var builder = WebApplication.CreateBuilder(args);

// Add services to the container

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at 
builder.Services.AddEndpointsApiExplorer(); 
//
builder.Services.AddSwaggerGen();
//
builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection")));
//
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductoDto>();
//Mapping
builder.Services.AddAutoMapper(cfg => { },
    typeof(ProductoProfile));

//Servicios
builder.Services.AddScoped<IProductoservice, ProductoService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

}
).AddJwtBearer(options =>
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
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)
            )

    };
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();  
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
