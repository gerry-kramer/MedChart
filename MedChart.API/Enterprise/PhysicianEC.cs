using Library.MedChart.Models;
using MedChart.API.Database;

namespace MedChart.API.Enterprise
{
    public class PhysicianEC
    {
        public List<Physician> GetPhysicians()
        {
            return FakeDatabase.Physicians;
        }

        public Physician? GetById(int id)
        {
            return FakeDatabase.Physicians.FirstOrDefault(p => p.Id == id);
        }

        public Physician? Delete(int id)
        {
            var found = GetById(id);
            if (found == null) return null;

            FakeDatabase.Physicians.Remove(found);
            return found;
        }

        public Physician? AddOrUpdate(Physician physician)
        {
            if (physician == null)
            {
                return null;
            }

            if (physician.Id <= 0) // assign Id and add
            {
                var maxId = FakeDatabase.Physicians.Any()
                    ? FakeDatabase.Physicians.Max(p => p.Id)
                    : 0;

                physician.Id = maxId + 1;
                FakeDatabase.Physicians.Add(physician);
            }
            else // update existing and replace in list
            {
                var physicianToEdit = FakeDatabase.Physicians
                    .FirstOrDefault(p => p.Id == physician.Id);

                if (physicianToEdit != null)
                {
                    var index = FakeDatabase.Physicians.IndexOf(physicianToEdit);
                    FakeDatabase.Physicians.RemoveAt(index);
                    FakeDatabase.Physicians.Insert(index, physician);
                }
                // else: do nothing
            }

            return physician;
        }
        
        public List<Physician> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return FakeDatabase.Physicians;

            query = query.Trim();

            return FakeDatabase.Physicians.Where(p =>
                (!string.IsNullOrWhiteSpace(p.Name) &&
                 p.Name.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrWhiteSpace(p.LicenceNumber) &&
                 p.LicenceNumber.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrWhiteSpace(p.Specializations) &&
                 p.Specializations.Contains(query, StringComparison.OrdinalIgnoreCase)) ||
                p.Id.ToString() == query
            ).ToList();
        }
    }
}
