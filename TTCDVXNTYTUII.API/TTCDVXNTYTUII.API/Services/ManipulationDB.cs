using System.Collections;
using System.Data.SqlClient;

namespace TTCDVXNTYTUII.API.Services
{
    public class ManipulationDB:IManipulationDB
    {
        public async Task<bool> InsertDynamicAsync(
        string connectionString,
        string tableName,
        Dictionary<string, object?> data)
        {
            if (string.IsNullOrWhiteSpace(tableName))
                throw new ArgumentNullException(nameof(tableName), "Tên bảng không được để trống.");

            if (data == null || data.Count == 0)
                throw new ArgumentException("Dictionary dữ liệu không được rỗng.", nameof(data));

            var columnNames = string.Join(", ", data.Keys.Select(k => $"[{k}]"));

            var paramNames = string.Join(", ", data.Keys.Select(k => $"@{k}"));

            string query = $"INSERT INTO [{tableName}] ({columnNames}) VALUES ({paramNames});";

            await using (var connection = new SqlConnection(connectionString))
            {
                await using (var command = new SqlCommand(query, connection))
                {
                    foreach (var item in data)
                    {
                        object parameterValue = item.Value ?? DBNull.Value;
                        command.Parameters.AddWithValue($"@{item.Key}", parameterValue);
                    }

                    await connection.OpenAsync();
                    int rowsAffected = await command.ExecuteNonQueryAsync();

                    return rowsAffected > 0;
                }
            }
        }

        public async Task<bool> UpdateDynamicAsync(
        string connectionString,
        string tableName,
        Dictionary<string, object?> dataToUpdate,
        Dictionary<string, object?> whereConditions)
        {
            if (string.IsNullOrWhiteSpace(tableName))
                throw new ArgumentNullException(nameof(tableName), "Tên bảng không được để rỗng.");

            if (dataToUpdate == null || dataToUpdate.Count == 0)
                throw new ArgumentException("Dữ liệu cập nhật (SET) không được rỗng.", nameof(dataToUpdate));

            if (whereConditions == null || whereConditions.Count == 0)
                throw new ArgumentException("Điều kiện (WHERE) không được rỗng để tránh UPDATE toàn bộ bảng!", nameof(whereConditions));

            var setClauses = dataToUpdate.Keys.Select(k => $"[{k}] = @set_{k}");
            string setQuery = string.Join(", ", setClauses);

            var whereClauses = whereConditions.Keys.Select(k => $"[{k}] = @where_{k}");
            string whereQuery = string.Join(" AND ", whereClauses);

            string query = $"UPDATE [{tableName}] SET {setQuery} WHERE {whereQuery};";

            await using (var connection = new SqlConnection(connectionString))
            {
                await using (var command = new SqlCommand(query, connection))
                {
                    foreach (var item in dataToUpdate)
                    {
                        object parameterValue = item.Value ?? DBNull.Value;
                        command.Parameters.AddWithValue($"@set_{item.Key}", parameterValue);
                    }

                    foreach (var item in whereConditions)
                    {
                        object parameterValue = item.Value ?? DBNull.Value;
                        command.Parameters.AddWithValue($"@where_{item.Key}", parameterValue);
                    }

                    await connection.OpenAsync();
                    int rowsAffected = await command.ExecuteNonQueryAsync();

                    return rowsAffected > 0;
                }
            }
        }
    }
}
