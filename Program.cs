using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using VeiculosAPI.Models;
using VeiculosAPI.Repositories;
using VeiculosAPI.Services;
using VeiculosAPI.DTOs;

var builder = WebApplication.CreateBuilder(args);

var key = "MinhaChaveSuperSecreta123!";
builder.Services.AddSingleton(new AuthService(key));
builder.Services.AddSingleton<IVeiculoRepository, VeiculoRepository>();


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(key))
        };
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();


var usuarios = new List<Usuario>
{
    new() { Username = "admin", Password = "1234", Role = "Admin" },
    new() { Username = "user", Password = "1234", Role = "User" }
};


app.MapPost("/login", (LoginDTO login, AuthService auth) =>
{
    var user = usuarios.FirstOrDefault(u => u.Username == login.Username && u.Password == login.Password);
    if (user == null) return Results.Unauthorized();
    var token = auth.GenerateToken(user);
    return Results.Ok(new { Token = token });
});


app.MapGet("/veiculos", (IVeiculoRepository repo) => repo.GetAll())
    .RequireAuthorization();

app.MapGet("/veiculos/{id:int}", (int id, IVeiculoRepository repo) =>
{
    var veiculo = repo.GetById(id);
    return veiculo is not null ? Results.Ok(veiculo) : Results.NotFound();
}).RequireAuthorization();

app.MapPost("/veiculos", (VeiculoDTO dto, IVeiculoRepository repo) =>
{
    var veiculo = new Veiculo
    {
        Marca = dto.Marca,
        Modelo = dto.Modelo,
        Ano = dto.Ano,
        Placa = dto.Placa
    };
    repo.Add(veiculo);
    return Results.Created($"/veiculos/{veiculo.Id}", veiculo);
}).RequireAuthorization(policy => policy.RequireRole("Admin"));

app.MapDelete("/veiculos/{id:int}", (int id, IVeiculoRepository repo) =>
{
    repo.Delete(id);
    return Results.NoContent();
}).RequireAuthorization(policy => policy.RequireRole("Admin"));

app.Run();
