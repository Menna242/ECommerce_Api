using AutoMapper;
using ECommerce.Apis.Dtos;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Apis.Controllers
{

    public class TypeController : BaseApiController
    {
        private readonly ITypeRepo _TypeRepo;
        private readonly IMapper mapper;

        public TypeController(ITypeRepo TypeRepo, IMapper mapper)
        {
            _TypeRepo = TypeRepo;
            this.mapper = mapper;
        }

        [HttpGet("Id")]
        public ActionResult<Domain.Entities.Type> GetById(int id)
        {
            return Ok(_TypeRepo.Get(id));
        }

        [HttpGet]
        public ActionResult<Domain.Entities.Type> GetAllTypes()
        {
            return Ok(_TypeRepo.GetAll());
        }



        [HttpGet("{TypeId}/products")]
        public ActionResult<IEnumerable<Product>> GetAllProducts(int TypeId)
        {
            var type = _TypeRepo.GetAllProducts(TypeId);

            return Ok(mapper.Map<IEnumerable<Product>, IEnumerable<ProductToReturnDtos>>(type));

        }
    }
}
