using GestionEmpleados_Razor.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace GestionEmpleados_Razor.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly AppDbContext _appDbContext;
        public LoginModel(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
        [BindProperty]
        public string Username { get; set; }
        [BindProperty]
        public string Password { get; set; }
        public string ErrorMessage { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _appDbContext.Usuarios
                .FirstOrDefaultAsync(u => u.Username == Username && u.Password == Password);

            if (user == null)
            {
                ErrorMessage = "Nombre de usuario o contraseña incorrectos.";
                return Page();
            }

            HttpContext.Session.SetString("Username", user.Username);
            return RedirectToPage("/Employees/Index");
        }

    }
}
