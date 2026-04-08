namespace LibraryApplication.Queries.GetIssuedBooks
{
    public class GetIssuedBookResponseDto
    {
        public Guid IssueId { get; set; }
        public Guid BookId { get; set; }
        public string BookTitle { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public DateTime IssuedAt { get; set; }
    }
}
