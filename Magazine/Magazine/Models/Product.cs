using System;

namespace Magazine.Core.Models
{
    public class Product //Модель товара в интернет магазине
    {
        public Guid Id { get; set; } //Уникальный идентификатор товара
        public string Name { get; set; } = string.Empty; //Название товара
        public string Definition { get; set; } = string.Empty; //Текстовое описание товара
        public decimal Price { get; set; } //Стоимость товара
        public string? Image { get; set; } //Путь к изображению товара
    }
}
