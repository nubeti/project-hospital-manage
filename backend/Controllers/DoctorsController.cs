using Microsoft.AspNetCore.Mvc;
using HospitalBooking.Repositories;
using HospitalBooking.Models;

namespace HospitalBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorsController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public DoctorsController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet("/api/doctors")]
        public IActionResult GetDoctors([FromQuery] string? date, [FromQuery] string? keyword, [FromQuery] string? specialty, [FromQuery] int page = 1, [FromQuery] int limit = 10)
        {
            var doctors = _userRepository.GetDoctors();

            if (!string.IsNullOrEmpty(date))
            {
                var doctorsOnLeave = DataManager.Data.DoctorDaysOff
                    .Where(s => s.Date == date && s.Status == "Đã duyệt")
                    .Select(s => s.DoctorUsername)
                    .ToList();
                doctors = doctors.Where(d => !doctorsOnLeave.Contains(d.Username)).ToList();
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                doctors = doctors.Where(d => d.FullName != null && d.FullName.ToLower().Contains(keyword.ToLower())).ToList();
            }

            if (!string.IsNullOrEmpty(specialty))
            {
                doctors = doctors.Where(d => d.Specialty == specialty).ToList();
            }

            int total = doctors.Count();
            int totalPages = (int)Math.Ceiling(total / (double)limit);

            var pagedDoctors = doctors.Skip((page - 1) * limit).Take(limit).ToList();

            var prices = DataManager.Data.SpecialtyPrices;

            var data = pagedDoctors.Select(d => {
                var spec = d.Specialty ?? "Đa khoa";
                var spPrice = prices.FirstOrDefault(p => p.SpecialtyName == spec);
                return new DoctorDTO
                {
                    Username = d.Username,
                    FullName = d.FullName,
                    Specialty = spec,
                    Price = spPrice != null ? spPrice.Price : 150000m // Default price if not found
                };
            }).ToList();

            return Ok(new { total = total, totalPages = totalPages, data = data });
        }

        [HttpGet("/api/specialties")]
        public IActionResult GetSpecialties()
        {
            var specs = DataManager.Data.SpecialtyPrices.Select(s => s.SpecialtyName).Distinct().ToList();
            return Ok(specs);
        }

        public class ScheduleRequest { public string Date { get; set; } }

        [HttpGet("/api/doctors/{username}/daysoff")]
        public IActionResult GetSchedules(string username)
        {
            var schedules = DataManager.Data.DoctorDaysOff
                .Where(s => s.DoctorUsername == username)
                .Select(s => new { id = s.Id, date = s.Date, status = s.Status }).ToList();
            return Ok(schedules);
        }

        [HttpPost("/api/doctors/{username}/daysoff")]
        public IActionResult AddSchedule(string username, [FromBody] ScheduleRequest req)
        {
            if (DataManager.Data.DoctorDaysOff.Any(s => s.DoctorUsername == username && s.Date == req.Date))
                return BadRequest(new { success = false, message = "Đã có lịch nghỉ ngày này" });

            // Max 2 days off per month
            var dateParts = req.Date.Split('-');
            if (dateParts.Length >= 2)
            {
                string yearMonth = $"{dateParts[0]}-{dateParts[1]}";
                int countThisMonth = DataManager.Data.DoctorDaysOff.Count(s => 
                    s.DoctorUsername == username && 
                    s.Date.StartsWith(yearMonth));

                if (countThisMonth >= 2)
                {
                    return BadRequest(new { success = false, message = $"Chỉ được nghỉ tối đa 2 ngày trong tháng {dateParts[1]}." });
                }
            }

            DataManager.Data.DoctorDaysOff.Add(new DoctorDayOff { DoctorUsername = username, Date = req.Date });
            DataManager.SaveData();
            return Ok(new { success = true });
        }

        [HttpDelete("/api/doctors/{username}/daysoff")]
        public IActionResult DeleteSchedule(string username, [FromBody] ScheduleRequest req)
        {
            var schedule = DataManager.Data.DoctorDaysOff.FirstOrDefault(s => s.DoctorUsername == username && s.Date == req.Date);
            if (schedule != null)
            {
                DataManager.Data.DoctorDaysOff.Remove(schedule);
                DataManager.SaveData();
            }
            return Ok(new { success = true });
        }

        [HttpGet("/api/admin/daysoff")]
        public IActionResult GetAllDaysOff()
        {
            var schedules = DataManager.Data.DoctorDaysOff
                .Select(s => new { id = s.Id, doctorUsername = s.DoctorUsername, date = s.Date, status = s.Status })
                .ToList();
            return Ok(schedules);
        }

        public class DayOffStatusRequest { public string Status { get; set; } }

        [HttpPut("/api/admin/daysoff/{id}/status")]
        public IActionResult UpdateDayOffStatus(string id, [FromBody] DayOffStatusRequest req)
        {
            var schedule = DataManager.Data.DoctorDaysOff.FirstOrDefault(s => s.Id == id);
            if (schedule != null)
            {
                schedule.Status = req.Status;
                DataManager.SaveData();
                return Ok(new { success = true });
            }
            return NotFound();
        }
    }
}
