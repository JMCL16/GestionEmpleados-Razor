using GestionEmpleados_Razor.Data;
using GestionEmpleados_Razor.Models;
using GestionEmpleados_Razor.Pages.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionEmpleados_Razor.Pages.Employees
{
    [FilterAuth]
    public class DeleteModel : PageModel
    {
        private readonly AppDbContext _context;

        public DeleteModel(AppDbContext context)
        {
            _context = context;
        }

        public Empleado Empleado { get; set; }

        public async Task OnGetAsync(int id)
        {
            Empleado = await _context.Empleados.FindAsync(id);
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var emp = await _context.Empleados.FindAsync(id);
            _context.Empleados.Remove(emp);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
