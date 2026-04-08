using LibraryApplication.Data.Entities;

namespace LibraryApplication.Data
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (!context.Books.Any())
            {
                var books = new List<Book>
                {
                    new Book
                    {
                        Id = Guid.NewGuid(),
                        Title = "Let Us C",
                        IsAvailable = true
                    },
                    new Book
                    {
                        Id = Guid.NewGuid(),
                        Title = "Design Patterns",
                        IsAvailable = true
                    },
                    new Book
                    {
                        Id = Guid.NewGuid(),
                        Title = "Microservices Book",
                        IsAvailable = true
                    }
                };

                context.Books.AddRange(books);
            }

            if (!context.Users.Any())
            {
                var users = new List<User>
                {
                    new User
                    {
                        Id = Guid.NewGuid(),
                        Name = "John Doe"
                    },
                    new User
                    {
                        Id = Guid.NewGuid(),
                        Name = "Jane Smith"
                    }
                };

                context.Users.AddRange(users);
            }

            await context.SaveChangesAsync();
        }
    }
}
