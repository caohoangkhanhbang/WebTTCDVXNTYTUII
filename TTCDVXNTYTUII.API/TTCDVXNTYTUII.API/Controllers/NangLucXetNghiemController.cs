using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using TTCDVXNTYTUII.API.Services;

namespace TTCDVXNTYTUII.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NangLucXetNghiemController(IConnectionService connectionService) : ControllerBase
    {
        private readonly IConnectionService _connectionService = connectionService;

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
    }
}
