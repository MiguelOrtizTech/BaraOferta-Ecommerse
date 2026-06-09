using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaraOferta.Shared.Models.DTO.ApplicationUser
{
    public class RegisterDTO
    {
        [Required]
        public string FullName { get; set; }
        [EmailAddress]
        [Required]
        public string Email { get; set; }
        [Required]
        [MinLength(6)]
        public string Password { get; set; }
        [Required]
        [Compare("Password", ErrorMessage ="Las contraseñas no coinciden.")]
        public string PasswordConfirm { get; set; }
        [Required]
        [Phone]
        public string PhoneNumber { get; set; }
    }
}
