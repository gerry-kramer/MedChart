using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.MedChart.Models;

namespace Library.MedChart.Services
{
    public class PatientService
    {
        private List<Patient?> patients;
        
        private PatientService()
        {
            patients = new List<Patient?>
            {
                new Patient{ Id = 1, Name = "TEST" }
            };
        }

        private static PatientService? instance;
        private static readonly object instanceLock = new();

        public static PatientService Current
        {
            get
            {
                lock (instanceLock)
                {
                    if (instance == null)
                    {
                        instance = new PatientService();
                    }
                }
                return instance;
            }
        }

        public List<Patient?> Patients
        {
            get { return patients; }
        }

        public Patient? SelectedForEdit { get; set; }

        // add or update
        public Patient? AddOrUpdate(Patient? patient)
        {
            if (patient == null)
            {
                return null;
            }

            if (patient.Id <= 0)
            {
                // new patient: assign Id & add
                var maxId = patients.Any()
                    ? patients.Where(p => p != null)
                              .Max(p => p!.Id)
                    : 0;

                patient.Id = maxId + 1;
                patients.Add(patient);
            }
            else
            {
                // existing patient: replace in list
                var patientToEdit = patients
                    .Where(p => p != null)
                    .FirstOrDefault(p => p!.Id == patient.Id);

                if (patientToEdit != null)
                {
                    var index = patients.IndexOf(patientToEdit);
                    patients.RemoveAt(index);
                    patients.Insert(index, patient);
                }
            }

            return patient;
        }

        public Patient? Delete(int id)
        {
            var patientToDelete = patients
                .Where(p => p != null)
                .FirstOrDefault(p => p!.Id == id);

            if (patientToDelete != null)
            {
                patients.Remove(patientToDelete);
            }

            return patientToDelete;
        }
    }
}
