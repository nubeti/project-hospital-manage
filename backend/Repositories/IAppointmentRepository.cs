using System.Collections.Generic;
using HospitalBooking.Models;

namespace HospitalBooking.Repositories
{
    public interface IAppointmentRepository
    {
        IEnumerable<Appointment> GetAllAppointments();
        IEnumerable<Appointment> GetAppointmentsByDoctor(string doctorUsername);
        IEnumerable<Appointment> GetAppointmentsByPatient(string patientUsername);
        Appointment? GetAppointmentById(string id);
        void AddAppointment(Appointment appointment);
        void UpdateAppointmentStatus(string id, string status);
        int GetTotalAppointmentsCount();
    }
}
