using ProductCode.Application.DTOs;

namespace ProductCode.Application.Interfaces;

public interface IProductCodeService
{
    Task<IEnumerable<ProductCodeDto>> GetAllAsync();
    Task<ProductCodeDto> AddAsync(CreateProductCodeRequest request);
    Task DeleteAsync(int id);
}
