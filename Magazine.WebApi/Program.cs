using Magazine.Core.Services;
using Magazine.WebApi.Data;
using Magazine.WebApi.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// П.4: Строка подключения через IConfiguration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=products.db";

// П.1,2,7: Регистрация DbContext и привязка интерфейса к реализации
builder.Services.AddDbContext<ApplicationContext>(options => options.UseSqlite(connectionString));
builder.Services.AddScoped<IProductService, DataBaseProductService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// П.3: Создание БД при первом запуске (не пересоздаёт, если уже есть)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
    context.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();