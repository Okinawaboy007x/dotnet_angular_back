namespace ProductCode.Application.DTOs;

public class ProductCodeDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
