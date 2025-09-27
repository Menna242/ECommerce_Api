using ECommerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Domain.Contracts
{
    public interface IBrandRepo : IGenericRepo<Brand> 
    {
        public IEnumerable<Product> GetAllProducts(int BrandId);


    }
}
