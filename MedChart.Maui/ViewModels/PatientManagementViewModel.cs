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
    public class PatientManagementViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Patient?> Patients
        {
            get
            {
                return new ObservableCollection<Patient?>(PatientService.Current.Patients);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void Refresh()
        {
            NotifyPropertyChanged(nameof(Patients));
        }

        private Patient? selectedPatient;
        public Patient? SelectedPatient
        {
            get => selectedPatient;
            set
            {
                selectedPatient = value;
                NotifyPropertyChanged(nameof(SelectedPatient));
            }
        }

        public void DeleteSelected()
        {
            if (SelectedPatient == null) return;
            PatientService.Current.Delete(SelectedPatient.Id);
            SelectedPatient = null;
            Refresh();
        }
    }
}
