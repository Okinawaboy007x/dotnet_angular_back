namespace ProductCode.Domain.Entities;

public class ProductItem
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
