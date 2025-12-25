using Healthy.DALL.Abstract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Healthy.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IcerikController : ControllerBase
    {
        private readonly IIcerikRepository _repo;

        public IcerikController(IIcerikRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var icerikler = await _repo.GetAllIceriklerAsync();
            return Ok(icerikler);
        }
    }
}
