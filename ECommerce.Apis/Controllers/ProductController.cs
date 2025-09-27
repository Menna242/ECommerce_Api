using AutoMapper;
using ECommerce.Apis.Dtos;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Apis.Controllers
{

    public class ProductController : BaseApiController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        /*
Why can't I make an IProductRepo instead of an IGenericRepo? 
Because I told the CLR that when you get an IGenericRepo, turn it into a GenericRepo,
not an IProductRepo.*/



        // ask clr  for create obj from generic repo   but  in the program I determine the scope through the service
        public ProductController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet("Id")]
        public ActionResult<ProductToReturnDtos> GetById(int id) 
        {
            var productRepo = _unitOfWork.Repository<Product>();
            var product = productRepo.Get(id);
            return Ok(_mapper.Map<Product, ProductToReturnDtos>(product));
        }

        [HttpGet]
        public ActionResult<ProductToReturnDtos> GetAllProducts()
        {
            var productRepo=_unitOfWork.Repository<Product>();
            var product = productRepo.GetAll();
            return Ok(_mapper.Map<IEnumerable<Product>, IEnumerable<ProductToReturnDtos>>(product));

        }



    }
}
