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
    public class CategoryController : ControllerBase
    {
        ICategoryService categoryservice;
        IMapper _mapper;
        ILogger<CategoryController> _logger;
        public CategoryController(ICategoryService categoryService, IMapper mapper ,ILogger<CategoryController> logger)
        {
            categoryservice = categoryService;
            _mapper = mapper;
            _logger=logger;
        }
        // GET: api/<CategoryController>
        [HttpGet]
        public async Task<List<CategoryDTO>> Get()
        {
            var categories = await categoryservice.GetCategories();

            return _mapper.Map<List<CategoryDTO>>(categories);
        }

        // GET api/<CategoryController>/5
        // [HttpGet("{id}")]
        // public string Get(int id)
        // {
        //     return "value";
        // }

        // // POST api/<CategoryController>
        // [HttpPost]
        // public void Post([FromBody] string value)
        // {
        // }

        // // PUT api/<CategoryController>/5
        // [HttpPut("{id}")]
        // public void Put(int id, [FromBody] string value)
        // {
        // }

        // // DELETE api/<CategoryController>/5
        // [HttpDelete("{id}")]
        // public void Delete(int id)
        // {
        // }
    }
}
