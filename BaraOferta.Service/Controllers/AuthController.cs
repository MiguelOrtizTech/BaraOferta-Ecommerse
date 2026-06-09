using System.Net;
using BaraOferta.Service.Data;
using BaraOferta.Service.Data.Interfaces;
using BaraOferta.Shared.Models.DTO.ApplicationUser;
using BaraOferta.Shared.Wrappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BaraOferta.Service.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly IEmailService _emailService;
        public AuthController(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager, 
            IJwtTokenGenerator jwtTokenGenerator, IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtTokenGenerator = jwtTokenGenerator;
            _emailService = emailService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO registerDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingUser = await _userManager.FindByEmailAsync(registerDTO.Email);
            if (existingUser != null)
            {
                return BadRequest("El correo ya esta registrado");
            }

            var user = new ApplicationUser
            {
                FullName = registerDTO.FullName,
                UserName = registerDTO.Email,
                Email = registerDTO.Email,
                PhoneNumber = registerDTO.PhoneNumber
            };

            var result = await _userManager.CreateAsync(user, registerDTO.Password);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors);
            }

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var encodedToken = WebUtility.UrlEncode(token);

            var confirmationLink = $"http://localhost:5173/confirm-email?Id={user.Id}&token={encodedToken}";
            var templatePath = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates", "ConfirmationEmailTemplate.html");
            var template = await System.IO.File.ReadAllTextAsync(templatePath);
            var htmlMessage = template.Replace("{{LINK}}", confirmationLink);
            await _emailService.SendEmailAsync(user.Email, "Confirma tu cuenta", htmlMessage);



            await _userManager.AddToRoleAsync(user, "user");

            return Ok($"Registro exitoso. Revisa tu correo para confirmar tu cuenta");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO loginDTO)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var user = await _userManager.FindByEmailAsync(loginDTO.Email);
            if (user == null)
            {
                return BadRequest("Credenciales invalidas");
            }
            if (!user.EmailConfirmed)
            {
                return Unauthorized("Tu correo debe estar confirmado para iniciar sesión.");
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, loginDTO.Password, false);
            if (!result.Succeeded)
            {
                return Unauthorized("Credenciales invalidas");
            }

            var roles = await _userManager.GetRolesAsync(user);
            var token = _jwtTokenGenerator.GenerateToken(user, roles.ToList());

            return Ok(new
            {
                Token = token,
                Expiration = DateTime.UtcNow.AddMinutes(60),
                User = new
                {
                    user.FullName,
                    user.Email,
                    user.PhoneNumber,
                    Roles = roles
                }
            }
        );
        }

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail(string Id, string token)
        {
            if (Id == null || token == null)
            {
                return BadRequest("Faltan datos");
            }

            var user = await _userManager.FindByIdAsync(Id);

            if (user == null)
            {
                return BadRequest("No encontrado");
            }

            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
            {
                return Ok("Email confirmado correctamente");
            }

            return BadRequest("No se pudo confirmar el correo del usuario ya que el token no es valido o ha expirado");
        }
        [Authorize]
        [HttpPost("request-change-email")]
        public async Task<IActionResult> RequestChangeEmail([FromBody] ChangeEmailDTO emailDTO)
        {
            if (string.IsNullOrWhiteSpace(emailDTO.Id) || string.IsNullOrWhiteSpace(emailDTO.NewEmail))
            {
                return BadRequest("Datos incompletos");
            }

            var user = await _userManager.FindByIdAsync(emailDTO.Id);
            if (user == null)
            {
                return NotFound("Usuario no encontrado");
            }

            var token = await _userManager.GenerateChangeEmailTokenAsync(user, emailDTO.NewEmail);
            var encodedToken = WebUtility.UrlEncode(token);

            var confirmationLink = $"http://localhost:5173/confirm-change-email?Id={user.Id}&email={emailDTO.NewEmail}&token={encodedToken}";

            var templatePath = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates", "ChangeEmailTemplate.html");
            var template = await System.IO.File.ReadAllTextAsync(templatePath);

            var htmlMessage = template
                .Replace("{{LINK}}", confirmationLink)
                .Replace("{{EMAIL}}", user.Email);

            await _emailService.SendEmailAsync(emailDTO.NewEmail, "Confirmación de cambio de cuenta", htmlMessage);

            return Ok("Email enviado correctamente");
        }

        [HttpGet("confirm-change-email")]
        public async Task<IActionResult> ConfirmChangeEmail(string Id, string newEmail, string token)
        {
            if (string.IsNullOrWhiteSpace(Id) || string.IsNullOrWhiteSpace(newEmail) || string.IsNullOrWhiteSpace(token))
            {
                return BadRequest("Datos incompletos");
            }

            var user = await _userManager.FindByIdAsync(Id);
            if (user == null)
            {
                return NotFound("Usuario no encontrado");
            }

            var result = await _userManager.ChangeEmailAsync(user, newEmail, token);
            if(!result.Succeeded)
            {
                return BadRequest("No se pudo completar la accion");
            }

            return Ok("Cambio de correo realizado exitosamente");
        }

        [HttpDelete("delete-user")]
        public async Task<IActionResult> DeleteUserByEmail(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return NotFound("Usuario no encontrado");

            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok("Usuario eliminado correctamente");
        }



    }
}
