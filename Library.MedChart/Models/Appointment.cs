namespace Library.MedChart.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public Patient? Patient { get; set; }
        public int PhysicianId { get; set; }
        public Physician? Physician { get; set; }
        public int Hour { get; set; }
        public int Minute { get; set; }

        public string? ampm { get; set; }
        public string? Day { get; set; }

        public override string ToString()
        {
            return $"{Id}. {Patient?.Name} with Dr. {Physician?.Name} at {Hour:D2}:{Minute:D2} {ampm} on {Day}";
        }
    }
}
