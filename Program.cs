using Microsoft.EntityFrameworkCore;
using TodoCrud.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(
          builder =>
          {
              builder.WithOrigins("*").WithHeaders("*")
              .AllowAnyOrigin()
                     .AllowAnyHeader()
                     .AllowAnyMethod();
          });

    options.AddPolicy("AllowAllHeaders",
          builder =>
          {
              builder.AllowAnyOrigin()
                     .AllowAnyHeader()
                     .AllowAnyMethod();
          });
});
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddEndpointsApiExplorer();


var app = builder.Build();



app.UseHttpsRedirection();

app.UseAuthorization();
app.UseCors("AllowAllHeaders");
app.MapControllers();

app.Run();
