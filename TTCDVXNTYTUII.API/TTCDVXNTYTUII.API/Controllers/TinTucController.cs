using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TTCDVXNTYTUII.API.Business;
using TTCDVXNTYTUII.API.Models;
using TTCDVXNTYTUII.API.Services;

namespace TTCDVXNTYTUII.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TinTucController(IConnectionService connectionService, IManipulationDB manipulationDB) : ControllerBase
    {
        private readonly IConnectionService _connectionService = connectionService;
        private readonly IManipulationDB _manipulationDB = manipulationDB;

        [HttpGet]
        public async Task<IActionResult> GetTin()
        {
            string connect = _connectionService.GetConnectionString();
            BTinTuc bus = new BTinTuc();
            var result = await bus.GetTin(connect);
            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateTin([FromForm] Tin tin, IFormFile file)
        {

            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                BNangLucXetNghiem bus = new BNangLucXetNghiem();
                string fileName = await bus.SaveImage(file);
                var itemTin = new Dictionary<string, object?>()
                {
                    {"TenTin", tin.TenTin },
                    {"MoTa", tin.MoTa },
                    {"HinhAnh", fileName },
                    {"NgayTao", DateTime.Now }
                };
                bool result = await _manipulationDB.InsertDynamicAsync(_connectionService.GetConnectionString(), "Tin", itemTin);
                if (!result)
                    return StatusCode(500, "Lỗi khi thêm tin mới");
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi! {ex.Message}");
            }


        }
    }
}
