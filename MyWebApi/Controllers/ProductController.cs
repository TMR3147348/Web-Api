
using Entity;
using Microsoft.AspNetCore.Mvc;
using Services;
using MyWebApi.Models;
using MYDTO;
using AutoMapper;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        IProductService productService;
        IMapper _mapper;
        public ProductController(IProductService productService, IMapper mapper)
        {
            this.productService = productService;
            _mapper = mapper;
        }
        // GET: api/<ProductController>
        [HttpGet]
        public async Task<(List<ProductDTO> Items, int TotalCount)> Get(int position, int skip, string? desc,
            int? minPrice, int? maxPrice, int?[] categoryIds)
        {
            var (items, totalCount) = await productService.GetProducts(position, skip, desc, minPrice, maxPrice, categoryIds);
            var dtoItems = _mapper.Map<List<ProductDTO>>(items);
            return (dtoItems, totalCount);
        }

        // GET api/<ProductController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<ProductController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<ProductController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ProductController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
