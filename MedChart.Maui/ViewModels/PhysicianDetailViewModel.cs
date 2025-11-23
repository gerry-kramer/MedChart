using Library.MedChart.Models;
using Library.MedChart.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedChart.Maui.ViewModels
{
    public class PhysicianDetailViewModel
    {
        public PhysicianDetailViewModel() {
            

            var existing = _physicianSvc.SelectedForEdit;
            if (existing != null)
            {
                // use  same instance so changes reflect correctly
                Model = existing;
                _physicianSvc.SelectedForEdit = null; // clear for next "Add"
            }
            else
            {
                Model = new Physician(); // fall back to blank for add
            }
        }
        public Physician Model { get; set; }

        public Physician? AddOrUpdate()
        {
            return _physicianSvc.AddOrUpdate(Model);
        }

        private PhysicianService _physicianSvc = PhysicianService.Current;
    }
}
