using Entity;
using Microsoft.AspNetCore.Mvc;
using Services;
using MYDTO;
using AutoMapper;   
using Entity.Models;

namespace MyWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        IUserService userservice;
        IMapper _mapper;
        ILogger<UserController> _logger;

        public UserController(IUserService userService, IMapper mapper,ILogger<UserController> logger)
        {
            userservice = userService;
            _mapper = mapper;
            _logger=logger;
        }

        [HttpGet]
        public async Task<ActionResult<List<UserResponseDTO>>> Get()
        {
            var users = await userservice.GetAsync();
            return Ok(_mapper.Map<List<UserResponseDTO>>(users));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserResponseDTO>> Get(int id)
        {
            var user = await userservice.GetAsync(id);

            if (user == null)
                return NotFound($"המשתמש {id} לא נמצא");

            return Ok(_mapper.Map<UserResponseDTO>(user));
        }

        [HttpPost("Check")]
        //The assignment asks all controller actions to be async and return Task: this one returns ActionResult<int> directly, so change the return type to Task<ActionResult<int>>
        public ActionResult<int> PostCheck([FromBody] string password)
        {
            return Ok(userservice.PostCheck(password));
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserResponseDTO>> PostLogin([FromBody] LoginUserRequestDTO loginDto)
        {
            var login = _mapper.Map<Login>(loginDto);
            var user = await userservice.PostLoginAsync(login);

            if (user == null)
                return Unauthorized("האימייל או הסיסמה אינם נכונים");

            return Ok(_mapper.Map<UserResponseDTO>(user));
        }

        [HttpPost]
        public async Task<ActionResult<UserResponseDTO>> Post([FromBody] UserRequestDTO userDto)
        {
            if (!userservice.IsPasswordStrong(userDto.Password))
                return BadRequest("הסיסמה חלשה מדי");
            var user = _mapper.Map<User>(userDto);
            var createdUser = await userservice.PostAsync(user);

            if (createdUser == null)
                return Conflict("כתובת האימייל כבר קיימת");

            return CreatedAtAction(nameof(Get), new { id = createdUser.Id }, _mapper.Map<UserResponseDTO>(createdUser));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] UserUpdateRequestDTO userDto)
        {
            if (userDto.Password != null && !userservice.IsPasswordStrong(userDto.Password))
                return BadRequest("הסיסמה חלשה מדי");
            var user = _mapper.Map<User>(userDto);
            var updated = await userservice.PutAsync(id, user);

            if (updated == null)
                return NotFound($"המשתמש {id} לא נמצא");

            if (updated == false)
                return Conflict("כתובת האימייל כבר קיימת");

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            
            if (await userservice.UserHasOrdersAsync(id))
                  return Conflict($"לא ניתן למחוק את המשתמש {id} כי יש לו הזמנות");
            var deleted = await userservice.DeleteAsync(id);

            if (!deleted)
                return NotFound($"המשתמש {id} לא נמצא");

            return NoContent();
        }
    }
}