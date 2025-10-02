using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProyectoWeb.Datos;
using ProyectoWeb.Models;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoWeb.Pages.Login
{
    public class LoginModel : PageModel
    {
        private readonly Contexto _context;

        public LoginModel(Contexto context)
        {
            _context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ErrorMessage { get; set; }
        public string SuccessMessage { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "El usuario es obligatorio")]
            public string Usuario { get; set; }

            [Required(ErrorMessage = "La contraseña es obligatoria")]
            [DataType(DataType.Password)]
            public string Contraseña { get; set; }

            public bool Recordarme { get; set; }
        }

        // 🔹 LOGIN
        public async Task<IActionResult> OnPostLoginAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var user = _context.Usuarios.FirstOrDefault(u => u.UsuarioNombre == Input.Usuario);

            if (user == null || !VerificarContraseña(Input.Contraseña, user.ContraseñaHash))
            {
                ErrorMessage = "Usuario o contraseña incorrectos";
                return Page();
            }

            // Crear claims
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.UsuarioNombre),
                new Claim("UsuarioId", user.Id.ToString())
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = Input.Recordarme,
                ExpiresUtc = Input.Recordarme ? System.DateTimeOffset.UtcNow.AddDays(7) : null
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);

            return RedirectToPage("/Privado/Index");
        }

        // 🔹 REGISTRO
        public IActionResult OnPostRegister()
        {
            if (!ModelState.IsValid)
                return Page();

            if (_context.Usuarios.Any(u => u.UsuarioNombre == Input.Usuario))
            {
                ErrorMessage = "El usuario ya existe";
                return Page();
            }

            var user = new Usuario
            {
                UsuarioNombre = Input.Usuario,
                ContraseñaHash = HashearContraseña(Input.Contraseña)
            };

            _context.Usuarios.Add(user);
            _context.SaveChanges();

            SuccessMessage = "Usuario registrado correctamente";

            Input.Usuario = string.Empty;
            Input.Contraseña = string.Empty;

            return Page();
        }

        // 🔹 HASH
        private string HashearContraseña(string contraseña)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(contraseña);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        private bool VerificarContraseña(string contraseña, string hash)
        {
            return HashearContraseña(contraseña) == hash;
        }
    }
}
