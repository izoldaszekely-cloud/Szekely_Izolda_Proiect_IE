using System.ComponentModel.DataAnnotations;

namespace Szekely_Izolda_Proiect.Models
{
    public class Service
    {
        public int ID { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(0, 10000)]
        public decimal Price { get; set; }

        [Range(1, 600)]
        public int DurationMinutes { get; set; }

        [Required]
        public int SalonID { get; set; }

        public Salon? Salon { get; set; }

        public ICollection<Appointment>? Appointments { get; set; }
    }
}

