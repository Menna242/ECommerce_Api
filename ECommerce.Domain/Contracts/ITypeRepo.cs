using ECommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Contracts
{
    public interface ITypeRepo : IGenericRepo<Domain.Entities.Type>
    {
        public IEnumerable<Product> GetAllProducts(int TypeId);

    }
}
