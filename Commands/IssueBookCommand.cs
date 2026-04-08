namespace LibraryApplication.Commands
{
    public class IssueBookCommand
    {
        public Guid UserId { get; set; }
        public Guid BookId { get; set; }    
    }
}
