using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Repository
{
    public class TypeRepo : GenericRepo<Domain.Entities.Type>, ITypeRepo
    {
        private readonly ECommerceContext dbcontect;

        public TypeRepo(ECommerceContext dbcontect) : base(dbcontect)
        {
            this.dbcontect = dbcontect;
        }

        public IEnumerable<Product> GetAllProducts(int TypeId)
        {
            return dbcontect.Set<Product>().Include(p => p.Brand).Include(p => p.Type).Where(p => p.TypeId == TypeId)
                         .ToList();
        }
    }
}
