using Dapper;
using Microsoft.Data.SqlClient;

namespace LibraryApplication.Queries.GetAvailableBooks
{
    public class GetAvailableBooksQueryHandler
    {
        private readonly IConfiguration _configuration;

        public GetAvailableBooksQueryHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<IEnumerable<GetAvailableBooksResponseDto>> Handle(GetAvailableBooksQuery query)
        {
            using var connection = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            var sql = @"
                SELECT
                    Id,
                    Title,
                    IsAvailable
                FROM Books
                WHERE IsAvailable = 1
                ORDER BY Title
            ";

            var result = await connection.QueryAsync<GetAvailableBooksResponseDto>(sql);

            return result;
        }
    }
}

