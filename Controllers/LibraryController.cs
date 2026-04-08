using LibraryApplication.Commands;
using LibraryApplication.Data;
using LibraryApplication.Queries;
using LibraryApplication.Queries.GetAvailableBooks;
using LibraryApplication.Queries.GetIssuedBooks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibraryController : ControllerBase
    {
        private readonly IssueBookCommandHandler _issueBookCommandHandler;
        private readonly GetBooksQueryHandler _getBooksQueryHandler;
        private readonly GetUsersQueryHandler _getUsersQueryHandler;
        private readonly GetIssuedBookQueryHandler _getIssuedBookQueryHandler;
        private readonly GetAvailableBooksQueryHandler _getAvailableBooksQueryHandler;

        public LibraryController(IssueBookCommandHandler issueBookCommandHandler,GetBooksQueryHandler getBooksQueryHandler,GetUsersQueryHandler getUsersQueryHandler,
            GetIssuedBookQueryHandler getIssuedBookQueryHandler, GetAvailableBooksQueryHandler getAvailableBooksQueryHandler)
        {
            _issueBookCommandHandler = issueBookCommandHandler;
            _getBooksQueryHandler = getBooksQueryHandler;
            _getUsersQueryHandler = getUsersQueryHandler;
            _getIssuedBookQueryHandler = getIssuedBookQueryHandler;
            _getAvailableBooksQueryHandler = getAvailableBooksQueryHandler;
        }

        [HttpPost("issue")]
        public async Task<IActionResult> Issue([FromBody] IssueBookCommand command)
        {
            var result = await _issueBookCommandHandler.Handle(command);
            return Ok(result);
        }

        [HttpGet("books")]
        public async Task<IActionResult> GetBooks()
        {
            var result = await _getBooksQueryHandler.Handle(new GetBooksQuery());
            return Ok(result);
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var result = await _getUsersQueryHandler.Handle(new GetUsersQuery());
            return Ok(result);
        }

        [HttpGet("issued")]
        public async Task<IActionResult> GetIssuedBooks()
        {
            var result = await _getIssuedBookQueryHandler.Handle(new GetIssuedBookQuery());
            return Ok(result);
        }

        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableBooks()
        {
            var result = await _getAvailableBooksQueryHandler.Handle(new GetAvailableBooksQuery());
            return Ok(result);
        }
    }
}
