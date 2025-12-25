using Healthy.DALL.Abstract;
using Healthy.DTO.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Healthy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KaraListeController : ControllerBase
    {
        private readonly IKaraListeRepository _karaListeService;

        public KaraListeController(IKaraListeRepository karaListeService)
        {
            _karaListeService = karaListeService;
        }

        
        [HttpGet("GetKaraListe/{kullaniciId}")]
        public async Task<IActionResult> GetKaraListe(int kullaniciId)
        {
            var karaListe = await _karaListeService.GetKaraListeAsync(kullaniciId);
            if (karaListe == null || !karaListe.Any())
            {
                return NotFound("Kara listenizde ürün bulunmamaktadır.");
            }
            return Ok(karaListe);
        }

        
        [HttpPost("EkleKaraListe")]
        public async Task<IActionResult> EkleKaraListe(KaraListeEkleDTO karaListeDto)
        {
            if (karaListeDto == null || karaListeDto.KullaniciId == 0 || karaListeDto.UrunId == 0)
            {
                return BadRequest("Geçersiz istek.");
            }

            await _karaListeService.EkleKaraListeAsync(karaListeDto.KullaniciId, karaListeDto.UrunId);
            return Ok("Ürün kara listeye eklendi.");
        }

        
        [HttpDelete("SilKaraListe")]
        public async Task<IActionResult> SilKaraListe(int kullaniciId, int urunId)
        {
            var silindiMi = await _karaListeService.SilKaraListeAsync(kullaniciId, urunId);
            if (!silindiMi)
            {
                return NotFound("Ürün kara listede bulunamadı.");
            }
            return Ok("Ürün kara listeden silindi.");
        }
    }
}
