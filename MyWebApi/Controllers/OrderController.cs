using Entity;
using Microsoft.AspNetCore.Mvc;
using Services;
using Entity.Models;
using MYDTO;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        IOrderService orderService;
        IMapper _mapper;
        ILogger<OrderController> _logger;

        public OrderController(IOrderService orderService, IMapper mapper,ILogger<OrderController> logger)
        {
            this.orderService = orderService;
            _mapper = mapper;
            _logger=logger;
        }
        // GET: api/<OrderController>
        // [HttpGet]
        // public IEnumerable<string> Get()
        // {
        //     return new string[] { "value1", "value2" };
        // }

        // // GET api/<OrderController>/5
        // [HttpGet("{id}")]
        // public string Get(int id)
        // {
        //     return "value";
        // }

        // POST api/<OrderController>
        [HttpPost]
        public async Task<ActionResult<OrderDTO>> Post([FromBody] OrderRequestDTO orderDto)
        {
            var order = _mapper.Map<Order>(orderDto);
            try
            {
                var createdOrder = await orderService.CreateOrder(order);
                return _mapper.Map<OrderDTO>(createdOrder);
            }
            catch(DbUpdateException)
            {
                return BadRequest("המשתמש או אחד המוצרים בהזמנה לא קיימים");
            }
        }

        // PUT api/<OrderController>/5
        // [HttpPut("{id}")]
        // public void Put(int id, [FromBody] string value)
        // {
        // }

        // // DELETE api/<OrderController>/5
        // [HttpDelete("{id}")]
        // public void Delete(int id)
        // {
        // }
    }
}
