using Inventory.DTOs;
using Inventory.Services;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Controllers;

[ApiController]
[Route("api/[controller]")]

public class ProductController : ControllerBase
{
    private readonly IProductService _productService;
    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductResponseDto>>> GetAll()
    {
        var product =  await _productService.GetAllAsync();
        return Ok(product);   
    }
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductResponseDto>> GetById(int id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product is null)
        {
            return NotFound();
        }
        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductResponseDto>>Create(CreateProductDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name)) // IsNullOrWhiteSpace is a method that checks if the string is null, empty or consists only of white-space characters, it is used here to validate the product name before creating a new product in the database
        {
            return BadRequest("Product name is required.");
        }
       
               if (dto.Price < 0)
        {
            return BadRequest("Price cannot be negative.");
        }

        if (dto.Quantity < 0)
        {
            return BadRequest("Quantity cannot be negative.");
        }

        var product = await _productService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new {id = product.Id}, product);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, UpdateProductDto dto)
    {
        var update = await _productService.UpdateAsync(id, dto);

        if (!update)
        {
            return NotFound();
        }
        return NoContent(); // NoContent is a status code that indicates that the request was successful but there is no content to return, it is used here to indicate that the product was updated successfully but there is no need to return the updated product in the response
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id)
    {
        var product = await _productService.DeleteAsync(id);
        if (!product)
        {
            return NotFound();
        }
        return NoContent();
    }
    
}