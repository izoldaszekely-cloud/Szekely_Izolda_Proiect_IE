using Microsoft.EntityFrameworkCore;
using Szekely_Izolda_Proiect.Models;

namespace Szekely_Izolda_Proiect.Data
{
    public class SalonContext : DbContext
    {
        public SalonContext(DbContextOptions<SalonContext> options)
            : base(options)
        {
        }

        public DbSet<Salon> Salons { get; set; } = default!;
        public DbSet<Service> Services { get; set; } = default!;
        public DbSet<Client> Clients { get; set; } = default!;
        public DbSet<Appointment> Appointments { get; set; } = default!;
    }
}

