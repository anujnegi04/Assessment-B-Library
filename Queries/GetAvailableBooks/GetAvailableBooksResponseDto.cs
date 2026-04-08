namespace LibraryApplication.Queries.GetAvailableBooks
{
    public class GetAvailableBooksResponseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
    }
}
