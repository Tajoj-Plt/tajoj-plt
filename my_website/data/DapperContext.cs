using System.Data;
using Microsoft.Data.SqlClient;

namespace my_website.data
{
public class DapperContext
{
    private readonly IConfiguration _connectionString;

    public DapperContext(IConfiguration configuration)
    {
        _connectionString = configuration;
    }

    public IDbConnection CreateConnection()
        => new SqlConnection(_connectionString.GetConnectionString("DefaultConnection"));

        
}

}