using System;
using System.Collections.Generic;
using System.Linq;

namespace CosmeticApp
{
    /// <summary>
    /// Реализует бизнес-логику для управления косметическими продуктами
    /// </summary>
    public class CosmeticLogic : ICosmeticLogic
    {
        private readonly List<Cosmetic> _cosmetics;
        private int _nextId = 1;

        public CosmeticLogic()
        {
            _cosmetics = new List<Cosmetic>();
        }

        public void Create(Cosmetic cosmetic)
        {
            if (cosmetic == null)
                throw new ArgumentNullException(nameof(cosmetic), "Продукт не может быть null.");

            cosmetic.Id = _nextId++;
            _cosmetics.Add(cosmetic);
        }

        public void Delete(int id)
        {
            var cosmeticToRemove = _cosmetics.FirstOrDefault(c => c.Id == id);
            if (cosmeticToRemove == null)
                throw new ArgumentException($"Продукт с ID {id} не найден.");

            _cosmetics.Remove(cosmeticToRemove);
        }

        public Cosmetic Read(int id)
        {
            var cosmetic = _cosmetics.FirstOrDefault(c => c.Id == id);
            if (cosmetic == null)
                throw new ArgumentException($"Продукт с ID {id} не найден.");

            return cosmetic;
        }

        public void Update(Cosmetic cosmetic)
        {
            if (cosmetic == null)
                throw new ArgumentNullException(nameof(cosmetic), "Продукт не может быть null.");

            var existingCosmetic = _cosmetics.FirstOrDefault(c => c.Id == cosmetic.Id);
            if (existingCosmetic == null)
                throw new ArgumentException($"Продукт с ID {cosmetic.Id} не найден.");

            existingCosmetic.Name = cosmetic.Name;
            existingCosmetic.Brand = cosmetic.Brand;
            existingCosmetic.Category = cosmetic.Category;
            existingCosmetic.Price = cosmetic.Price;
            existingCosmetic.ExpiryInMonths = cosmetic.ExpiryInMonths;
        }

        public IEnumerable<Cosmetic> GetAllCosmetics()
        {
            return _cosmetics;
        }

        public IEnumerable<Cosmetic> GetCosmeticsByBrand(Brand brand)
        {
            return _cosmetics.Where(c => c.Brand == brand).ToList();
        }

        public IEnumerable<Cosmetic> GetExpensiveCosmetics(decimal threshold)
        {
            return _cosmetics.Where(c => c.Price > threshold).OrderByDescending(c => c.Price).ToList();
        }
    }
}