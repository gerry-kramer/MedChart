using Library.MedChart.Models;
using System.Reflection.Metadata;

namespace MedChart.API.Database
{
    public class FakeDatabase
    {
        public static List<Physician> Physicians = new List<Physician>
        {
            new Physician{Name = "Dr. One", LicenceNumber="11111", Id=1},
            new Physician{Name = "Dr. Two", LicenceNumber="22222", Id=2},
            new Physician{Name = "Dr. Three", LicenceNumber="33333", Id=3}
        };
    }
}
