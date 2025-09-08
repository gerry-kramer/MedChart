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
                        break;
                    case "2":
                        break;
                    case "3":
                        break;
                    case "4":
                        break;
                    case "5":
                        break;
                    case "6":
                        break;
                    case "7":
                        break;
                    case "8":
                        break;
                    case "9":
                        break;
                    case "10":
                        break;
                    case "11":
                        break;
                    case "12":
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
