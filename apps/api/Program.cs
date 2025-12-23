using Cmap.DataAccess.Context;
using Cmap.IdentityLogic.Interfaces; // Add this
using Cmap.IdentityLogic.Services;   // Add this
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Add DbContext
builder.Services.AddDbContext<CmapDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Add Your Identity Service (Crucial for your logic to work!)
builder.Services.AddScoped<IIdentityService, IdentityService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // This will work after the 'dotnet add' command above

builder.Services.AddCors(options => {
    options.AddDefaultPolicy(policy => {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// 3. Configure the HTTP request pipeline.
// Move Swagger outside the 'if' block temporarily so you can always see it
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "CMAP API V1");
    c.RoutePrefix = "swagger"; // This ensures it's at http://localhost:PORT/swagger
});

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();
app.MapControllers();

// (You can keep or remove the WeatherForecast code below)
app.Run();