// Gerard (Gerry) Kramer
// COP4870 Assignment 1 - MedChart (Medical Charting Application)

using Library.MedChart.Models;
using Library.MedChart.Services;
using System;
using System.Security.Cryptography.X509Certificates;

namespace CLI.MedChart
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to MedChart!");
            
            //var patientService = new PatientService();
            //var physicianService = new PhysicianService();
            //var appointmentService = new AppointmentService();
            // BEGIN to comment out later
            //List<Patient?> patients = new List<Patient?>();
            //List<Physician?> physicians = new List<Physician?>();
            //List<Appointment?> appointments = new List<Appointment?>();
            // END to comment out later
            bool cont = true;
            do
            {
                Console.WriteLine("1. Create Patient");
                Console.WriteLine("2. Delete Patient");
                Console.WriteLine("3. Update Patient");
                Console.WriteLine("4. Create Physician");
                Console.WriteLine("5. Delete Physician");
                Console.WriteLine("6. Update Physician");
                Console.WriteLine("7. Create Appointment");
                Console.WriteLine("8. Delete Appointment");
                Console.WriteLine("9. Update Appointment");
                Console.WriteLine("10. List Patients");
                Console.WriteLine("11. List Physicians");
                Console.WriteLine("12. List Appointments");
                Console.WriteLine("13. Quit");

                var userChoice = Console.ReadLine();

                switch (userChoice)
                {
                    case "1": // create patient
                        {
                            var patient = new Patient();
                            Console.WriteLine("Enter Name: ");
                            patient.Name = Console.ReadLine();
                            Console.WriteLine("Enter Date of Birth (YYYY/MM/DD): ");
                            patient.DateOfBirth = Console.ReadLine();
                            Console.WriteLine("Enter Address: ");
                            patient.Address = Console.ReadLine();
                            Console.WriteLine("Enter Race: ");
                            patient.Race = Console.ReadLine();
                            Console.WriteLine("Ender Gender: ");
                            patient.Gender = Console.ReadLine();
                            Console.WriteLine("Enter Diagnoses: ");
                            patient.Diagnoses = Console.ReadLine();
                            Console.WriteLine("Enter Prescriptions: ");
                            patient.Prescriptions = Console.ReadLine();

                            PatientService.Current.AddOrUpdate(patient);
                            Console.WriteLine("Patient created.");
                            break;
                        }
                    case "2": // delete patient 
                        {
                            Console.WriteLine();
                            // display list
                            PatientService.Current.Patients.ForEach(Console.WriteLine);
                            Console.WriteLine();
                            Console.WriteLine("Enter the ID of the patient to delete: ");
                            var selection = Console.ReadLine();

                            if (int.TryParse(selection, out int intSelection))
                            {
                                // lets the service handle lookup + removal
                                PatientService.Current.Delete(intSelection);
                                Console.WriteLine("Patient deleted assuming ID existed.");
                            }
                            else
                            {
                                Console.WriteLine("Invalid ID.");
                            }

                            break;
                        }
                    case "3": // update patient
                        {
                            Console.WriteLine();
                            // display list
                            PatientService.Current.Patients.ForEach(Console.WriteLine);
                            Console.WriteLine();
                            Console.WriteLine("Enter the ID of the patient to update: ");
                            var selection = Console.ReadLine();

                            if (int.TryParse(selection, out int intSelection))
                            {
                                // find the patient in the service list
                                var patientToUpdate = PatientService.Current.Patients
                                    .Where(p => p != null)
                                    .FirstOrDefault(p => (p?.Id ?? -1) == intSelection);

                                if (patientToUpdate != null)
                                {
                                    Console.WriteLine("Enter Name: ");
                                    patientToUpdate.Name = Console.ReadLine();

                                    Console.WriteLine("Enter Date of Birth (YYYY/MM/DD): ");
                                    patientToUpdate.DateOfBirth = Console.ReadLine();

                                    Console.WriteLine("Enter Address: ");
                                    patientToUpdate.Address = Console.ReadLine();

                                    Console.WriteLine("Enter Race: ");
                                    patientToUpdate.Race = Console.ReadLine();

                                    Console.WriteLine("Enter Gender: ");
                                    patientToUpdate.Gender = Console.ReadLine();

                                    Console.WriteLine("Enter Diagnoses: ");
                                    patientToUpdate.Diagnoses = Console.ReadLine();

                                    Console.WriteLine("Enter Prescriptions: ");
                                    patientToUpdate.Prescriptions = Console.ReadLine();

                                    PatientService.Current.AddOrUpdate(patientToUpdate);

                                    Console.WriteLine("Patient updated.");
                                }
                                else
                                {
                                    Console.WriteLine("No patient found with that ID.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Invalid ID.");
                            }

                            break;
                        }
                    case "4": // create physician
                        {
                            var physician = new Physician();

                            Console.WriteLine("Enter Name: ");
                            physician.Name = Console.ReadLine();

                            Console.WriteLine("Enter Licence Number: ");
                            physician.LicenceNumber = Console.ReadLine();

                            Console.WriteLine("Enter Graduation Date (YYYY/MM/DD): ");
                            physician.GraduationDate = Console.ReadLine();

                            Console.WriteLine("Enter Specializations: ");
                            physician.Specializations = Console.ReadLine();

                            // replaced the maxId / physicians.Add with service call
                            PhysicianService.Current.AddOrUpdate(physician);

                            Console.WriteLine("Physician created.");
                            break;
                        }
                    case "5": // delete physician
                        {
                            Console.WriteLine();
                            // display list
                            PhysicianService.Current.Physicians.ForEach(Console.WriteLine);
                            Console.WriteLine();
                            Console.WriteLine("Enter the ID of the physician to delete: ");
                            var selection = Console.ReadLine();
                            if (int.TryParse(selection, out int intSelection))
                            {
                                // lets the service handle lookup + removal
                                PhysicianService.Current.Delete(intSelection);
                                Console.WriteLine("Physician deleted assuming ID existed.");
                            }
                            else
                            {
                                Console.WriteLine("Invalid ID.");
                            }
                            break;
                        }
                    case "6": // update physician
                        {
                            Console.WriteLine();
                            PhysicianService.Current.Physicians.ForEach(Console.WriteLine);
                            Console.WriteLine();
                            Console.WriteLine("Enter the ID of the physician to update: ");
                            var selection = Console.ReadLine();
                            if (int.TryParse(selection, out int intSelection))
                            {
                                var physicianToUpdate = PhysicianService.Current.Physicians
                                    .Where(p => p != null)
                                    .FirstOrDefault(p => (p?.Id ?? -1) == intSelection);

                                if (physicianToUpdate != null)
                                {
                                    Console.WriteLine("Enter Name: ");
                                    physicianToUpdate.Name = Console.ReadLine();

                                    Console.WriteLine("Enter Licence Number: ");
                                    physicianToUpdate.LicenceNumber = Console.ReadLine();

                                    Console.WriteLine("Enter Graduation Date (YYYY/MM/DD): ");
                                    physicianToUpdate.GraduationDate = Console.ReadLine();

                                    Console.WriteLine("Enter Specializations: ");
                                    physicianToUpdate.Specializations = Console.ReadLine();

                                    // push the changes through the service
                                    PhysicianService.Current.AddOrUpdate(physicianToUpdate);

                                    Console.WriteLine("Physician updated.");
                                }
                                else
                                {
                                    Console.WriteLine("No physician found with that ID.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Invalid ID.");
                            }
                            break;
                        }
                    case "7": // create appointment
                        {
                            var appointment = new Appointment();

                            // APPOINTMENT CREATION LOGIC

                            Console.WriteLine();
                            PatientService.Current.Patients.ForEach(Console.WriteLine);
                            Console.WriteLine();
                            Console.WriteLine("Ender Patient ID: ");
                            var patientIdInput = Console.ReadLine();
                            if (int.TryParse(patientIdInput, out int patientId))
                            {
                                var patient = PatientService.Current.Patients
                                    .Where(p => p != null)
                                    .FirstOrDefault(p => (p?.Id ?? -1) == patientId);

                                if (patient != null)
                                {
                                    appointment.Patient = patient;
                                }
                                else
                                {
                                    Console.WriteLine("Patient not found. Appointment creation aborted.");
                                    break;
                                }
                            }
                            else
                            {
                                Console.WriteLine("Invalid Patient ID. Appointment creation aborted.");
                                break;
                            }

                            Console.WriteLine();
                            PhysicianService.Current.Physicians.ForEach(Console.WriteLine);
                            Console.WriteLine();
                            Console.WriteLine("Ender Physician ID: ");
                            var physicianIdInput = Console.ReadLine();
                            if (int.TryParse(physicianIdInput, out int physicianId))
                            {
                                var physician = PhysicianService.Current.Physicians
                                    .Where(p => p != null)
                                    .FirstOrDefault(p => (p?.Id ?? -1) == physicianId);
                                if (physician != null)
                                {
                                    appointment.Physician = physician;
                                }
                                else
                                {
                                    Console.WriteLine("Physician not found. Appointment creation aborted.");
                                    break;
                                }
                            }
                            else
                            {
                                Console.WriteLine("Invalid Physician ID. Appointment creation aborted.");
                                break;
                            }

                            // Day (appointments only on Monday-Friday)

                            Console.WriteLine("Enter day of appointment: ");
                            var dayInput = Console.ReadLine();
                            switch (dayInput)
                            {
                                case "Monday":
                                case "monday":
                                case "Mon":
                                case "mon":
                                    appointment.Day = "Monday";
                                    break;
                                case "Tuesday":
                                case "tuesday":
                                case "Tue":
                                case "tue":
                                    appointment.Day = "Tuesday";
                                    break;
                                case "Wednesday":
                                case "wednesday":
                                case "Wed":
                                case "wed":
                                    appointment.Day = "Wednesday";
                                    break;
                                case "Thursday":
                                case "thursday":
                                case "Thu":
                                case "thu":
                                    appointment.Day = "Thursday";
                                    break;
                                case "Friday":
                                case "friday":
                                case "Fri":
                                case "fri":
                                    appointment.Day = "Friday";
                                    break;
                                case "Saturday":
                                case "saturday":
                                case "Sat":
                                case "sat":
                                case "Sunday":
                                case "sunday":
                                case "Sun":
                                case "sun":
                                    Console.WriteLine("Appointments cannot be scheduled on weekends. Appointment creation aborted.");
                                    break;
                                default:
                                    Console.WriteLine("Invalid day input. Appointment creation aborted.");
                                    break;
                            }

                            Console.WriteLine("Enter AM or PM of appointment: ");
                            var ampmInput = Console.ReadLine();
                            switch (ampmInput)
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
                                    Console.WriteLine("Invalid AM/PM input. Appointment creation aborted.");
                                    break;
                            }

                            // hour of appointment. Only 8 AM to 5 PM allowed.

                            Console.WriteLine("Enter hour of appointment (1-12): ");
                            var hourInput = Console.ReadLine();
                            
                            if (int.TryParse(hourInput, out int hour))
                            {
                                if (appointment.ampm == "AM")
                                {
                                    if (hour < 8 || hour > 11)
                                    {
                                        Console.WriteLine("Invalid hour. Appointments may only be from 8 AM to 5 PM. Aborted.");
                                        appointment.Hour = -1;
                                        break;
                                    }
                                    else
                                    {
                                        appointment.Hour = hour;
                                    }
                                }
                                else if (appointment.ampm == "PM")
                                {
                                    if (hour == 12)
                                    {
                                        appointment.Hour = hour;
                                    }
                                    else if (hour < 1 || hour > 5)
                                    {
                                        Console.WriteLine("Invalid hour. Appointments may only be from 8 AM to 5 PM. Aborted.");
                                        appointment.Hour = -1;
                                        break;
                                    }
                                    else
                                    {
                                        appointment.Hour = hour;
                                    }
                                } else
                                {
                                    Console.WriteLine("Invalid. Process aborted.");
                                    appointment.Hour = -1;
                                    break;
                                }
                            }
                            // minute of appointment
                            Console.WriteLine("Enter minute of appointment (0-59): ");
                            var minuteInput = Console.ReadLine();
                            if (int.TryParse(minuteInput, out int minute))
                            {
                                if (minute < 0 || minute > 59)
                                {
                                    Console.WriteLine("Invalid minute. Appointment creation aborted.");
                                    appointment.Minute = -1;
                                    break;
                                }
                                else if (hour == 5 && minute > 0)
                                {
                                    Console.WriteLine("Invalid. Appointments cannot be made after 5:00 PM. Aborted.");
                                    appointment.Minute = -1;
                                    break;
                                }
                                else
                                {
                                    appointment.Minute = minute;
                                }
                            }

                            // checking for double booking

                            foreach (var a in AppointmentService.Current.Appointments)
                            {
                                if (a != null &&
                                    a.Physician != null &&
                                    appointment.Physician != null &&
                                    a.Physician.Id == appointment.Physician.Id &&
                                    a.Day == appointment.Day) {
                                        
                                        if ((a.Hour == appointment.Hour) ||
                                            (a.Hour == appointment.Hour - 1 && a.Minute > appointment.Minute) ||
                                            (a.Hour == appointment.Hour + 1 && a.Minute < appointment.Minute)) {

                                            Console.WriteLine("Appointment time conflicts with existing appointment. Aborted.");
                                            appointment.Hour = -1;
                                            appointment.Minute = -1;
                                            break;

                                        }

                                }
                            }

                            // end implementation to copy to case 9

                            

                            if (appointment.Patient == null ||
                                appointment.Physician == null ||
                                appointment.Day == null ||
                                appointment.ampm == null ||
                                appointment.Hour == -1 ||
                                appointment.Minute == -1)
                            {
                                Console.WriteLine("Appointment creation failed due to missing information.");
                                break;
                            } else
                            {
                                AppointmentService.Current.AddOrUpdate(appointment);
                                Console.WriteLine("Appointment created.");
                            }

                            break;
                        }
                    case "8":
                        {
                            Console.WriteLine();
                            AppointmentService.Current.Appointments.ForEach(Console.WriteLine);
                            Console.WriteLine();
                            Console.WriteLine("Enter the ID of the appointment to delete: ");
                            var selection = Console.ReadLine();
                            if (int.TryParse(selection, out int intSelection))
                            {
                                // let the service handle lookup + removal
                                AppointmentService.Current.Delete(intSelection);
                                Console.WriteLine("Appointment deleted assuming ID existed.");
                            }
                            else
                            {
                                Console.WriteLine("Invalid ID.");
                            }
                            break;
                        }
                    case "9":
                        {
                            Console.WriteLine();
                            AppointmentService.Current.Appointments.ForEach(Console.WriteLine);
                            Console.WriteLine();
                            Console.WriteLine("Enter the ID of the appointment to update: ");
                            var selection = Console.ReadLine();
                            if (int.TryParse(selection, out int intSelection))
                            {
                                var appointmentToUpdate = AppointmentService.Current.Appointments
                                    .Where(a => a != null)
                                    .FirstOrDefault(a => (a?.Id ?? -1) == intSelection);
                                if (appointmentToUpdate != null) {

                                    

                                    Patient? newPatient = null;
                                    Physician? newPhysician = null;
                                    string? newAMPM = null;
                                    string? newDay = null;
                                    int newHour = -1;
                                    int newMinute = -1;

                                    Console.WriteLine();
                                    PatientService.Current.Patients.ForEach(Console.WriteLine);
                                    Console.WriteLine();
                                    Console.WriteLine("Ender Patient ID: ");
                                    var patientIdInput = Console.ReadLine();
                                    if (int.TryParse(patientIdInput, out int patientId))
                                    {
                                        var patient = PatientService.Current.Patients
                                            .Where(p => p != null)
                                            .FirstOrDefault(p => (p?.Id ?? -1) == patientId);
                                        if (patient != null)
                                        {
                                            newPatient = patient;
                                        }
                                        else
                                        {
                                            Console.WriteLine("Patient not found. Appointment creation aborted.");
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("Invalid Patient ID. Appointment creation aborted.");
                                        break;
                                    }

                                    Console.WriteLine();
                                    PhysicianService.Current.Physicians.ForEach(Console.WriteLine);
                                    Console.WriteLine();
                                    Console.WriteLine("Ender Physician ID: ");
                                    var physicianIdInput = Console.ReadLine();
                                    if (int.TryParse(physicianIdInput, out int physicianId))
                                    {
                                        var physician = PhysicianService.Current.Physicians
                                            .Where(p => p != null)
                                            .FirstOrDefault(p => (p?.Id ?? -1) == physicianId);
                                        if (physician != null)
                                        {
                                            newPhysician = physician;
                                        }
                                        else
                                        {
                                            Console.WriteLine("Physician not found. Appointment creation aborted.");
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("Invalid Physician ID. Appointment creation aborted.");
                                        break;
                                    }

                                    Console.WriteLine("Enter day of appointment: ");
                                    var dayInput = Console.ReadLine();
                                    switch (dayInput)
                                    {
                                        case "Monday":
                                        case "monday":
                                        case "Mon":
                                        case "mon":
                                            newDay = "Monday";
                                            break;
                                        case "Tuesday":
                                        case "tuesday":
                                        case "Tue":
                                        case "tue":
                                            newDay = "Tuesday";
                                            break;
                                        case "Wednesday":
                                        case "wednesday":
                                        case "Wed":
                                        case "wed":
                                            newDay = "Wednesday";
                                            break;
                                        case "Thursday":
                                        case "thursday":
                                        case "Thu":
                                        case "thu":
                                            newDay = "Thursday";
                                            break;
                                        case "Friday":
                                        case "friday":
                                        case "Fri":
                                        case "fri":
                                            newDay = "Friday";
                                            break;
                                        case "Saturday":
                                        case "saturday":
                                        case "Sat":
                                        case "sat":
                                        case "Sunday":
                                        case "sunday":
                                        case "Sun":
                                        case "sun":
                                            Console.WriteLine("Appointments cannot be scheduled on weekends." +
                                                "Appointment creation aborted.");
                                            break;
                                        default:
                                            Console.WriteLine("Invalid day input. Appointment creation aborted.");
                                            break;
                                    }

                                    Console.WriteLine("Enter AM or PM of appointment: ");
                                    var ampmInput = Console.ReadLine();
                                    switch (ampmInput)
                                    {
                                        case "AM":
                                        case "am":
                                        case "Am":
                                        case "aM":
                                            newAMPM = "AM";
                                            break;
                                        case "PM":
                                        case "pm":
                                        case "Pm":
                                        case "pM":
                                            newAMPM = "PM";
                                            break;
                                        default:
                                            Console.WriteLine("Invalid AM/PM input. Appointment creation aborted.");
                                            break;
                                    }

                                    Console.WriteLine("Enter hour of appointment (1-12): ");
                                    var hourInput = Console.ReadLine();

                                    if (int.TryParse(hourInput, out int hour))
                                    {
                                        if (newAMPM == "AM")
                                        {
                                            if (hour < 8 || hour > 11)
                                            {
                                                Console.WriteLine("Invalid hour. Appointments may only be from 8 AM to 5 PM. Aborted.");
                                                break;
                                            }
                                            else
                                            {
                                                newHour = hour;
                                            }
                                        }
                                        else if (newAMPM == "PM")
                                        {
                                            if (hour == 12)
                                            {
                                                newHour = hour;
                                            }
                                            else if (hour < 1 || hour > 5)
                                            {
                                                Console.WriteLine("Invalid hour. Appointments may only be from 8 AM to 5 PM. Aborted.");
                                                break;
                                            }
                                            else
                                            {
                                                newHour = hour;
                                            }
                                        }
                                        else
                                        {
                                            Console.WriteLine("Invalid. Process aborted.");
                                            break;
                                        }
                                    }

                                    Console.WriteLine("Enter minute of appointment (0-59): ");
                                    var minuteInput = Console.ReadLine();
                                    if (int.TryParse(minuteInput, out int minute))
                                    {
                                        if (minute < 0 || minute > 59)
                                        {
                                            Console.WriteLine("Invalid minute. Appointment creation aborted.");
                                            break;
                                        }
                                        else if (hour == 5 && minute > 0)
                                        {
                                            Console.WriteLine("Invalid. Appointments cannot be made after 5:00 PM. Aborted.");
                                            break;
                                        }
                                        else
                                        {
                                            newMinute = minute;
                                        }
                                    }

                                    // checking for double booking

                                    foreach (var a in AppointmentService.Current.Appointments)
                                    {
                                        if (a != null &&
                                            a.Physician != null &&
                                            newPhysician != null &&
                                            a.Physician.Id == newPhysician.Id &&
                                            a.Day == newDay)
                                        {

                                            if ((a.Hour == newHour) ||
                                                (a.Hour == newHour - 1 && a.Minute > newMinute) ||
                                                (a.Hour == newHour + 1 && a.Minute < newMinute))
                                            {

                                                Console.WriteLine("Appointment time conflicts with existing appointment. Aborted.");
                                                newHour = -1;
                                                newMinute = -1;
                                                break;

                                            }

                                        }
                                    }

                                    if (newPatient == null || newPhysician == null || 
                                        newDay == null || newAMPM == null || 
                                        newHour == -1 || newMinute == -1)
                                    {
                                        Console.WriteLine("Appointment update aborted. One or more fields are invalid.");
                                        break;
                                    } else
                                    {
                                        appointmentToUpdate.Patient = newPatient;
                                        appointmentToUpdate.Physician = newPhysician;
                                        appointmentToUpdate.Day = newDay;
                                        appointmentToUpdate.ampm = newAMPM;
                                        appointmentToUpdate.Hour = newHour;
                                        appointmentToUpdate.Minute = newMinute;

                                        AppointmentService.Current.AddOrUpdate(appointmentToUpdate);

                                        Console.WriteLine("Appointment updated.");
                                    }

                                }
                            }
                            break;
                        }
                    case "10":
                        Console.WriteLine();
                        foreach (var p in PatientService.Current.Patients)
                        {
                            Console.WriteLine(p);
                        }
                        Console.WriteLine();
                        break;
                    case "11":
                        Console.WriteLine();
                        foreach (var p in PhysicianService.Current.Physicians)
                        {
                            Console.WriteLine(p);
                        }
                        Console.WriteLine();
                        break;
                    case "12":
                        Console.WriteLine();
                        foreach (var a in AppointmentService.Current.Appointments)
                        {
                            Console.WriteLine(a);
                        }
                        Console.WriteLine();
                        break;
                    case "13":
                        cont = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            } while (cont);
        }
    }
}
