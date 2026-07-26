using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace TTCDVXNTYTUII.API.Business
{
    public class BTinTuc
    {
        public async Task<object> GetTin(string connect)
        {
            var result = new List<object>();
            using (SqlConnection con = new SqlConnection(connect))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT id, TenTin, MoTa, NoiDung, HinhAnh, NgayTao, HienThi FROM Tin", con))
                {
                    await con.OpenAsync(); // Nên dùng Async cho mượt mà
                    using (SqlDataReader read = await cmd.ExecuteReaderAsync())
                    {
                        while (await read.ReadAsync())
                        {
                            result.Add(new
                            {
                                id = read["id"],
                                TenTin = read["TenTin"]?.ToString() ?? String.Empty,
                                MoTa = read["MoTa"]?.ToString() ?? String.Empty,
                                NoiDung = read["NoiDung"]?.ToString() ?? String.Empty,
                                HinhAnh = read["HinhAnh"]?.ToString() ?? String.Empty,
                                NgayTao = read["NgayTao"] as DateTime?,
                                HienThi = read["HienThi"] as bool?
                            });
                        }
                    }
                }
            }
            return result;
        }
    }
}
