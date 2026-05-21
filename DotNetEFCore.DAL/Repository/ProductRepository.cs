using DotNetEFCore.DAL.AppDbContextModels;

namespace DotNetEFCore.DAL
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;
        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }
        public void AddProduct(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        public void DeleteProduct( string name)
        {
            var product = _context.Products.FirstOrDefault(p=> p.Name == name);
            if (product is null)
            {
                Console.WriteLine($"Product with ID {name} not found.");
                return;
            }
            _context.Products.Remove(product);
             _context.SaveChanges();
        }

        public List<Product> GetAllProducts()
        {
            return _context.Products.ToList();
        }

        public void UpdateProduct(Product product)
        {
            _context.Products.Update(product);
            _context.SaveChanges();
        }
    }
}