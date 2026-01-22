using System.ComponentModel.DataAnnotations;

namespace Szekely_Izolda_Proiect.Models
{
    public class Appointment
    {
        public int ID { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public int SalonID { get; set; }
        public Salon? Salon { get; set; }

        [Required]
        public int ServiceID { get; set; }
        public Service? Service { get; set; }

        [Required]
        public int ClientID { get; set; }
        public Client? Client { get; set; }

        [StringLength(300)]
        public string Notes { get; set; } = string.Empty;
    }
}

