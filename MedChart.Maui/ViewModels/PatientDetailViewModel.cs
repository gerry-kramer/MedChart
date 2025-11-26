using Library.MedChart.Models;
using Library.MedChart.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedChart.Maui.ViewModels
{
    public class PatientDetailViewModel
    {
        public PatientDetailViewModel()
        {


            var existing = _patientSvc.SelectedForEdit;
            if (existing != null)
            {
                // use  same instance so changes reflect correctly
                Model = existing;
                _patientSvc.SelectedForEdit = null; // clear for next "Add"
            }
            else
            {
                Model = new Patient(); // fall back to blank for add
            }
        }
        public Patient Model { get; set; }

        public Patient? AddOrUpdate()
        {
            return _patientSvc.AddOrUpdate(Model);
        }

        private PatientService _patientSvc = PatientService.Current;
    }
}
