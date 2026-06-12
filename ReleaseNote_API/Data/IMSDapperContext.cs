using Microsoft.Data.SqlClient;
using System.Data;

namespace ReleaseNote_API.Data
{
    public class IMSDapperContext
    {
        private readonly IConfiguration _configuration;

        public IMSDapperContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IDbConnection CreateConnection()
        {
            return new SqlConnection(
                _configuration.GetConnectionString("IMSConnection"));
        }
    }
}