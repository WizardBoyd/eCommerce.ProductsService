

using DataAccessLayer.Entities;
using System.Linq.Expressions;

namespace DataAccessLayer.Abstract
{
    public interface IProductsRepository
    {
        public Task<IEnumerable<Product>> GetProducts();
        public Task<IEnumerable<Product>> GetProductsByCondition(Expression<Func<Product, bool>> conditionExpression);
        public Task<Product?> GetProductByCondition(Expression<Func<Product, bool>> conditionExpression);

        public Task<Product?> AddProduct(Product product);
        public Task<Product?> UpdateProduct(Product product);
        public Task<bool> DeleteProduct(Guid productID);
    }
}
