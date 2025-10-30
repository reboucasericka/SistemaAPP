namespace SistemaAPP.Models
{
    public class AppointmentDto
    {
        public int Id { get; set; }
        public string ClientName { get; set; } = "";
        public string ServiceName { get; set; } = "";
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public decimal ServicePrice { get; set; }
        public string Status { get; set; } = "";
    }
}
