using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Contexts;
using ECommerce.Infrastructure.Repository;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure
{
    public class UnitOfWork : IUnitOfWork,IDisposable
    {
        public Hashtable _repo { get; set; }
        private readonly ECommerceContext _dbcontect;

        public UnitOfWork(ECommerceContext dbcontect)
        {
            _dbcontect = dbcontect;
            _repo = new Hashtable();
        }

        public IGenericRepo<T> Repository<T>() where T : BaseEntity
        {
            // to not every time create same obj 
            var key = typeof(T).Name;
            if (!_repo.ContainsKey(key))
            {
                _repo.Add(key, new GenericRepo<T>(_dbcontect));
            }

            return (IGenericRepo<T>)_repo[key];
        }


        public int Complete()
        {
           return _dbcontect.SaveChanges(); //return number
        }

        public void Dispose()
        {
             _dbcontect.Dispose();

        }
    }
}
