
using DotNetEFCore.BLL.DTOs;
using DotNetEFCore.BLL.Interface;
using DotNetEFCore.BLL.Services;
using DotNetEFCore.DAL;
using DotNetEFCore.DAL.AppDbContextModels;
using Microsoft.VisualBasic;

class Program
{

    static void Main(string[] args)
    {

        using var context = new AppDbContext();
        IProductRepository productRepo = new ProductRepository(context);
        IProductService productService = new ProductService(productRepo);

        Console.WriteLine("\n--- Product List ---");
        productService.GetAllProducts();
        Console.WriteLine("--------------------------------------");

        Console.WriteLine("\n--- Adding a new product ---");
        productService.AddProduct(new ProductDTO
        {
            Name = "MacBook Pro",
            Price = 619.99m,
            Quantity = 50
        });
        System.Console.WriteLine("New product added successfully!");
        productService.GetAllProducts();
        Console.WriteLine("--------------------------------------");

        Console.WriteLine("\n--- Updating the product ---");
        productService.UpdateProduct(new ProductDTO
        {
            Name = "MacBook Pro",
            Price = 999.99m,
            Quantity = 100
        });
        System.Console.WriteLine("Product Updated successfully!");
        productService.GetAllProducts();
        Console.WriteLine("--------------------------------------");

        Console.WriteLine("\n--- Deleting the product ---");
        productService.DeleteProduct("MacBook Pro");
        System.Console.WriteLine("Product Deleted successfully!");
        Console.WriteLine("--------------------------------------");

        Console.WriteLine("\n---Final Result Product List ---");
        productService.GetAllProducts();
    }
}