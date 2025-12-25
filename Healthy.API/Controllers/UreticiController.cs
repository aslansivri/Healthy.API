using Healthy.DALL.Abstract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Healthy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UreticiController : ControllerBase
    {
        private readonly IUreticiRepository _repo;

        public UreticiController(IUreticiRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var ureticiler = _repo.GetUreticiler()
                .Select(u => new { u.UreticiId, u.UreticiAdi })
                .ToList();

            return Ok(ureticiler);
        }
    }
}
