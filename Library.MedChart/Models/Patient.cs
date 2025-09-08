namespace Library.MedChart.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? DateOfBirth { get; set; }
        public string? Address { get; set; }
        public string? Race { get; set; }
        public string? Gender { get; set; }
        public string? Diagnoses { get; set; }
        public string? Prescriptions { get; set; }
        public override string ToString()
        {
            return $"{Id}. {Name} - {DateOfBirth} | {Address} | {Race} | {Gender}";
        }
    }
}
