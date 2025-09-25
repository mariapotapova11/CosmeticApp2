using System;

namespace CosmeticApp
{
    /// <summary>
    /// Представляет сущность "Косметический продукт"
    /// </summary>
    public class Cosmetic
    {
        /// <summary>
        /// Уникальный идентификатор продукта
        /// </summary>
        public int Id { get; set; }
        public string Name { get; set; }
        public Brand Brand { get; set; }
        public Category Category { get; set; }
        public decimal Price { get; set; }
        public int ExpiryInMonths { get; set; }

        public Cosmetic()
        {
            Name = string.Empty;
        }

        public Cosmetic(string name, Brand brand, Category category, decimal price, int expiryInMonths)
        {
            Name = name;
            Brand = brand;
            Category = category;
            Price = price;
            ExpiryInMonths = expiryInMonths;
        }

        public override string ToString()
        {
            return $"{Id}: {Name} ({Brand}) - {Category} | Цена: {Price:C} | Срок годности: {ExpiryInMonths} мес.";
        }
    }

    /// <summary>
    /// Перечисление популярных косметических брендов
    /// </summary>
    public enum Brand
    {
        Loreal,
        Maybelline,
        MAC,
        NARS,
        Fenty_Beauty,
        NYX,
        Revlon,
        Esteе_Lauder
    }

    /// <summary>
    /// Перечисление категорий косметики
    /// </summary>
    public enum Category
    {
        Помада,
        Тушь,
        Тональный_крем,
        Тени_для_век,
        Румяна,
        Хайлайтер,
        Консилер
    }
}