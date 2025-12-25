
using Healthy.Core.Abstract;
using Healthy.DALL.Abstract;
using Healthy.DTO.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;


namespace Healthy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class UyeController : ControllerBase
    {

        readonly IUyeRepository _repo;
        public UyeController(IUyeRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult GetUye()
        {
            var uye = _repo.GetAll();

            return Ok(uye);
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginnRequest request)
        {
            var uye = _repo.Login(request.Email, request.Password);

            if (uye == null)
            {
                return Unauthorized(new { message = "E-posta veya şifre hatalı" });
            }

            return Ok(new { message = "Giriş başarılı", uye });
        }




        [HttpPost("register")]
        public IActionResult Register([FromBody] UyeDTO dto)
        {
            
            var mevcutUye = _repo.Login(dto.MailAdresi, dto.UyeSifre);
            if (mevcutUye != null)
            {
                return BadRequest(new { message = "Bu e-posta zaten kayıtlı!" });
            }

            var kaydedilenUye = _repo.Register(dto);

            return Ok(new { message = "Kayıt başarılı", uye = kaydedilenUye });
        }
    }
}
