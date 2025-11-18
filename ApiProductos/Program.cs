var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registrar un HttpClient tipado para IProductosService/ProductosService
builder.Services.AddHttpClient<ApiProductos.Services.IProductosService, ApiProductos.Services.ProductosService>(client =>
{
    // BaseAddress apuntando a la ruta base de la API mock
    client.BaseAddress = new Uri("https://68659a435b5d8d033981a951.mockapi.io/api/practica/");
});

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
