using Dapper;
using LibraryApplication.Data.Entities;
using Microsoft.Data.SqlClient;

namespace LibraryApplication.Queries
{
    public class GetBooksQueryHandler
    {
        private readonly IConfiguration _configuration;

        public GetBooksQueryHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<IEnumerable<Book>> Handle(GetBooksQuery query)
        {
            using var connection = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            var sql = @"
                SELECT 
                    Id,
                    Title,
                    IsAvailable
                FROM Books
            ";

            var result = await connection.QueryAsync<Book>(sql);

            return result;
        }
    }
}
