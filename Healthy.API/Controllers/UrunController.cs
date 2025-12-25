using Healthy.DALL.Abstract;
using Healthy.DALL.Concrete;
using Healthy.DTO.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Healthy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UrunController : ControllerBase
    {
        private readonly IUrunRepository _repo;

        public UrunController(IUrunRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult GetUrunler()
        {
            var urunler = _repo.GetUrunler();
            return Ok(urunler);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUrunDetay(int id)
        {
            var urun = await _repo.GetUrunDetayAsync(id);
            if (urun == null)
            {
                return NotFound();
            }
            return Ok(urun);
        }

        [HttpPost("Ekle")]
        public async Task<IActionResult> Ekle([FromBody] UrunEkleDTO urunDto)
        {
            try
            {
                int urunId = await _repo.EkleUrunAsync(urunDto);

                return Ok(new { UrunId = urunId, Message = "Ürün başarıyla eklendi. İçerik eklemek için ayrı bir istekte bulunun." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }


        //[HttpPost("EkleTekIcerik")]
        //public async Task<IActionResult> EkleTekIcerik(int urunId, int icerikId)
        //{
        //    try
        //    {
        //        bool sonuc = await _repo.EkleTekIcerikAsync(urunId, icerikId);
        //        return sonuc ? Ok("İçerik başarıyla eklendi.") : BadRequest("İçerik eklenemedi.");
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex.Message);
        //    }
        //}

        [HttpPost("EkleUrunVeIcerik")]
        public async Task<IActionResult> EkleUrunVeIcerik([FromBody] UrunEkleDTO urunDto)
        {
            try
            {
                if (urunDto == null)
                {
                    return BadRequest("Geçersiz veri gönderildi.");
                }

                var sonuc = await _repo.EkleUrunVeIcerikAsync(urunDto);

                if (sonuc)
                {
                    return Ok("Ürün ve içerikleri başarıyla eklendi.");
                }
                else
                {
                    return StatusCode(500, "Ürün eklenirken hata oluştu.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"Hata oluştu: {ex.Message}");
            }
        }
    }
}
