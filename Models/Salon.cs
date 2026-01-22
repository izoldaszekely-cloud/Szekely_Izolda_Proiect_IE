using System.ComponentModel.DataAnnotations;

namespace Szekely_Izolda_Proiect.Models
{
    public class Salon
    {
        public int ID { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        public ICollection<Service>? Services { get; set; }
        public ICollection<Appointment>? Appointments { get; set; }
    }
}

