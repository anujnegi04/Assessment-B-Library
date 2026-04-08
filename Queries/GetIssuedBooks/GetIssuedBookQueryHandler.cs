using Dapper;
using Microsoft.Data.SqlClient;

namespace LibraryApplication.Queries.GetIssuedBooks
{
    public class GetIssuedBookQueryHandler
    {
        private readonly IConfiguration _configuration;

        public GetIssuedBookQueryHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<IEnumerable<GetIssuedBookResponseDto>> Handle(GetIssuedBookQuery query)
        {
            using var connection = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            var sql = @"
                SELECT
                    bi.Id AS IssueId,
                    bi.BookId,
                    b.Title AS BookTitle,
                    bi.UserId,
                    u.Name AS UserName,
                    bi.IssuedAt
                FROM BookIssues bi
                INNER JOIN Books b ON bi.BookId = b.Id
                INNER JOIN Users u ON bi.UserId = u.Id
                ORDER BY bi.IssuedAt DESC
            ";

            var result = await connection.QueryAsync<GetIssuedBookResponseDto>(sql);

            return result;
        }
    }
}
