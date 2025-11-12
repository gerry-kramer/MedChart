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
            Model = new Physician();
        }
        public Physician Model { get; set; }

        public Physician? AddOrUpdate()
        {
            return _physicianSvc.AddOrUpdate(Model);
        }

        private PhysicianService _physicianSvc = PhysicianService.Current;
    }
}
