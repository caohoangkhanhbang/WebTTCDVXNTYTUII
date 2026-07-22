using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using TTCDVXNTYTUII.API.Business;
using TTCDVXNTYTUII.API.Models;
using TTCDVXNTYTUII.API.Services;

namespace TTCDVXNTYTUII.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NangLucXetNghiemController(IConnectionService connectionService, IManipulationDB manipulationDB) : ControllerBase
    {
        private readonly IConnectionService _connectionService = connectionService;
        private readonly IManipulationDB _manipulationDB = manipulationDB;

        [HttpGet]
        [Route("nang-luc-xet-nghiem")]
        public async Task<IActionResult> GetNangLucXetNghiem()
        {
            string connect = _connectionService.GetConnectionString();
            var result = new List<object>();

            // Dùng 'using' để tự động đóng và giải phóng kết nối ngay cả khi có lỗi xảy ra
            using (SqlConnection con = new SqlConnection(connect))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT id, TenNangLuc, HinhAnh FROM NangLucXetNghiem", con))
                {
                    await con.OpenAsync(); // Nên dùng Async cho mượt mà
                    using (SqlDataReader read = await cmd.ExecuteReaderAsync())
                    {
                        while (await read.ReadAsync())
                        {
                            result.Add(new
                            {
                                id = read["id"],
                                TenNangLuc = read["TenNangLuc"]?.ToString() ?? String.Empty,
                                HinhAnh = read["HinhAnh"]?.ToString() ?? String.Empty
                            });
                        }
                    }
                }
            }

            return Ok(result);
        }

        [HttpGet]
        [Route("hoat-dong-noi-bat")]
        public async Task<IActionResult> getHoatDongNoiBat()
        {
            string connect = _connectionService.GetConnectionString();
            var result = new List<object>();
            using (SqlConnection con = new SqlConnection(connect))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT id, TenTin, MoTa, HinhAnh, NgayTao FROM Tin", con))
                {
                    await con.OpenAsync();
                    using (SqlDataReader read = await cmd.ExecuteReaderAsync())
                    {
                        while (await read.ReadAsync())
                        {
                            result.Add(new
                            {
                                id = read["id"],
                                TenTin = read["TenTin"]?.ToString() ?? string.Empty,
                                MoTa = read["MoTa"]?.ToString() ?? string.Empty,
                                HinhAnh = read["HinhAnh"]?.ToString() ?? string.Empty,
                                NgayTao = read["NgayTao"]?.ToString() ?? string.Empty,
                            });
                        }
                    }
                }
            }
            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateTin([FromForm] Tin tin, IFormFile file){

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
            catch(Exception ex)
            {
                return StatusCode(500, $"Lỗi! {ex.Message}");
            }
        }




    }
}
