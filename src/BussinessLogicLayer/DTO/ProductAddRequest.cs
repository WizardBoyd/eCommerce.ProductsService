using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BussinessLogicLayer.DTO
{
    public sealed record ProductAddRequest(string ProductName, CategoryOptions Category, double? UnitPrice, int? QuantityInStock)
    {
        public ProductAddRequest() : this(string.Empty, CategoryOptions.Electronics, null, null)
        {
            
        }
    }
}
