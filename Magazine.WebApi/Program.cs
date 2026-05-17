using Magazine.Core.Services;
using Magazine.WebApi.Data;
using Magazine.WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Добавляем строку подключения к SQLite
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=products.db";

// Регистрируем DataBase как Singleton
builder.Services.AddSingleton<DataBase>(sp => new DataBase(connectionString));

// Регистрируем сервис с внедрением зависимостей
builder.Services.AddSingleton<IProductService, ProductService>();

// Добавляем контроллеры
builder.Services.AddControllers();

// Настройка Swagger для документации API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Конфигурация HTTP-запросов
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();