using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Szekely_Izolda_Proiect.Data;
using Szekely_Izolda_Proiect.Models;

namespace Szekely_Izolda_Proiect.Pages.Appointments
{
    public class IndexModel : PageModel
    {
        private readonly Szekely_Izolda_Proiect.Data.SalonContext _context;

        public IndexModel(Szekely_Izolda_Proiect.Data.SalonContext context)
        {
            _context = context;
        }

        public IList<Appointment> Appointment { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Appointment = await _context.Appointments
                .Include(a => a.Client)
                .Include(a => a.Salon)
                .Include(a => a.Service).ToListAsync();
        }
    }
}
