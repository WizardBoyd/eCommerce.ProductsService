using BussinessLogicLayer.DTO;
using DataAccessLayer.Entities;
using System.Linq.Expressions;

namespace BussinessLogicLayer.Abstract
{
    public interface IProductsService
    {
        public Task<IEnumerable<ProductResponse>> GetProducts();
        public Task<ProductResponse?> AddProduct(ProductAddRequest productAddRequest);
        public Task<ProductResponse?> UpdateProduct(ProductUpdateRequest productUpdateRequest);
        public Task<bool> DeleteProduct(Guid productID);
        Task<IEnumerable<ProductResponse?>> GetProductsByCondition(Expression<Func<Product, bool>> conditionExpression);
        Task<ProductResponse?> GetProductByCondition(Expression<Func<Product, bool>> conditionExpression);

        public Task<ProductValidationResponse> ValidateProductIds(IEnumerable<Guid> productIds);
    }
}
