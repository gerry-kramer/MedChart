using Library.MedChart.Models;
using Library.MedChart.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedChart.Maui.ViewModels
{
    public class PhysicianManagementViewModel
    {
        public ObservableCollection<Physician?> Physicians
        {
            get
            {
                return new ObservableCollection<Physician?>(PhysicianService.Current.Physicians);
            }
        }
    }
}
