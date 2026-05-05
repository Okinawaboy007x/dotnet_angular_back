using ProductCode.Domain.Entities;

namespace ProductCode.Domain.Interfaces;

public interface IProductCodeRepository
{
    Task<IEnumerable<ProductItem>> GetAllAsync();
    Task<ProductItem?> GetByCodeAsync(string code);
    Task<ProductItem> AddAsync(ProductItem productItem);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> CodeExistsAsync(string code);
}
