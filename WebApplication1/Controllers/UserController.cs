using Microsoft.AspNetCore.Mvc;
using WebApplication1.models;
using WebApplication1.Service;



namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserService _service;
        public UserController(UserService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var users =  await _service.GetUsers();

            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetId(int id)
        {
            var user = await _service.GetUserID(id);
            if (user is null) return NotFound(); 

            return Ok(user); 
        }

        [HttpPost]
        public async Task<IActionResult> Post(User user)
        {
            var createdUser = await _service.AddUser(user);
            return StatusCode(201, createdUser); 
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, User user)
        {
            var updatedUser = await _service.PutUser(id, user);
            if (updatedUser is null) return NotFound(); 

            return Ok(updatedUser); 
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deletedUser = await _service.DeleteUser(id);
            if (deletedUser is null) return NotFound(); 

            return NoContent(); 
        }


    }
}
