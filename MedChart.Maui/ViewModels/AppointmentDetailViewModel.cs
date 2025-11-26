using Library.MedChart.Models;
using Library.MedChart.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedChart.Maui.ViewModels
{
    public class AppointmentDetailViewModel
    {
        private AppointmentService _appointmentSvc = AppointmentService.Current;
        private PatientService _patientSvc = PatientService.Current;
        private PhysicianService _physicianSvc = PhysicianService.Current;

        // pickers lists
        public IReadOnlyList<string> Weekdays { get; } =
            new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" };

        public IReadOnlyList<string> AMorPM { get; } =
            new[] { "AM", "PM" };

        
        public IList<Patient?> Patients => _patientSvc.Patients;
        public IList<Physician?> Physicians => _physicianSvc.Physicians;

        
        public Appointment Model { get; set; }

        public AppointmentDetailViewModel()
        {
            var existing = _appointmentSvc.SelectedForEdit;
            if (existing != null)
            {
                // edit in place 
                Model = existing;
                _appointmentSvc.SelectedForEdit = null; // clear for the next Add
            }
            else
            {
                Model = new Appointment(); // new appointment
            }
        }

        public bool TryAddOrUpdate(out string? error) =>
            _appointmentSvc.TryAddOrUpdate(Model, out error);

    }

}
