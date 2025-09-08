// Gerard (Gerry) Kramer
// COP4870 Assignment 1 - MedChart (Medical Charting Application)

using Library.MedChart.Models;
using System;

namespace CLI.MedChart
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to MedChart!");
            List<Patient?> patients = new List<Patient?>();
            List<Physician?> physicians = new List<Physician?>();
            List<Appointment?> appointments = new List<Appointment?>();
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
                    case "1":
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

                            var maxId = -1;
                            if (patients.Any())
                            {
                                maxId = patients.Select(p => p?.Id ?? -1).Max();
                            } else
                            {
                                maxId = 0;
                            }
                            patient.Id = ++maxId;
                            patients.Add(patient);
                            break;
                        }
                    case "2":
                        {
                            Console.WriteLine();
                            patients.ForEach(Console.WriteLine);
                            Console.WriteLine();
                            Console.WriteLine("Enter the ID of the patient to delete: ");
                            var selection = Console.ReadLine();
                            if (int.TryParse(selection, out int intSelection))
                            {
                                var patientToDelete = patients
                                    .Where(p => p != null)
                                    .FirstOrDefault(p => (p?.Id ?? -1) == intSelection);
                                patients.Remove(patientToDelete);
                            }
                            break;
                        }
                    case "3":
                        {
                            Console.WriteLine();
                            patients.ForEach(Console.WriteLine);
                            Console.WriteLine();
                            Console.WriteLine("Enter the ID of the patient to update: ");
                            var selection = Console.ReadLine();
                            if (int.TryParse(selection, out int intSelection))
                            {
                                var patientToUpdate = patients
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
                                    Console.WriteLine("Ender Gender: ");
                                    patientToUpdate.Gender = Console.ReadLine();
                                    Console.WriteLine("Enter Diagnoses: ");
                                    patientToUpdate.Diagnoses = Console.ReadLine();
                                    Console.WriteLine("Enter Prescriptions: ");
                                    patientToUpdate.Prescriptions = Console.ReadLine();
                                }
                            }
                            break;
                        }
                    case "4":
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

                            var maxId = -1;
                            if (physicians.Any())
                            {
                                maxId = physicians.Select(p => p?.Id ?? -1).Max();
                            }
                            else
                            {
                                maxId = 0;
                            }
                            physician.Id = ++maxId;
                            physicians.Add(physician);
                            break;
                        }
                    case "5":
                        {
                            Console.WriteLine();
                            physicians.ForEach(Console.WriteLine);
                            Console.WriteLine();
                            Console.WriteLine("Enter the ID of the physician to delete: ");
                            var selection = Console.ReadLine();
                            if (int.TryParse(selection, out int intSelection))
                            {
                                var physicianToDelete = physicians
                                    .Where(p => p != null)
                                    .FirstOrDefault(p => (p?.Id ?? -1) == intSelection);
                                physicians.Remove(physicianToDelete);
                            }
                            break;
                        }
                    case "6":
                        {
                            Console.WriteLine();
                            physicians.ForEach(Console.WriteLine);
                            Console.WriteLine();
                            Console.WriteLine("Enter the ID of the physician to update: ");
                            var selection = Console.ReadLine();
                            if (int.TryParse(selection, out int intSelection))
                            {
                                var physicianToUpdate = physicians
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
                                }
                            }
                            break;
                        }
                    case "7":
                        {
                            var appointment = new Appointment();
                            // TODO: Implement logic, add to end of case 9
                            Console.WriteLine();
                            patients.ForEach(Console.WriteLine);
                            Console.WriteLine();
                            Console.WriteLine("Ender Patient ID: ");
                            var patientIdInput = Console.ReadLine();
                            if (int.TryParse(patientIdInput, out int patientId))
                            {
                                var patient = patients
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
                            physicians.ForEach(Console.WriteLine);
                            Console.WriteLine();
                            Console.WriteLine("Ender Physician ID: ");
                            var physicianIdInput = Console.ReadLine();
                            if (int.TryParse(physicianIdInput, out int physicianId))
                            {
                                var physician = physicians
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
                                default:
                                    Console.WriteLine("Invalid day input. Appointment creation aborted.");
                                    break;
                            }

                            var maxId = -1;
                            if (appointments.Any())
                            {
                                maxId = appointments.Select(a => a?.Id ?? -1).Max();
                            }
                            else
                            {
                                maxId = 0;
                            }
                            appointment.Id = ++maxId;
                            appointments.Add(appointment);
                            break;
                        }
                    case "8":
                        {
                            Console.WriteLine();
                            appointments.ForEach(Console.WriteLine);
                            Console.WriteLine();
                            Console.WriteLine("Enter the ID of the appointment to delete: ");
                            var selection = Console.ReadLine();
                            if (int.TryParse(selection, out int intSelection))
                            {
                                var appointmentToDelete = appointments
                                    .Where(a => a != null)
                                    .FirstOrDefault(a => (a?.Id ?? -1) == intSelection);
                                appointments.Remove(appointmentToDelete);
                            }
                            break;
                        }
                    case "9":
                        {
                            Console.WriteLine();
                            appointments.ForEach(Console.WriteLine);
                            Console.WriteLine();
                            Console.WriteLine("Enter the ID of the appointment to update: ");
                            var selection = Console.ReadLine();
                            if (int.TryParse(selection, out int intSelection))
                            {
                                var appointmentToUpdate = appointments
                                    .Where(a => a != null)
                                    .FirstOrDefault(a => (a?.Id ?? -1) == intSelection);
                                if (appointmentToUpdate != null)
                                {
                                    // TODO: UPDATE LOGIC PULLING FROM CREATION LOGIC
                                    Console.WriteLine("Feature not yet implemented.");
                                }
                            }
                            break;
                        }
                    case "10":
                        Console.WriteLine();
                        foreach (var p in patients)
                        {
                            Console.WriteLine(p);
                        }
                        Console.WriteLine();
                        break;
                    case "11":
                        Console.WriteLine();
                        foreach (var p in physicians)
                        {
                            Console.WriteLine(p);
                        }
                        Console.WriteLine();
                        break;
                    case "12":
                        Console.WriteLine();
                        foreach (var a in appointments)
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
