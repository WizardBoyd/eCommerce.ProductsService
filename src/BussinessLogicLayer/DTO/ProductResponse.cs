

namespace BussinessLogicLayer.DTO
{
    public sealed record ProductResponse(Guid ProductId, string ProductName, CategoryOptions Category, double? UnitPrice, int? QuantityInStock)
    {
        public ProductResponse() : this(Guid.Empty, string.Empty, CategoryOptions.Electronics, null, null)
        {
        }
    }
}
