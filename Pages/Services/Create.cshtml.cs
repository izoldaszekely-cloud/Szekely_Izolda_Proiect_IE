using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Szekely_Izolda_Proiect.Data;
using Szekely_Izolda_Proiect.Models;

namespace Szekely_Izolda_Proiect.Pages.Services
{
    public class CreateModel : PageModel
    {
        private readonly Szekely_Izolda_Proiect.Data.SalonContext _context;

        public CreateModel(Szekely_Izolda_Proiect.Data.SalonContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
        ViewData["SalonID"] = new SelectList(_context.Salons, "ID", "ID");
            return Page();
        }

        [BindProperty]
        public Service Service { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Services.Add(Service);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
