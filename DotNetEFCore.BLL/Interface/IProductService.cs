using DotNetEFCore.BLL.DTOs;
using DotNetEFCore.DAL.AppDbContextModels;

namespace DotNetEFCore.BLL.Interface
{
    public interface IProductService
    {
        void GetAllProducts();
        void AddProduct(ProductDTO product);
        void UpdateProduct(ProductDTO product);
        void DeleteProduct(String name);
    }
}