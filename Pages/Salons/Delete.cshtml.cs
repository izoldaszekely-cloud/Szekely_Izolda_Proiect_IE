using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Szekely_Izolda_Proiect.Data;
using Szekely_Izolda_Proiect.Models;

namespace Szekely_Izolda_Proiect.Pages.Salons
{
    public class DeleteModel : PageModel
    {
        private readonly Szekely_Izolda_Proiect.Data.SalonContext _context;

        public DeleteModel(Szekely_Izolda_Proiect.Data.SalonContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Salon Salon { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var salon = await _context.Salons.FirstOrDefaultAsync(m => m.ID == id);

            if (salon is not null)
            {
                Salon = salon;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var salon = await _context.Salons.FindAsync(id);
            if (salon != null)
            {
                Salon = salon;
                _context.Salons.Remove(Salon);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
