namespace Inventory.DTOs;

public class CreateProductDto
{
    public string Name {get; set;} = string.Empty;
    public decimal Price { get; set; }

    public int Quantity { get; set; }

    public int ReorderLevel { get; set; }
    
}

public class UpdateProductDto
{
    public string Name {get; set;}
    public decimal Price {get; set;}
    public int Quantity { get; set; }
    public int ReorderLevel { get; set; }
}

public class ProductResponseDto // this class is for sending data back to the client, it can be used for both get and post requests
{
    public int Id{get; set;}
    public string Name {get; set;} = string.Empty;
    public decimal Price {get; set;}
    public int Quantity { get; set; }
    public int ReorderLevel { get; set; }
    public bool IsLowStock { get; set; } // this property will return true if the quantity is less than or equal to the reorder level, it can be used to show a warning message to the user
}