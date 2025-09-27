using AutoMapper;
using ECommerce.Apis.Dtos;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Apis.Controllers
{

    public class BrandController : BaseApiController
    {
        private readonly IBrandRepo _brandRepo;
        private readonly IMapper mapper;

        public BrandController(IBrandRepo brandRepo,IMapper mapper)
        {
            _brandRepo = brandRepo;
            this.mapper = mapper;
        }

        [HttpGet("Id")]
        public ActionResult<Brand> GetById(int id)
        {
            return Ok(_brandRepo.Get(id));
        }

        [HttpGet]
        public ActionResult<Brand> GetAllBrands()
        {
            return Ok(_brandRepo.GetAll());
        }

        [HttpGet("{brandId}/products")]
        public ActionResult<IEnumerable<ProductToReturnDtos>> GetAllProducts(int brandId)
        {
            var brand = _brandRepo.GetAllProducts(brandId);
            
            return Ok(mapper.Map<IEnumerable<Product>, IEnumerable<ProductToReturnDtos>>(brand));
        }
    }
}
