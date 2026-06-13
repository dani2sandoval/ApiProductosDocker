var builder = WebApplication.CreateBuilder(args);

// Esto permite que la API funcione en Docker y Render.
// Render usa la variable PORT.
// Si no existe PORT, usamos 8080 para Docker/local.
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

// Servicios
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Dejamos Swagger activo para poder probar fácil la API
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();