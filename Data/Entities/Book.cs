namespace LibraryApplication.Data.Entities
{
    public class Book
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public bool IsAvailable { get; set; }

    }
}
