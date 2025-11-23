

using BussinessLogicLayer.Abstract;
using BussinessLogicLayer.DTO;
using SharpGrip.FluentValidation.AutoValidation.Endpoints.Extensions;


namespace eCommerce.API
{
    
    public static class ProductApiEndpoints
    {
        public static IEndpointRouteBuilder MapProductAPIEndpoints(this IEndpointRouteBuilder app)
        {

            //GET /api/products
            app.MapGet("/api/products", async (IProductsService service) =>
            {
                IEnumerable<ProductResponse> products = await service.GetProducts();
                return Results.Ok(products);
            });

            //POST /api/products/bulk
            app.MapPost("/api/products/bulk", async (ProductEnumerableRequest productEnumerableRequest, IProductsService service) =>
            {
                IEnumerable<ProductResponse?> products = await service.GetProductsByCondition(p => productEnumerableRequest.ProductIds.Contains(p.ProductID));
                return Results.Ok(products);
            }).AddFluentValidationAutoValidation();

            //GET /api/products/search/product-id/{id}
            app.MapGet("/api/products/search/product-id/{id:guid}", async (Guid id, IProductsService service) =>
            {
                ProductResponse? product = await service.GetProductByCondition(p => p.ProductID == id);
                return product is not null ? Results.Ok(product) : Results.NotFound();
            });

            //Get /api/products/check-validity
            app.MapPost("/api/products/check-validity", async (ProductEnumerableRequest productValidationRequest, IProductsService service) =>
            {
                ProductValidationResponse validationResponse = await service.ValidateProductIds(productValidationRequest.ProductIds);
                return Results.Ok(validationResponse);
            }).AddFluentValidationAutoValidation();

            //DELETE /api/products/{id}
            app.MapDelete("/api/products/{id:guid}", async (Guid id, IProductsService service) =>
            {
                bool isDeleted = await service.DeleteProduct(id);
                return isDeleted ? Results.NoContent() : Results.NotFound();
            });

            //PUT /api/products
            app.MapPut("/api/products", async (ProductUpdateRequest productUpdateRequest, IProductsService service) =>
            {
                ProductResponse? updatedProduct = await service.UpdateProduct(productUpdateRequest);
                return updatedProduct is not null ? Results.Ok(updatedProduct) : Results.NotFound();
            }).AddFluentValidationAutoValidation();

            //POST /api/products
            app.MapPost("/api/products", async (ProductAddRequest productAddRequest, IProductsService service) =>
            {
                ProductResponse? newProduct = await service.AddProduct(productAddRequest);
                return newProduct is not null ? Results.Created($"/api/products/search/product-id/{newProduct.ProductId}", newProduct) : Results.BadRequest();
            }).AddFluentValidationAutoValidation();

            //GET /api/products/search/{Search String}
            app.MapGet("/api/products/search/{searchString}", async (string searchString, IProductsService service) =>
            {
                IEnumerable<ProductResponse?> products = await service.GetProductsByCondition(p => p.ProductName.Contains(searchString));
                return Results.Ok(products);
            });

            return app;
        }
    }
}
