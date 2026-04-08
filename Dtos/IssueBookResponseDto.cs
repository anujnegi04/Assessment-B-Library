namespace LibraryApplication.Dtos
{
    public class IssueBookResponseDto
    {
        public Guid IssueId { get; set; }
        public Guid UserId { get; set; }
        public Guid BookId { get; set; }
        public DateTime IssuedAt { get; set; }
        public string Message { get; set; }
    }
}
