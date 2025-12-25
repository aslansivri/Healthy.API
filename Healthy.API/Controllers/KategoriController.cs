using Healthy.DALL.Abstract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Healthy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KategoriController : ControllerBase
    {
        private readonly IKategoriRepository _repo;

        public KategoriController(IKategoriRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var kategoriler = _repo.GetKategoriler()
                .Select(k => new { k.KategoriId, k.KategoriAdi })
                .ToList();

            return Ok(kategoriler);
        }
    }
}
