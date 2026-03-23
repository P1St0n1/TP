using Magazine.Core.Services;
using Magazine.WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Регистрируем сервис с внедрением зависимостей
// Используем AddSingleton - объект создаётся один раз и используется во всём приложении
builder.Services.AddSingleton<IProductService, ProductService>();

// Добавляем контроллеры
builder.Services.AddControllers();

// Настройка Swagger для документации API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Инициализация сервиса продуктов
using (var scope = app.Services.CreateScope())
{
    var productService = scope.ServiceProvider.GetRequiredService<IProductService>();
    Console.WriteLine("Сервис продуктов инициализирован!");
}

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