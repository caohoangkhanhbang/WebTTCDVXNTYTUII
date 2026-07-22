namespace TTCDVXNTYTUII.API.Services
{
    public interface IManipulationDB
    {
        Task<bool> InsertDynamicAsync(
            string connectionString,
            string tableName,
            Dictionary<string, object?> data);
        Task<bool> UpdateDynamicAsync(
        string connectionString,
        string tableName,
        Dictionary<string, object?> dataToUpdate,
        Dictionary<string, object?> whereConditions);
    }
}
