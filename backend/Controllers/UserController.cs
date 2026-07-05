using Microsoft.AspNetCore.Mvc;
using HospitalBooking.Models;
using System.Linq;

namespace HospitalBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        [HttpGet("/api/users/{username}")]
        public IActionResult GetProfile(string username)
        {
            var user = DataManager.Data.Users.FirstOrDefault(u => u.Username == username);
            if (user != null)
            {
                return Ok(new {
                    success = true,
                    username = user.Username,
                    fullName = user.FullName,
                    phone = user.Phone,
                    age = user.Age,
                    role = user.Role
                });
            }
            return NotFound(new { success = false, message = "Người dùng không tồn tại" });
        }
        public class UpdateProfileRequest
        {
            public string Phone { get; set; }
            public int? Age { get; set; }
        }

        [HttpPut("/api/users/{username}")]
        public IActionResult UpdateProfile(string username, [FromBody] UpdateProfileRequest req)
        {
            var user = DataManager.Data.Users.FirstOrDefault(u => u.Username == username);
            if (user != null)
            {
                user.Phone = req.Phone;
                if (req.Age.HasValue) user.Age = req.Age.Value;
                DataManager.SaveData();
                return Ok(new { success = true, message = "Cập nhật hồ sơ thành công" });
            }
            return NotFound(new { success = false, message = "Người dùng không tồn tại" });
        }

        public class ChangePasswordRequest
        {
            public string OldPassword { get; set; }
            public string NewPassword { get; set; }
        }

        [HttpPut("/api/users/{username}/password")]
        public IActionResult ChangePassword(string username, [FromBody] ChangePasswordRequest req)
        {
            var user = DataManager.Data.Users.FirstOrDefault(u => u.Username == username);
            if (user != null)
            {
                if (user.Password != req.OldPassword)
                {
                    return BadRequest(new { success = false, message = "Mật khẩu cũ không chính xác" });
                }
                user.Password = req.NewPassword;
                DataManager.SaveData();
                return Ok(new { success = true, message = "Đổi mật khẩu thành công" });
            }
            return NotFound(new { success = false, message = "Người dùng không tồn tại" });
        }

        [HttpGet("/api/users")]
        public IActionResult GetAllUsers([FromQuery] string? keyword, [FromQuery] string? roleFilter, [FromQuery] int page = 1, [FromQuery] int limit = 10)
        {
            var usersQuery = DataManager.Data.Users.AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                keyword = keyword.ToLower();
                usersQuery = usersQuery.Where(u => 
                    (u.FullName != null && u.FullName.ToLower().Contains(keyword)) ||
                    (u.Username != null && u.Username.ToLower().Contains(keyword)));
            }

            if (!string.IsNullOrEmpty(roleFilter) && roleFilter != "All")
            {
                usersQuery = usersQuery.Where(u => u.Role == roleFilter);
            }

            int total = usersQuery.Count();
            int totalPages = (int)Math.Ceiling(total / (double)limit);

            var prices = DataManager.Data.SpecialtyPrices;
            var pagedUsers = usersQuery.Skip((page - 1) * limit).Take(limit).AsEnumerable().Select(u => {
                decimal? price = null;
                if (u.Role == "Doctor" && !string.IsNullOrEmpty(u.Specialty)) {
                    var sp = prices.FirstOrDefault(p => p.SpecialtyName == u.Specialty);
                    if (sp != null) price = sp.Price;
                }
                return new
                {
                    username = u.Username,
                    fullName = u.FullName,
                    role = u.Role,
                    phone = u.Phone,
                    age = u.Age,
                    specialty = u.Specialty,
                    price = price
                };
            }).ToList();

            return Ok(new { total = total, totalPages = totalPages, data = pagedUsers });
        }

        public class UpdateRoleRequest
        {
            public string Role { get; set; }
            public string? Specialty { get; set; }
            public decimal? Price { get; set; }
        }

        [HttpPut("/api/users/{username}/role")]
        public IActionResult UpdateUserRole(string username, [FromBody] UpdateRoleRequest req)
        {
            var user = DataManager.Data.Users.FirstOrDefault(u => u.Username == username);
            if (user != null)
            {
                var allowedRoles = new[] { "Admin", "Doctor", "User" };
                if (!allowedRoles.Contains(req.Role))
                {
                    return BadRequest(new { success = false, message = "Vai trò không hợp lệ" });
                }

                user.Role = req.Role;

                if (req.Role == "Doctor")
                {
                    if (!string.IsNullOrEmpty(req.Specialty)) 
                    {
                        user.Specialty = req.Specialty;
                        if (req.Price.HasValue)
                        {
                            var spPrice = DataManager.Data.SpecialtyPrices.FirstOrDefault(p => p.SpecialtyName == req.Specialty);
                            if (spPrice != null)
                            {
                                spPrice.Price = req.Price.Value;
                            }
                            else
                            {
                                DataManager.Data.SpecialtyPrices.Add(new SpecialtyPrice { SpecialtyName = req.Specialty, Price = req.Price.Value });
                            }
                        }
                    }
                }
                else
                {
                    user.Specialty = null;
                }

                DataManager.SaveData();
                return Ok(new { success = true, message = "Cập nhật quyền thành công" });
            }
            return NotFound(new { success = false, message = "Người dùng không tồn tại" });
        }

        public class AdminChangePasswordRequest
        {
            public string NewPassword { get; set; }
        }

        [HttpPut("/api/users/{username}/admin-password")]
        public IActionResult AdminChangePassword(string username, [FromBody] AdminChangePasswordRequest req)
        {
            var user = DataManager.Data.Users.FirstOrDefault(u => u.Username == username);
            if (user != null)
            {
                user.Password = req.NewPassword;
                DataManager.SaveData();
                return Ok(new { success = true, message = "Đổi mật khẩu thành công" });
            }
            return NotFound(new { success = false, message = "Người dùng không tồn tại" });
        }
    }
}
