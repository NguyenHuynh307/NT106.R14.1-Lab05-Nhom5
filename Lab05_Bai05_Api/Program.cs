using Lab05_Bai05_Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<InMemoryDataStore>();

var app = builder.Build();

app.UseAuthorization();
app.MapControllers();
app.Run();
