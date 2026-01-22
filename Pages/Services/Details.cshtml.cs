using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Szekely_Izolda_Proiect.Data;
using Szekely_Izolda_Proiect.Models;

namespace Szekely_Izolda_Proiect.Pages.Services
{
    public class DetailsModel : PageModel
    {
        private readonly Szekely_Izolda_Proiect.Data.SalonContext _context;

        public DetailsModel(Szekely_Izolda_Proiect.Data.SalonContext context)
        {
            _context = context;
        }

        public Service Service { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var service = await _context.Services.FirstOrDefaultAsync(m => m.ID == id);

            if (service is not null)
            {
                Service = service;

                return Page();
            }

            return NotFound();
        }
    }
}
