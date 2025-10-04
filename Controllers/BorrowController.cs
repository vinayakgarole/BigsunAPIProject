using BigsunAPIProject.DTOs;
using BigsunAPIProject.Services;
using Microsoft.AspNetCore.Mvc;

namespace BigsunAPIProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BorrowController : ControllerBase
    {
        private readonly ILibraryService _libraryService;
        private readonly ILogger<BorrowController> _logger;

        public BorrowController(ILibraryService libraryService, ILogger<BorrowController> logger)
        {
            _libraryService = libraryService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<ActionResult> BorrowBook([FromBody] BorrowBookDto borrowDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var borrowRecord = await _libraryService.BorrowBookAsync(borrowDto);
                return Ok(new
                {
                    message = "Book borrowed successfully",
                    borrowId = borrowRecord.BorrowId,
                    dueDate = borrowRecord.DueDate.ToString("yyyy-MM-dd")
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error borrowing book");
                return StatusCode(500, new { error = "An error occurred while borrowing the book" });
            }
        }

        [HttpPost("return")]
        public async Task<ActionResult> ReturnBook([FromBody] ReturnBookDto returnDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var borrowRecord = await _libraryService.ReturnBookAsync(returnDto);
                return Ok(new { message = "Book returned successfully" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error returning book");
                return StatusCode(500, new { error = "An error occurred while returning the book" });
            }
        }

        [HttpGet("member/{memberId}")]
        public async Task<ActionResult> GetMemberBorrowRecords(int memberId)
        {
            try
            {
                var borrowRecords = await _libraryService.GetBorrowRecordsByMemberAsync(memberId);
                return Ok(borrowRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving borrow records for member: {MemberId}", memberId);
                return StatusCode(500, new { error = "An error occurred while retrieving borrow records" });
            }
        }
    }
}
