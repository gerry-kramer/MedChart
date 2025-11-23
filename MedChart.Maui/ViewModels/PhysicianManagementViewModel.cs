using Library.MedChart.Models;
using Library.MedChart.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MedChart.Maui.ViewModels
{
    public class PhysicianManagementViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Physician?> Physicians
        {
            get
            {
                return new ObservableCollection<Physician?>(PhysicianService.Current.Physicians);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void Refresh()
        {
            NotifyPropertyChanged(nameof(Physicians));
        }

        private Physician? selectedPhysician;
        public Physician? SelectedPhysician
        {
            get => selectedPhysician;
            set
            {
                selectedPhysician = value;
                NotifyPropertyChanged(nameof(SelectedPhysician));
            }
        }

        public void DeleteSelected()
        {
            if (SelectedPhysician == null) return;
            PhysicianService.Current.Delete(SelectedPhysician.Id);
            SelectedPhysician = null;
            Refresh();
        }
    }
}
