using GestionEmpleados_Razor.Data;
using GestionEmpleados_Razor.Models;
using GestionEmpleados_Razor.Pages.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionEmpleados_Razor.Pages.Employees
{
    [FilterAuth]
    public class EditModel : PageModel
    {
        private readonly AppDbContext _context;

        public EditModel(AppDbContext context)
        {
            _context = context;
        }
        [BindProperty]
        public Empleado Empleado { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Empleado = await _context.Empleados.FindAsync(id);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            _context.Attach(Empleado).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
