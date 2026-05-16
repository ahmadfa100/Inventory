using Inventory.Data;
using Inventory.DTOs;
using Inventory.Models;
using Microsoft.EntityFrameworkCore; // we will need it because we will use the ToListAsync() method to get all the products from the database
namespace Inventory.Services;

public class ProductService: IProductService
{
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ProductResponseDto> CreateAsync(CreateProductDto dto)
    {
        var product = new Product
        {
          Name = dto.Name,
            Price = dto.Price,
            Quantity = dto.Quantity,
            ReorderLevel = dto.ReorderLevel

        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return new ProductResponseDto // this return is for sending the created product back to the client, it can be used to show a success message to the user and also to show the created product in the UI
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Quantity = product.Quantity,
            ReorderLevel = product.ReorderLevel,
            IsLowStock = product.Quantity <= product.ReorderLevel
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            return false;
        }
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return true;
    }

    public Task<List<ProductResponseDto>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<ProductResponseDto?> GetByIdAsync(int id)
    {
        return await _context.Products
        .Where(p => p.Id == id)
        .Select(p=> new ProductResponseDto
        {
            Id =p.Id,
            Name = p.Name, 
            Price = p.Price,
            Quantity = p.Quantity,
            ReorderLevel = p.ReorderLevel,
            IsLowStock = p.Quantity <= p.ReorderLevel
        }).FirstOrDefaultAsync(); // FirstOrDefaultAsync() method will return the first product that matches the condition, if no product is found it will return null
    }

    public async Task<List<ProductResponseDto>> GetDtosAsync()
    {
        return await _context.Products
        .Select(p => new ProductResponseDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            Quantity = p.Quantity,
            ReorderLevel = p.ReorderLevel,
            IsLowStock = p.Quantity <= p.ReorderLevel
        }).ToListAsync();
        
    }

    public Task<List<ProductResponseDto>> SearchAsync(string name)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            return false;
        }

        product.Name = dto.Name;
        product.Price = dto.Price;
        product.Quantity = dto.Quantity;
        product.ReorderLevel = dto.ReorderLevel;

        await _context.SaveChangesAsync();
        return true;
    }
}