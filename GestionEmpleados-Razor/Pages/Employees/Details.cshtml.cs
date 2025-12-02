using GestionEmpleados_Razor.Data;
using GestionEmpleados_Razor.Models;
using GestionEmpleados_Razor.Pages.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionEmpleados_Razor.Pages.Employees
{
    [FilterAuth]
    public class DetailsModel : PageModel
    {
        private readonly AppDbContext _context;

        public DetailsModel(AppDbContext context)
        {
            _context = context;
        }

        public Empleado Empleado { get; set; }

        public async Task OnGetAsync(int id)
        {
            Empleado = await _context.Empleados.FindAsync(id);
        }
    }
}
