using DataAccessLayer.Abstract;
using DataAccessLayer.Context;
using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DataAccessLayer.Repositories
{
    public sealed class ProductsRepository : IProductsRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductsRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Product?> AddProduct(Product product)
        {
            _context.products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<bool> DeleteProduct(Guid productID)
        {
            Product? existingProduct = await _context.products.FirstOrDefaultAsync<Product>(x => x.ProductID == productID);
            if(existingProduct == null)
            {
                return false;
            }
            _context.products.Remove(existingProduct);
            int rowsAffected = await _context.SaveChangesAsync();
            if(rowsAffected > 0)
            {
                return true;
            }
            return false;
        }

        public async Task<Product?> GetProductByCondition(Expression<Func<Product, bool>> conditionExpression)
        {
            Product? existingProduct = await _context.products.FirstOrDefaultAsync<Product>(conditionExpression); 
            return existingProduct;
        }

        public async Task<IEnumerable<Product>> GetProducts()
        {
            return await _context.products.ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsByCondition(Expression<Func<Product, bool>> conditionExpression)
        {
            List<Product>? existingProduct = await _context.products.Where<Product>(conditionExpression).ToListAsync();
            return existingProduct;
        }

        public async Task<Product?> UpdateProduct(Product product)
        {
            Product? existingProduct = await _context.products.Where(x => x.ProductID == product.ProductID).FirstOrDefaultAsync();
            if (existingProduct is null)
            {
                return null;
            }
            existingProduct.ProductName = product.ProductName;
            existingProduct.Category = product.Category;
            existingProduct.UnitPrice = product.UnitPrice;
            existingProduct.QuantityInStock = product.QuantityInStock;
            await _context.SaveChangesAsync();
            return existingProduct;
        }
    }
}
