namespace Library.MedChart.Models
{
    public class Physician
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? LicenceNumber { get; set; }
        public string? GraduationDate { get; set; }
        public string? Specializations { get; set; }

        public override string ToString()
        {
            return $"{Id}. {Name} - {LicenceNumber} | {GraduationDate} | {Specializations}";
        }
    }
}
