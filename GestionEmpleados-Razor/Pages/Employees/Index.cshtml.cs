using GestionEmpleados_Razor.Data;
using GestionEmpleados_Razor.Models;
using GestionEmpleados_Razor.Pages.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GestionEmpleados_Razor.Pages.Employees
{
    [FilterAuth]
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _appDbContext;
        public IndexModel(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        [BindProperty]
        public List<Empleado> Empleados { get; set; }
        public async Task OnGetAsync()
        {
            Empleados = await _appDbContext.Empleados.ToListAsync();
        }
    }
}
