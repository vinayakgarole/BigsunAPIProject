using BigsunAPIProject.Services;
using Microsoft.AspNetCore.Mvc;

namespace BigsunAPIProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly ILibraryService _libraryService;
        private readonly ILogger<ReportsController> _logger;

        public ReportsController(ILibraryService libraryService, ILogger<ReportsController> logger)
        {
            _libraryService = libraryService;
            _logger = logger;
        }

        [HttpGet("top-borrowed")]
        public async Task<ActionResult> GetTopBorrowedBooks()
        {
            try
            {
                var books = await _libraryService.GetTopBorrowedBooksAsync();
                return Ok(books);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving top borrowed books");
                return StatusCode(500, new { error = "An error occurred while retrieving top borrowed books" });
            }
        }

        [HttpGet("overdue")]
        public async Task<ActionResult> GetOverdueBooks()
        {
            try
            {
                var overdueBooks = await _libraryService.GetOverdueBooksAsync();
                return Ok(overdueBooks);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving overdue books");
                return StatusCode(500, new { error = "An error occurred while retrieving overdue books" });
            }
        }

        //[HttpGet("overdue-from-sp")]
        //public async Task<ActionResult> GetOverdueBooksFromStoredProcedure()
        //{
        //    try
        //    {
        //        var overdueBooks = await _libraryService.GetOverdueBooksFromStoredProcedureAsync();
        //        return Ok(overdueBooks);
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error retrieving overdue books from stored procedure");
        //        return StatusCode(500, new { error = "An error occurred while retrieving overdue books" });
        //    }
        //}
    }
}
