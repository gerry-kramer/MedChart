using Library.MedChart.Models;
using Library.MedChart.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.MedChart.Services
{
    public class PhysicianService
    {
        private List<Physician?> physicians;

        private PhysicianService()
        {
            physicians = new List<Physician?>();

            var response = new WebRequestHandler().Get("/Physician").Result;
            if (!string.IsNullOrWhiteSpace(response) && response != "ERROR")
            {
                physicians = JsonConvert.DeserializeObject<List<Physician?>>(response) ?? new List<Physician?>();
            }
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

            var payload = new WebRequestHandler().Post("/Physician", physician).Result;
            if (string.IsNullOrWhiteSpace(payload) || payload == "ERROR") return null;

            var fromServer = JsonConvert.DeserializeObject<Physician>(payload);
            if (fromServer == null) return null;

            if (physician.Id <= 0) // create
            {
                
                physicians.Add(fromServer);
            }
            else // update existing and replace in list
            {
                var physicianToEdit = physicians
                    .Where(p => p != null)
                    .FirstOrDefault(p => p!.Id == fromServer.Id);

                if (physicianToEdit != null)
                {
                    var index = physicians.IndexOf(physicianToEdit);
                    physicians.RemoveAt(index);
                    physicians.Insert(index, fromServer);
                }
                else
                {
                    physicians.Add(fromServer);
                }
            }

            return fromServer;
        }

        public Physician? Delete(int id)
        {

            var payload = new WebRequestHandler().Delete($"/Physician/{id}").Result;
            if (string.IsNullOrWhiteSpace(payload) || payload == "ERROR") return null;

            var physicianToDelete = physicians
                .Where(p => p != null)
                .FirstOrDefault(p => p!.Id == id);

            if (physicianToDelete != null)
            {
                physicians.Remove(physicianToDelete);
            }

            var deleted = JsonConvert.DeserializeObject<Physician>(payload);
            return deleted ?? physicianToDelete;
        }
    }
}
