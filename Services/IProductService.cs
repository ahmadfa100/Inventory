using Inventory.DTOs;
namespace Inventory.Services;

public interface IProductService
{
    Task<List<ProductResponseDto>>GetAllAsync(); // this code is for getting all the products from the database and return it as a list of ProductResponseDto
    Task<ProductResponseDto?>GetByIdAsync(int id); // this code is for getting a product by its id from the database and return it as a ProductResponseDto, if the product is not found it will return null

    Task<ProductResponseDto>CreateAsync(CreateProductDto dto); // this code is for creating a new product in the database using the data from the CreateProductDto and return the created product as a ProductResponseDto

    Task<bool>UpdateAsync(int id, UpdateProductDto dto);
    Task<bool>DeleteAsync(int id);
    Task<List<ProductResponseDto>>SearchAsync(string name); // this code is for searching products by their name from the database and return it as a list of ProductResponseDto

}   