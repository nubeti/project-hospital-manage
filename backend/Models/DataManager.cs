using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HospitalBooking.Models
{
    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string? Phone { get; set; }
        public int? Age { get; set; }
        public string Role { get; set; } // "Admin", "Doctor", "User"
        public string? Specialty { get; set; } // Only for Doctors
    }

    public class Appointment
    {
        public string Id { get; set; }
        public string PatientUsername { get; set; }
        public string DoctorUsername { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string Phone { get; set; }
        public string Status { get; set; } // "Đang chờ xác nhận", "Đã xác nhận", "Đã hủy"
    }

    public class SpecialtyPrice
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string SpecialtyName { get; set; }
        public decimal Price { get; set; }
    }

    public class DoctorDayOff
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string DoctorUsername { get; set; }
        public string Date { get; set; }
        public string Status { get; set; } = "Chờ duyệt";
    }

    public class Invoice
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string AppointmentId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentDate { get; set; }
    }

    public class DatabaseModel
    {
        public List<User> Users { get; set; } = new();
        public List<Appointment> Appointments { get; set; } = new();
        public List<SpecialtyPrice> SpecialtyPrices { get; set; } = new();
        public List<DoctorDayOff> DoctorDaysOff { get; set; } = new();
        public List<Invoice> Invoices { get; set; } = new();
    }

    public static class DataManager
    {
        public static string FilePath { get; set; } = Path.Combine(Directory.GetCurrentDirectory(), "App_Data", "data.json");
        public static DatabaseModel Data { get; set; }

        public static void LoadData()
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                Data = JsonSerializer.Deserialize<DatabaseModel>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new DatabaseModel();
            }
            else
            {
                Data = new DatabaseModel();
            }

            if (Data.Users.Count == 0)
            {
                Data.Users.Add(new User { Username = "admin", Password = "123", FullName = "Quản trị viên", Role = "Admin" });
                Data.Users.Add(new User { Username = "doctor1", Password = "123", FullName = "Nguyễn Văn A", Role = "Doctor", Specialty = "Nội khoa" });
                Data.Users.Add(new User { Username = "doctor2", Password = "123", FullName = "Trần Thị B", Role = "Doctor", Specialty = "Nhi khoa" });
                Data.Users.Add(new User { Username = "user1", Password = "123", FullName = "Bệnh nhân test", Role = "User" });
                SaveData();
            }

            if (Data.SpecialtyPrices.Count == 0)
            {
                Data.SpecialtyPrices.Add(new SpecialtyPrice { SpecialtyName = "Nội khoa", Price = 150000 });
                Data.SpecialtyPrices.Add(new SpecialtyPrice { SpecialtyName = "Ngoại khoa", Price = 200000 });
                Data.SpecialtyPrices.Add(new SpecialtyPrice { SpecialtyName = "Nhi khoa", Price = 200000 });
                Data.SpecialtyPrices.Add(new SpecialtyPrice { SpecialtyName = "Da liễu", Price = 120000 });
                SaveData();
            }
        }

        public static void SaveData()
        {
            string json = JsonSerializer.Serialize(Data, new JsonSerializerOptions { WriteIndented = true });
            
            var dir = Path.GetDirectoryName(FilePath);
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            
            File.WriteAllText(FilePath, json);
        }
    }
}
