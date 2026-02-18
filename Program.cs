
using MiApiCrud;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddSingleton<IProductoService, ProductoService>();
builder.Services.AddControllers();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // 3. Genera el JSON en /openapi/v1.json
    app.MapScalarApiReference(); // 4. Mapea la interfaz en /scalar/v1
}


app.MapControllers();
app.Run();