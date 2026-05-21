using DotNetEFCore.BLL.DTOs;
using DotNetEFCore.BLL.Interface;
using DotNetEFCore.DAL;
using DotNetEFCore.DAL.AppDbContextModels;

namespace DotNetEFCore.BLL.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public void AddProduct(ProductDTO productDto)
        {
            // change DTO data to real Model (Product) class
            var product = new Product
            {
                Name = productDto.Name,
                Price = productDto.Price,
                Quantity = productDto.Quantity
            };
            _productRepository.AddProduct(product);
        }

        public void DeleteProduct(String name)
        {
            var exitingProduct = _productRepository.GetAllProducts().FirstOrDefault(p => p.Name == name);
            if (exitingProduct is null)
            {
                Console.WriteLine($"Product with ID {name} not found.");
                return;
            }
            _productRepository.DeleteProduct(exitingProduct.Name);
        }

        public void GetAllProducts()
        {
            var products = _productRepository.GetAllProducts();
            var productsList = products.Select(p => new ProductDTO
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price, // Price က nullable ဖြစ်လို့ null ဖြစ်ရင် 0 ထားမယ်
                Quantity = p.Quantity  // Quantity က nullable ဖြစ်လို့ null ဖြစ်ရင် 0 ထားမယ်
            }).ToList();

            foreach (var item in productsList)
            {
                // ရလာတဲ့ DTO ထဲက Data တွေကို မျက်နှာပြင်မှာ ပြပါမယ်
                Console.WriteLine($"ID: {item.Id}");
                Console.WriteLine($"Name: {item.Name}");
                Console.WriteLine($"Price: ${item.Price}");
                Console.WriteLine($"Quantity: {item.Quantity}");
            }
        }

        public void UpdateProduct(ProductDTO productDto)
        {
            var exitingProduct = _productRepository.GetAllProducts().FirstOrDefault(p => p.Name == productDto.Name);
            if (exitingProduct is null)
            {
                Console.WriteLine($"Product with ID {productDto.Id} not found.");
                return;
            }
            exitingProduct.Name = productDto.Name;
            exitingProduct.Price = productDto.Price;
            exitingProduct.Quantity = productDto.Quantity;
            _productRepository.UpdateProduct(exitingProduct);
        }
    }
}