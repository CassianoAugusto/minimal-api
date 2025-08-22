using System.Collections.Specialized;
using MinimalAPi.DTOs;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapPost("/login", (LoginDTO loginDTO) =>
{

    if (loginDTO.Email == "Adm@teste.com" && loginDTO.Senha == "12345")
    {
        return Results.Ok("Login com sucesso");

    }
    else
        return Results.Unauthorized();
});

app.Run();

