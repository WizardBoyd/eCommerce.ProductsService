

using AutoMapper;
using BussinessLogicLayer.Abstract;
using BussinessLogicLayer.DTO;
using DataAccessLayer.Abstract;
using DataAccessLayer.Entities;
using FluentValidation;
using FluentValidation.Results;
using System.Linq.Expressions;

namespace BussinessLogicLayer.Services
{
    internal sealed class ProductsService : IProductsService
    {
        private readonly IProductsRepository _repository;
        private readonly IValidator<ProductAddRequest> _addValidator;
        private readonly IValidator<ProductUpdateRequest> _updateValidator;
        private readonly IMapper _mapper;
        public ProductsService(IProductsRepository repository,IMapper mapper, IValidator<ProductAddRequest> addValidator, IValidator<ProductUpdateRequest> updateValidator)
        {
            _repository = repository;
            _addValidator = addValidator;
            _updateValidator = updateValidator;
            _mapper = mapper;
        }

        public async Task<ProductResponse?> AddProduct(ProductAddRequest productAddRequest)
        {
            if(productAddRequest == null)
                throw new ArgumentNullException(nameof(productAddRequest));

            //validate the request
            ValidationResult validationResult = await _addValidator.ValidateAsync(productAddRequest);

            if(validationResult.IsValid == false)
            {
                string error = string.Join(", ", validationResult.Errors.Select(x => x.ErrorMessage));
                throw new ArgumentException(error);
            }

            Product productEntity = _mapper.Map<Product>(productAddRequest);
            Product? addedProduct = await _repository.AddProduct(productEntity);
            if(addedProduct == null)
                return null;
            ProductResponse productResponse = _mapper.Map<ProductResponse>(addedProduct);
            return productResponse;
        }

        public async Task<bool> DeleteProduct(Guid productID)
        {
            if(productID == Guid.Empty)
                throw new ArgumentException("Product ID cannot be empty", nameof(productID));
            return await _repository.DeleteProduct(productID);
        }

        public async Task<ProductResponse?> GetProductByCondition(Expression<Func<Product, bool>> conditionExpression)
        {
            if(conditionExpression == null)
                throw new ArgumentNullException(nameof(conditionExpression));

            Product? existingProduct = await _repository.GetProductByCondition(conditionExpression);
            if(existingProduct == null)
                return null;
            ProductResponse productResponse = _mapper.Map<ProductResponse>(existingProduct);
            return productResponse;
        }

        public async Task<IEnumerable<ProductResponse>> GetProducts()
        {
            return await _repository.GetProducts()
                .ContinueWith(task => _mapper.Map<IEnumerable<ProductResponse>>(task.Result));
        }

        public async Task<IEnumerable<ProductResponse?>> GetProductsByCondition(Expression<Func<Product, bool>> conditionExpression)
        {
            if(conditionExpression == null)
                throw new ArgumentNullException(nameof(conditionExpression));

            IEnumerable<Product> products = await _repository.GetProductsByCondition(conditionExpression);
            return _mapper.Map<IEnumerable<ProductResponse?>>(products);
        }

        public async Task<ProductResponse?> UpdateProduct(ProductUpdateRequest productUpdateRequest)
        {
            if (productUpdateRequest == null)
                throw new ArgumentNullException(nameof(productUpdateRequest));

            //validate the request
            ValidationResult validationResult = await _updateValidator.ValidateAsync(productUpdateRequest);

            if (validationResult.IsValid == false)
            {
                string error = string.Join(", ", validationResult.Errors.Select(x => x.ErrorMessage));
                throw new ArgumentException(error);
            }

            Product productEntity = _mapper.Map<Product>(productUpdateRequest);
            Product? updatedProduct = await _repository.UpdateProduct(productEntity);
            if (updatedProduct == null)
                return null;
            ProductResponse productResponse = _mapper.Map<ProductResponse>(updatedProduct);
            return productResponse;
        }

        public async Task<ProductValidationResponse> ValidateProductIds(IEnumerable<Guid> productIds)
        {
            Expression<Func<Product, bool>> conditionExpression = product => productIds.Contains(product.ProductID);

            IEnumerable<Product> products = await _repository.GetProductsByCondition(conditionExpression);
            HashSet<Guid> existingProductIds = products.Select(p => p.ProductID).ToHashSet();
            IEnumerable<Guid> invalidProductIds = productIds.Where(id => !existingProductIds.Contains(id));
            return new ProductValidationResponse
            {
                Success = !invalidProductIds.Any(),
                NotFoundProductIds = invalidProductIds,
                FoundProductIds = existingProductIds
            };
        }
    }
}
