using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library.MedChart.Models;
using Library.MedChart.Utilities;

namespace Library.MedChart.Services
{
    public class PhysicianService
    {
        private List<Physician?> physicians;

        private PhysicianService()
        {
            physicians = new List<Physician?> { 
                new Physician{ Id = 1, Name = "DR. TEST" }
            };
        }

        private static PhysicianService? instance;
        private static readonly object instanceLock = new();

        public static PhysicianService Current
        {
            get
            {
                lock (instanceLock)
                {
                    if (instance == null)
                    {
                        instance = new PhysicianService();
                    }
                }
                return instance;
            }
        }

        public List<Physician?> Physicians
        {
            get { return physicians; }
        }

        public Physician? SelectedForEdit { get; set; }

        public Physician? AddOrUpdate(Physician? physician)
        {
            if (physician == null)
            {
                return null;
            }

            if (physician.Id <= 0) // assign Id and add
            {
                var maxId = physicians.Any()
                    ? physicians.Where(p => p != null)
                                .Max(p => p!.Id)
                    : 0;

                physician.Id = maxId + 1;
                physicians.Add(physician);
            }
            else // update existing and replace in list
            {
                var physicianToEdit = physicians
                    .Where(p => p != null)
                    .FirstOrDefault(p => p!.Id == physician.Id);

                if (physicianToEdit != null)
                {
                    var index = physicians.IndexOf(physicianToEdit);
                    physicians.RemoveAt(index);
                    physicians.Insert(index, physician);
                }
            }

            return physician;
        }

        public Physician? Delete(int id)
        {
            var physicianToDelete = physicians
                .Where(p => p != null)
                .FirstOrDefault(p => p!.Id == id);

            if (physicianToDelete != null)
            {
                physicians.Remove(physicianToDelete);
            }

            return physicianToDelete;
        }
    }
}
