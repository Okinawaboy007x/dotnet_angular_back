using System.ComponentModel.DataAnnotations;

namespace ProductCode.Application.DTOs;

public class CreateProductCodeRequest
{
    [Required]
    public string Code { get; set; } = string.Empty;
}
