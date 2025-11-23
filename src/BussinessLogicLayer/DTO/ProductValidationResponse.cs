using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogicLayer.DTO
{
    public record ProductValidationResponse(bool Success, IEnumerable<Guid> NotFoundProductIds, IEnumerable<Guid> FoundProductIds)
    {
        public ProductValidationResponse() : this(false, Enumerable.Empty<Guid>(), Enumerable.Empty<Guid>())
        {
        }
    }
}
