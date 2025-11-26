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

        public Appointment? SelectedForEdit { get; set; }

        public bool TryAddOrUpdate(Appointment? appointment, out string? error)
        {
            error = null;
            if (appointment == null) { error = "No appointment."; return false; }

            // Day (appointments only on Monday–Friday)
            switch (appointment.Day)
            {
                case "Monday":
                case "Tuesday":
                case "Wednesday":
                case "Thursday":
                case "Friday":
                    break;
                case "Saturday":
                case "Sunday":
                case "monday":
                case "tuesday":
                case "wednesday":
                case "thursday":
                case "friday":
                case "saturday":
                case "sunday":
                case "Mon":
                case "mon":
                case "Tue":
                case "tue":
                case "Wed":
                case "wed":
                case "Thu":
                case "thu":
                case "Fri":
                case "fri":
                case "Sat":
                case "sat":
                case "Sun":
                case "sun":
                    error = "Appointments cannot be scheduled on weekends. Appointment creation aborted.";
                    return false;
                default:
                    error = "Invalid day input. Appointment creation aborted.";
                    return false;
            }

            // AM/PM
            switch (appointment.ampm)
            {
                case "AM":
                case "am":
                case "Am":
                case "aM":
                    appointment.ampm = "AM";
                    break;
                case "PM":
                case "pm":
                case "Pm":
                case "pM":
                    appointment.ampm = "PM";
                    break;
                default:
                    error = "Invalid AM/PM input. Appointment creation aborted.";
                    return false;
            }

            // Hour (Only 8 AM to 5 PM allowed; 12 PM allowed)
            // Also enforce minute after we know hour.
            if (appointment.ampm == "AM")
            {
                if (appointment.Hour < 8 || appointment.Hour > 11)
                {
                    error = "Invalid hour. Appointments may only be from 8 AM to 5 PM. Aborted.";
                    appointment.Hour = -1;
                    return false;
                }
            }
            else if (appointment.ampm == "PM")
            {
                if (appointment.Hour == 12)
                {
                    // ok
                }
                else if (appointment.Hour < 1 || appointment.Hour > 5)
                {
                    error = "Invalid hour. Appointments may only be from 8 AM to 5 PM. Aborted.";
                    appointment.Hour = -1;
                    return false;
                }
            }
            else
            {
                error = "Invalid. Process aborted.";
                appointment.Hour = -1;
                return false;
            }

            // Minute (0–59) and not after 5:00 PM
            if (appointment.Minute < 0 || appointment.Minute > 59)
            {
                error = "Invalid minute. Appointment creation aborted.";
                appointment.Minute = -1;
                return false;
            }
            else if (appointment.Hour == 5 && appointment.Minute > 0)
            {
                // matches your original check; AM can’t be 5 anyway due to earlier rule
                error = "Invalid. Appointments cannot be made after 5:00 PM. Aborted.";
                appointment.Minute = -1;
                return false;
            }

            // Required associations
            if (appointment.Patient == null ||
                appointment.Physician == null ||
                string.IsNullOrWhiteSpace(appointment.Day) ||
                string.IsNullOrWhiteSpace(appointment.ampm) ||
                appointment.Hour == -1 ||
                appointment.Minute == -1)
            {
                error = "Appointment creation failed due to missing information.";
                return false;
            }

            // Double-booking check (same physician, same day, overlapping window)
            foreach (var a in Appointments)
            {
                if (a != null &&
                    a.Physician != null &&
                    appointment.Physician != null &&
                    a.Physician.Id == appointment.Physician.Id &&
                    a.Day == appointment.Day &&
                    a.Id != appointment.Id) // exclude self on update
                {
                    if ((a.Hour == appointment.Hour) ||
                        (a.Hour == appointment.Hour - 1 && a.Minute > appointment.Minute) ||
                        (a.Hour == appointment.Hour + 1 && a.Minute < appointment.Minute))
                    {
                        error = "Appointment time conflicts with existing appointment. Aborted.";
                        appointment.Hour = -1;
                        appointment.Minute = -1;
                        return false;
                    }
                }
            }

            
            AddOrUpdate(appointment);
            return true;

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
