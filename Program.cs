using ClienteApi.Model;
using ClienteApi.Data;
using ClienteApi.Repositories;
using ClienteApi.Services;

WebApplicationBuilder builder =
WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<ConexaoBanco>();
builder.Services.AddScoped<ClienteRepository>();
builder.Services.AddScoped<ClienteService>();

await using WebApplication app = builder.Build();

app.MapControllers();

await app.StartAsync();


Console.WriteLine();
Console.WriteLine("Listar clientes: http://localhost:5128/api/clientes");
Console.WriteLine("http://localhost:5128/api/conexao/testar");


await app.WaitForShutdownAsync();