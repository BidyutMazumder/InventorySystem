namespace InventorySystem.Infrastructure.Persistence.Context;

public class DapperContext
{
    private readonly string _connectionString = Environment.GetEnvironmentVariable("InventorySystemConnectionString");
    public IDbConnection CreateConnection()
        => new SqlConnection(_connectionString);
}
