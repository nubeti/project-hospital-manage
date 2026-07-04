using System.Collections.Generic;
using System.Linq;
using HospitalBooking.Models;

namespace HospitalBooking.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        public IEnumerable<Appointment> GetAllAppointments()
        {
            return DataManager.Data.Appointments;
        }

        public IEnumerable<Appointment> GetAppointmentsByDoctor(string doctorUsername)
        {
            return DataManager.Data.Appointments.Where(a => a.DoctorUsername == doctorUsername);
        }

        public IEnumerable<Appointment> GetAppointmentsByPatient(string patientUsername)
        {
            return DataManager.Data.Appointments.Where(a => a.PatientUsername == patientUsername);
        }

        public Appointment? GetAppointmentById(string id)
        {
            return DataManager.Data.Appointments.FirstOrDefault(a => a.Id == id);
        }

        public void AddAppointment(Appointment appointment)
        {
            DataManager.Data.Appointments.Add(appointment);
            DataManager.SaveData();
        }

        public void UpdateAppointmentStatus(string id, string status)
        {
            var appt = GetAppointmentById(id);
            if (appt != null)
            {
                appt.Status = status;
                DataManager.SaveData();
            }
        }

        public int GetTotalAppointmentsCount()
        {
            return DataManager.Data.Appointments.Count;
        }
    }
}
