using BigsunAPIProject.DTOs;
using BigsunAPIProject.Services;
using Microsoft.AspNetCore.Mvc;

namespace BigsunAPIProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly ILibraryService _libraryService;
        private readonly ILogger<BooksController> _logger;

        public BooksController(ILibraryService libraryService, ILogger<BooksController> logger)
        {
            _libraryService = libraryService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<ActionResult> AddBook([FromBody] CreateBookDto bookDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var book = await _libraryService.AddBookAsync(bookDto);
                return CreatedAtAction(nameof(GetBook), new { id = book.BookId },
                    new { message = "Book added successfully", bookId = book.BookId });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding book");
                return StatusCode(500, new { error = "An error occurred while adding the book" });
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetAllBooks()
        {
            try
            {
                var books = await _libraryService.GetAllBooksAsync();
                return Ok(books);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving books");
                return StatusCode(500, new { error = "An error occurred while retrieving books" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookDto>> GetBook(int id)
        {
            try
            {
                var book = await _libraryService.GetBookByIdAsync(id);
                if (book == null)
                {
                    return NotFound(new { error = "Book not found" });
                }

                var bookDto = new BookDto
                {
                    BookId = book.BookId,
                    Title = book.Title,
                    Author = book.Author,
                    ISBN = book.ISBN,
                    PublishedYear = book.PublishedYear,
                    AvailableCopies = book.AvailableCopies,
                    CreatedDate = book.CreatedDate
                };

                return Ok(bookDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving book with ID: {BookId}", id);
                return StatusCode(500, new { error = "An error occurred while retrieving the book" });
            }
        }
    }
}
