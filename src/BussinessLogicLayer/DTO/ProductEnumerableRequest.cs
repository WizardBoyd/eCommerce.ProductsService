
namespace BussinessLogicLayer.DTO
{
    public sealed record ProductEnumerableRequest(IEnumerable<Guid> ProductIds)
    {
        public ProductEnumerableRequest() : this(Enumerable.Empty<Guid>())
        {
        }
    }
}
