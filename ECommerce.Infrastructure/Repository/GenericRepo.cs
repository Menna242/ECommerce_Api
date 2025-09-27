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
    public class GenericRepo<T> : IGenericRepo<T> where T : BaseEntity
    {
        private readonly ECommerceContext _dbcontect;

        public GenericRepo(ECommerceContext dbcontect)
        {
            _dbcontect = dbcontect;
        }

        public T Get(int Id)
        {
            if (typeof(T) == typeof(Product))
            {
                return _dbcontect.Set<Product>().Include(p => p.Brand).Include(p => p.Type).FirstOrDefault(p => p.Id == Id) as T;
            }
            return _dbcontect.Set<T>().Find(Id);
        }

        public IEnumerable<T> GetAll()
        {
            if (typeof(T) == typeof(Product))
            {
                return (IEnumerable<T>)_dbcontect.Set<Product>().Include(p => p.Brand).Include(p => p.Type).ToList();
            }
            return _dbcontect.Set<T>().ToList();
        }

        public void Add(T item)
        {
            _dbcontect.Set<T>().Add(item);
            _dbcontect.SaveChanges();

        }

        public void Delete(T item)
        {
            _dbcontect.Set<T>().Remove(item);
            _dbcontect.SaveChanges();
        }



        public void Update(T item)
        {
            _dbcontect.Set<T>().Update(item);
            _dbcontect.SaveChanges();

        }
    }
}


