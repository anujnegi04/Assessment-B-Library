using LibraryApplication.Data;
using LibraryApplication.Data.Entities;
using LibraryApplication.Dtos;
using Microsoft.EntityFrameworkCore;

namespace LibraryApplication.Commands
{

    public class IssueBookCommandHandler
    {
        private readonly AppDbContext _context;

        public IssueBookCommandHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IssueBookResponseDto> Handle(IssueBookCommand command)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == command.UserId);

            if (user == null)
                throw new Exception("User not found.");

            var book = await _context.Books
                .FirstOrDefaultAsync(b => b.Id == command.BookId);

            if (book == null)
                throw new Exception("Book not found.");

            if (!book.IsAvailable)
                throw new Exception("Book is not available.");

            var issue = new BookIssue
            {
                Id = Guid.NewGuid(),
                UserId = command.UserId,
                BookId = command.BookId,
                IssuedAt = DateTime.UtcNow
            };

            book.IsAvailable = false;

            var log = new Log
            {
                Id = Guid.NewGuid(),
                Message = $"Book issued. BookId: {command.BookId}, UserId: {command.UserId}",
                CreatedAt = DateTime.UtcNow
            };

            _context.BookIssues.Add(issue);
            _context.Logs.Add(log);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return new IssueBookResponseDto
            {
                IssueId = issue.Id,
                UserId = issue.UserId,
                BookId = issue.BookId,
                IssuedAt = issue.IssuedAt,
                Message = "Book issued successfully."
            };
        }
    }
}
