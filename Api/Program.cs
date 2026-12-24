using Data;
using Api.Managers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<DataContext>();
builder.Services.AddScoped<UserManager>();
builder.Services.AddScoped<ReclamationManager>();
builder.Services.AddScoped<AchievementManager>();

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Aplicacion", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

app.UseCors("Aplicacion");
app.UseAuthorization();
app.MapControllers();

app.Run();
