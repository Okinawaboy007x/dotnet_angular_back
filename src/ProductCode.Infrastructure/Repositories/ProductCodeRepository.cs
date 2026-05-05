using Microsoft.EntityFrameworkCore;
using ProductCode.Domain.Entities;
using ProductCode.Domain.Interfaces;
using ProductCode.Infrastructure.Data;

namespace ProductCode.Infrastructure.Repositories;

public class ProductCodeRepository : IProductCodeRepository
{
    private readonly AppDbContext _context;

    public ProductCodeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProductItem>> GetAllAsync()
        => await _context.ProductCodes.OrderBy(x => x.Id).ToListAsync();

    public async Task<ProductItem?> GetByCodeAsync(string code)
        => await _context.ProductCodes.FirstOrDefaultAsync(x => x.Code == code);

    public async Task<ProductItem> AddAsync(ProductItem productItem)
    {
        _context.ProductCodes.Add(productItem);
        await _context.SaveChangesAsync();
        return productItem;
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _context.ProductCodes.FindAsync(id);
        if (entity is not null)
        {
            _context.ProductCodes.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id)
        => await _context.ProductCodes.AnyAsync(x => x.Id == id);

    public async Task<bool> CodeExistsAsync(string code)
        => await _context.ProductCodes.AnyAsync(x => x.Code == code);
}
