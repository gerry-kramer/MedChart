using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.MedChart.Models;

namespace Library.MedChart.Services
{
    public class AppointmentService
    {
        private List<Appointment?> appointments;
        private AppointmentService()
        {
            appointments = new List<Appointment?>();
        }

        private static AppointmentService? instance;
        private static readonly object instanceLock = new();

        public static AppointmentService Current
        {
            get
            {
                lock (instanceLock)
                {
                    if (instance == null)
                    {
                        instance = new AppointmentService();
                    }
                }
                return instance;
            }
        }

        public List<Appointment?> Appointments
        {
            get { return appointments; }
        }

        public Appointment? AddOrUpdate(Appointment? appt)
        {
            if (appt == null)
            {
                return null;
            }

            if (appt.Id <= 0)
            {
                // new appointment: assign Id and add
                var maxId = appointments.Any()
                    ? appointments.Where(a => a != null)
                                  .Max(a => a!.Id)
                    : 0;

                appt.Id = maxId + 1;
                appointments.Add(appt);
            }
            else
            {
                // existing appointment: replace in list
                var apptToEdit = appointments
                    .Where(a => a != null)
                    .FirstOrDefault(a => a!.Id == appt.Id);

                if (apptToEdit != null)
                {
                    var index = appointments.IndexOf(apptToEdit);
                    appointments.RemoveAt(index);
                    appointments.Insert(index, appt);
                }
            }

            return appt;
        }

        public Appointment? Delete(int id)
        {
            var apptToDelete = appointments
                .Where(a => a != null)
                .FirstOrDefault(a => a!.Id == id);

            if (apptToDelete != null)
            {
                appointments.Remove(apptToDelete);
            }

            return apptToDelete;
        }
    }
}
