using Microsoft.AspNetCore.Mvc;

namespace StatelessDemo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        [HttpPost("login/{user}")]
        public IActionResult Login(string user)
        {
            UserStateStore.Data[user] = "LOGGED_IN";

            return Ok(new
            {
                Server = Environment.ProcessId,
                Message = $"{user} logged in"
            });
        }

        [HttpGet("check/{user}")]
        public IActionResult Check(string user)
        {
            var exists = UserStateStore.Data.ContainsKey(user);

            return Ok(new
            {
                Server = Environment.ProcessId,
                Exists = exists
            });
        }
    }
}
