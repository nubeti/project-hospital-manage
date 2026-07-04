using Microsoft.AspNetCore.Mvc;
using HospitalBooking.Models;
using HospitalBooking.Services;

namespace HospitalBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentsController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpGet("/api/appointments")]
        public IActionResult GetAppointments([FromQuery] string username, [FromQuery] string role)
        {
            var appointments = _appointmentService.GetAppointments(username, role);
            return Ok(appointments);
        }

        [HttpGet("/api/appointments/booked-times")]
        public IActionResult GetBookedTimes([FromQuery] string doctorUsername, [FromQuery] string date)
        {
            if (string.IsNullOrEmpty(doctorUsername) || string.IsNullOrEmpty(date))
            {
                return BadRequest(new { success = false, message = "Thiếu thông tin bác sĩ hoặc ngày khám" });
            }
            var bookedTimes = _appointmentService.GetBookedTimes(doctorUsername, date);
            return Ok(bookedTimes);
        }

        [HttpPost("/api/appointments")]
        public IActionResult CreateAppointment([FromBody] AppointmentRequest req)
        {
            try
            {
                _appointmentService.CreateAppointment(req);
                return Ok(new { success = true, message = "Đặt lịch thành công (Đã tự động xác nhận)" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPut("/api/appointments/{id}/status")]
        public IActionResult UpdateStatus(string id, [FromBody] UpdateStatusRequest req)
        {
            var success = _appointmentService.UpdateAppointmentStatus(id, req.Status);
            if (success)
            {
                return Ok(new { success = true });
            }
            return NotFound();
        }

        public class PaymentRequest { public decimal Amount { get; set; } }

        [HttpPost("/api/appointments/{id}/pay")]
        public IActionResult ProcessPayment(string id, [FromBody] PaymentRequest req)
        {
            var apptModel = System.Linq.Enumerable.FirstOrDefault(DataManager.Data.Appointments, a => a.Id == id);
            if (apptModel != null)
            {
                apptModel.Status = "Đã thanh toán";
                var invoice = new Invoice {
                    AppointmentId = id,
                    Amount = req.Amount,
                    PaymentDate = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm")
                };
                DataManager.Data.Invoices.Add(invoice);
                DataManager.SaveData();
                return Ok(new { success = true });
            }
            return NotFound();
        }

        [HttpGet("/api/invoices")]
        public IActionResult GetInvoices()
        {
            return Ok(DataManager.Data.Invoices);
        }
    }
}
