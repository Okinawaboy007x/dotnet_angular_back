using Microsoft.AspNetCore.Mvc;
using ProductCode.Application.DTOs;
using ProductCode.Application.Interfaces;

namespace ProductCode.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductCodesController : ControllerBase
{
    private readonly IProductCodeService _service;

    public ProductCodesController(IProductCodeService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductCodeRequest request)
    {
        try
        {
            var result = await _service.AddAsync(request);
            return CreatedAtAction(nameof(GetAll), new { }, result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
