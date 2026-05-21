using DotNetEFCore.DAL.AppDbContextModels;

namespace DotNetEFCore.DAL
{
    public interface IProductRepository
    {
        List<Product> GetAllProducts();
        void AddProduct(Product product);
        void UpdateProduct(Product product);
        void DeleteProduct(String name);
    }
}