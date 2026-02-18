using Magazine.Core.Services;
using Magazine.WebApi.Data;
using Magazine.WebApi.Services;
using Microsoft.EntityFrameworkCore;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

//Добавляем контекст базы данных
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite($"Data Source={Path.Combine(AppContext.BaseDirectory, "products.db")}")
);

builder.Services.AddScoped<IProductService, ProductService>(); //Регистируем сервисы

builder.Services.AddControllers(); //Добавляем контроллеры

//Настройка Swagger для документации API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app  = builder.Build();

//Инициализация базы данных
try
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
    Console.WriteLine("База данных успешно создана");  
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка инициализации базы данных: {ex.Message}");
}

//Конфигурация HTTP-запросов
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();