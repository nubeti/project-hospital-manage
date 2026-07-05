namespace HospitalBooking.Models
{
    public class LoginRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class RegisterRequest
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public int Age { get; set; }
    }

    public class AppointmentRequest
    {
        public string PatientUsername { get; set; }
        public string DoctorUsername { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string Phone { get; set; }
    }

    public class DoctorDTO
    {
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Specialty { get; set; }
        public decimal Price { get; set; }
    }

    public class UpdateStatusRequest
    {
        public string Status { get; set; }
    }
}
