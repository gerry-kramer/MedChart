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
    public class AppointmentManagementViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Appointment?> Appointments
        {
            get
            {
                return new ObservableCollection<Appointment?>(AppointmentService.Current.Appointments);
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void Refresh()
        {
            NotifyPropertyChanged(nameof(Appointments));
        }

        private Appointment? selectedAppointment;
        public Appointment? SelectedAppointment
        {
            get => selectedAppointment;
            set
            {
                selectedAppointment = value;
                NotifyPropertyChanged(nameof(SelectedAppointment));
            }
        }

        public void DeleteSelected()
        {
            if (SelectedAppointment == null) return;
            AppointmentService.Current.Delete(SelectedAppointment.Id);
            SelectedAppointment = null;
            Refresh();
        }
    }
}
