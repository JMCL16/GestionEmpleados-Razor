using GestionEmpleados_Razor.Data;
using GestionEmpleados_Razor.Models;
using GestionEmpleados_Razor.Pages.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GestionEmpleados_Razor.Pages.Employees
{
    [FilterAuth]
    public class CreateModel : PageModel
    {
        private readonly AppDbContext _appDbContext;
        public CreateModel(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [BindProperty]
        public Empleado Empleado { get; set; }
        public void OnGet()
        {
        }
        public async Task<IActionResult> OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            _appDbContext.Empleados.Add(Empleado);
            await _appDbContext.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
