namespace LibraryApplication.Data.Entities
{
    public class BookIssue
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid BookId { get; set; }
        public DateTime IssuedAt { get; set; }

    }
}
