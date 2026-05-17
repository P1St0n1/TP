using System;
using System.Threading.Tasks;
using Magazine.Core.Models;

namespace Magazine.Core.Services
{
    public interface IProductService //Интерфейс сервиса для работы с товарами
    {
        Task<Product> AddAsync(Product product); //Добавляет новый товар в базу данных
        Task<Product> RemoveAsync(Guid ID); //Удаляет товар из базы данных
        Task<Product> EditAsync(Product product); //Изменяет существующий товар
        Task<Product?> SearchAsync(Guid? id = null, string? name = null); //Ищет товар по параметрам
    }
}
