using Data;
using Api.Managers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<DataContext>();
builder.Services.AddScoped<UserManager>();

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Aplicacion", policy =>
        policy.WithOrigins("https://localhost:7182")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

app.UseAuthorization();
app.MapControllers();
app.UseCors("Aplicacion");

app.Run();
