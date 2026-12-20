
using Entity;
using Microsoft.AspNetCore.Mvc;
using Services;
using Entity.Models;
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
        ILogger<ProductController> _logger;
        public ProductController(IProductService productService, IMapper mapper,ILogger<ProductController> logger)
        {
            this.productService = productService;
            _mapper = mapper;
            _logger=logger;
        }
        // GET: api/<ProductController>
        [HttpGet]
        public async Task<ActionResult<ProductPageResponseDTO>> Get(
        [FromQuery] int position = 1, [FromQuery] int skip = 10, [FromQuery] string? desc = null,
        [FromQuery] int? minPrice = null, [FromQuery] int? maxPrice = null, [FromQuery] int?[]? categoryIds = null)
{
        if (position < 1) position = 1;
        if (skip < 1) skip = 10;
        if (minPrice > maxPrice)
            (minPrice, maxPrice) = (maxPrice, minPrice);

        var (items, totalCount) = await productService.GetProducts(position, skip, desc, minPrice, maxPrice, categoryIds ?? []);
        var dtoItems = _mapper.Map<List<ProductDTO>>(items);
        return Ok(new ProductPageResponseDTO(dtoItems, totalCount));
}

        // GET api/<ProductController>/5
        // [HttpGet("{id}")]
        // public string Get(int id)
        // {
        //     return "value";
        // }

        // // POST api/<ProductController>
        // [HttpPost]
        // public void Post([FromBody] string value)
        // {
        // }

        // // PUT api/<ProductController>/5
        // [HttpPut("{id}")]
        // public void Put(int id, [FromBody] string value)
        // {
        // }

        // // DELETE api/<ProductController>/5
        // [HttpDelete("{id}")]
        // public void Delete(int id)
        // {
        // }
    }
}
