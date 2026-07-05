using Microsoft.AspNetCore.Mvc;
using HospitalBooking.Models;
using HospitalBooking.Services;

namespace HospitalBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("/api/login")]
        public IActionResult Login([FromBody] LoginRequest req)
        {
            var user = _authService.Login(req.Username, req.Password);
            if (user != null)
            {
                return Ok(new { success = true, role = user.Role, username = user.Username, fullName = user.FullName, phone = user.Phone, age = user.Age });
            }
            return BadRequest(new { success = false, message = "Sai tên đăng nhập hoặc mật khẩu" });
        }

        [HttpPost("/api/register")]
        public IActionResult Register([FromBody] RegisterRequest req)
        {
            var success = _authService.RegisterUser(req);
            if (success)
            {
                return Ok(new { success = true, message = "Đăng ký thành công!" });
            }
            return BadRequest(new { success = false, message = "Tên đăng nhập đã tồn tại!" });
        }
    }
}
