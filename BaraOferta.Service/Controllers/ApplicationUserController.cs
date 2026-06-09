using System.Security.Claims;
using BaraOferta.Service.Data;
using BaraOferta.Shared.Models.DTO.ApplicationUser;
using BaraOferta.Shared.Wrappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BaraOferta.Service.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicationUserController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ApplicationUserController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet("profile")]
        public async Task<ActionResult<ResponseAPI<ApplicationUserDTO>>> GetProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return NotFound();
            }

            var data = new ApplicationUserDTO
            {
                Id = userId,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber
            };

            return new ResponseAPI<ApplicationUserDTO>(data, "Usuario encontrado", 200);


        }
        [HttpPut("profile")]
        public async Task<ActionResult<ResponseAPI<ApplicationUserUpdateDTO>>> UpdateProfile(ApplicationUserUpdateDTO update)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return new ResponseAPI<ApplicationUserUpdateDTO>("El usuario no fue encontrado", 400, false);
            }

            if (!string.IsNullOrWhiteSpace(update.Email))
                user.Email = update.Email;

            if (!string.IsNullOrWhiteSpace(update.PhoneNumber))
                user.PhoneNumber = update.PhoneNumber;

            if (!string.IsNullOrWhiteSpace(update.FullName))
                user.FullName = update.FullName;

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                return new ResponseAPI<ApplicationUserUpdateDTO>("Ocurrió un error al actualizar los datos", 400, false);
            }

            return new ResponseAPI<ApplicationUserUpdateDTO>("Usuario actualizado correctamente", 200, true);
        }
    }
    }
