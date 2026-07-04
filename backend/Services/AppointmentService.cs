using System;
using System.Collections.Generic;
using HospitalBooking.Models;
using HospitalBooking.Repositories;

namespace HospitalBooking.Services
{
    public interface IAppointmentService
    {
        IEnumerable<Appointment> GetAppointments(string username, string role);
        IEnumerable<string> GetBookedTimes(string doctorUsername, string date);
        void CreateAppointment(AppointmentRequest request);
        bool UpdateAppointmentStatus(string id, string status);
    }

    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;

        public AppointmentService(IAppointmentRepository appointmentRepository)
        {
            _appointmentRepository = appointmentRepository;
        }

        public IEnumerable<Appointment> GetAppointments(string username, string role)
        {
            if (role == "Admin")
                return _appointmentRepository.GetAllAppointments();
            if (role == "Doctor")
                return _appointmentRepository.GetAppointmentsByDoctor(username);
            
            return _appointmentRepository.GetAppointmentsByPatient(username);
        }

        public IEnumerable<string> GetBookedTimes(string doctorUsername, string date)
        {
            var appointments = _appointmentRepository.GetAppointmentsByDoctor(doctorUsername);
            return appointments
                .Where(a => a.Date == date && a.Status != "Đã hủy")
                .Select(a => a.Time)
                .Distinct()
                .ToList();
        }

        public void CreateAppointment(AppointmentRequest req)
        {
            bool isOffDay = DataManager.Data.DoctorDaysOff.Any(s => s.DoctorUsername == req.DoctorUsername && s.Date == req.Date && s.Status == "Đã duyệt");
            if (isOffDay)
            {
                throw new System.Exception("Bác sĩ có lịch nghỉ vào ngày này. Vui lòng chọn ngày khác.");
            }

            var appt = new Appointment
            {
                Id = Guid.NewGuid().ToString(),
                PatientUsername = req.PatientUsername,
                DoctorUsername = req.DoctorUsername,
                Date = req.Date,
                Time = req.Time,
                Phone = req.Phone,
                Status = "Đã xác nhận"
            };
            _appointmentRepository.AddAppointment(appt);
        }

        public bool UpdateAppointmentStatus(string id, string status)
        {
            var appt = _appointmentRepository.GetAppointmentById(id);
            if (appt != null)
            {
                _appointmentRepository.UpdateAppointmentStatus(id, status);
                return true;
            }
            return false;
        }
    }
}
