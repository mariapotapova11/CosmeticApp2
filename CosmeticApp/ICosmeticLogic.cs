using System.Collections.Generic;

namespace CosmeticApp
{
    /// <summary>
    /// Определяет бизнес-логику для работы с сущностью Cosmetic
    /// </summary>
    public interface ICosmeticLogic
    {
        void Create(Cosmetic cosmetic);
        void Delete(int id);
        Cosmetic Read(int id);
        void Update(Cosmetic cosmetic);
        IEnumerable<Cosmetic> GetAllCosmetics();
        IEnumerable<Cosmetic> GetCosmeticsByBrand(Brand brand);
        IEnumerable<Cosmetic> GetExpensiveCosmetics(decimal threshold);
    }
}