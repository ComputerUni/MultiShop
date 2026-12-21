using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MultiShop.IdentityServer.Dtos;
using MultiShop.IdentityServer.Models;

namespace MultiShop.IdentityServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistersController(UserManager<ApplicationUser> _userManager) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> UserRegister(UserRegisterDto dto)
        {
            var values = new ApplicationUser()
            {
                UserName = dto.Username,
                Email = dto.Email,
                Name = dto.Name,
                Surname = dto.Surname,
            };

            var result = await _userManager.CreateAsync(values, dto.Password);
            if (result.Succeeded)
            {
                return Ok("Kullanıcı başarıyla eklendi.");
            }
            else
            {
                return Ok("Bir hata oluştu tekrar deneyiniz.");
            }
        }
    }
}
