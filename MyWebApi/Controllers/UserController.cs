using Entity;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace MyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService userservice;

        public UserController(IUserService userService)
        {
            userservice = userService;
        }

        [HttpGet]
        public async Task<ActionResult<List<User>>> Get()
        {
            return Ok(await userservice.GetAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> Get(int id)
        {
            var user = await userservice.GetAsync(id);

            if (user == null)
                return NotFound($"המשתמש {id} לא נמצא");

            return Ok(user);
        }

        [HttpPost("Check")]
        public ActionResult<int> PostCheck([FromBody] string password)
        {
            return Ok(userservice.PostCheck(password));
        }

        [HttpPost("login")]
        public async Task<ActionResult<User>> PostLogin([FromBody] Login login)
        {
            var user = await userservice.PostLoginAsync(login);

            if (user == null)
                return Unauthorized("האימייל או הסיסמה אינם נכונים");

            return Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult<User>> Post([FromBody] User user)
        {
            var createdUser = await userservice.PostAsync(user);

            if (createdUser == null)
                return Conflict("כתובת האימייל כבר קיימת");

            return CreatedAtAction(nameof(Get), new { id = createdUser.id }, createdUser);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] User user)
        {
            var updated = await userservice.PutAsync(id, user);

            if (!updated)
                return NotFound($"המשתמש {id} לא נמצא או שכתובת האימייל כבר קיימת");

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await userservice.DeleteAsync(id);

            if (!deleted)
                return NotFound($"המשתמש {id} לא נמצא");

            return NoContent();
        }
    }
}