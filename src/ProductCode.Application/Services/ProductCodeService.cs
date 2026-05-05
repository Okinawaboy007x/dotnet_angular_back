using System.Text.RegularExpressions;
using ProductCode.Application.DTOs;
using ProductCode.Application.Interfaces;
using ProductCode.Domain.Entities;
using ProductCode.Domain.Interfaces;

namespace ProductCode.Application.Services;

public class ProductCodeService : IProductCodeService
{
    private static readonly Regex CodeFormatRegex =
        new(@"^[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}-[A-Z0-9]{5}$",
            RegexOptions.Compiled);

    private readonly IProductCodeRepository _repository;

    public ProductCodeService(IProductCodeRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ProductCodeDto>> GetAllAsync()
    {
        var items = await _repository.GetAllAsync();
        return items.Select(x => new ProductCodeDto
        {
            Id = x.Id,
            Code = x.Code,
            CreatedAt = x.CreatedAt
        });
    }

    public async Task<ProductCodeDto> AddAsync(CreateProductCodeRequest request)
    {
        var code = request.Code.Trim().ToUpper();

        if (!CodeFormatRegex.IsMatch(code))
            throw new ArgumentException("รูปแบบรหัสสินค้าไม่ถูกต้อง ต้องเป็น xxxxx-xxxxx-xxxxx-xxxxx-xxxxx-xxxxx (A-Z, 0-9 เท่านั้น)");

        if (await _repository.CodeExistsAsync(code))
            throw new InvalidOperationException("รหัสสินค้านี้มีอยู่แล้ว");

        var entity = new ProductItem
        {
            Code = code,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _repository.AddAsync(entity);

        return new ProductCodeDto
        {
            Id = created.Id,
            Code = created.Code,
            CreatedAt = created.CreatedAt
        };
    }

    public async Task DeleteAsync(int id)
    {
        if (!await _repository.ExistsAsync(id))
            throw new KeyNotFoundException($"ไม่พบรหัสสินค้า id: {id}");

        await _repository.DeleteAsync(id);
    }
}
