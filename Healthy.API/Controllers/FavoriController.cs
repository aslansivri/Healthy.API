using Healthy.DALL.Abstract;
using Healthy.DTO.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Healthy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FavoriController : ControllerBase
    {
        private readonly IFavoriRepository _favoriService;

        public FavoriController(IFavoriRepository repo)
        {
            _favoriService = repo;
        }
        
        [HttpPost("EkleFavori")]
        public async Task<IActionResult> EkleFavori([FromBody] FavoriEkleDTO favoriDto)
        {
            if (favoriDto == null || favoriDto.KullaniciId <= 0 || favoriDto.UrunId <= 0)
            {
                return BadRequest("Geçersiz veri.");
            }

            bool sonuc = await _favoriService.EkleFavoriAsync(favoriDto.KullaniciId, favoriDto.UrunId);
            if (sonuc)
            {
                return Ok(new { message = "Favori başarıyla eklendi!" });
            }

            return BadRequest("Favori eklenirken hata oluştu.");
        }

        [HttpGet("GetFavoriUrunler/{kullaniciId}")]
        public async Task<IActionResult> GetFavoriUrunler(int kullaniciId)
        {
            var favoriUrunler = await _favoriService.GetFavoriUrunlerAsync(kullaniciId);
            if (favoriUrunler == null || !favoriUrunler.Any())
            {
                return NotFound("Favori listenizde ürün bulunmamaktadır.");
            }
            return Ok(favoriUrunler);
        }

        [HttpDelete("SilFavori")]
        public async Task<IActionResult> SilFavori(int kullaniciId, int urunId)
        {
            var sonuc = await _favoriService.SilFavoriAsync(kullaniciId, urunId);
            if (sonuc)
            {
                return Ok("Ürün favorilerden çıkarıldı.");
            }
            return BadRequest("Favoriden çıkarma işlemi başarısız oldu.");
        }
    }
}
