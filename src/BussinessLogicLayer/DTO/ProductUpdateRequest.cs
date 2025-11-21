using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogicLayer.DTO
{
    public sealed record ProductUpdateRequest(Guid ProductId, string ProductName, CategoryOptions Category, double? UnitPrice, int? QuantityInStock)
    {
        public ProductUpdateRequest() : this(Guid.Empty,string.Empty, CategoryOptions.Electronics, null, null)
        {

        }
    }
}
