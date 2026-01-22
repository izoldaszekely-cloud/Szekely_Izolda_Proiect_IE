using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Szekely_Izolda_Proiect.Data;
using Szekely_Izolda_Proiect.Models;

namespace Szekely_Izolda_Proiect.Pages.Appointments
{
    public class CreateModel : PageModel
    {
        private readonly SalonContext _context;

        public CreateModel(SalonContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Appointment Appointment { get; set; } = default!;

        public IActionResult OnGet()
        {
            ViewData["SalonID"] = new SelectList(_context.Salons, "ID", "Name");
            ViewData["ServiceID"] = new SelectList(_context.Services, "ID", "Name");
            ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "Name");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ViewData["SalonID"] = new SelectList(_context.Salons, "ID", "Name");
                ViewData["ServiceID"] = new SelectList(_context.Services, "ID", "Name");
                ViewData["ClientID"] = new SelectList(_context.Clients, "ID", "Name");
                return Page();
            }

            _context.Appointments.Add(Appointment);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}

