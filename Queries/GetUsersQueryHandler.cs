using Dapper;
using LibraryApplication.Data.Entities;
using Microsoft.Data.SqlClient;

namespace LibraryApplication.Queries
{
    public class GetUsersQueryHandler
    {
        private readonly IConfiguration _configuration;

        public GetUsersQueryHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<IEnumerable<User>> Handle(GetUsersQuery query)
        {
            using var connection = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            var sql = @"
                SELECT 
                    Id,
                    Name
                FROM Users
            ";

            var result = await connection.QueryAsync<User>(sql);

            return result;
        }
    }
}
