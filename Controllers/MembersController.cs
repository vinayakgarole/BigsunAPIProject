using BigsunAPIProject.DTOs;
using BigsunAPIProject.Services;
using Microsoft.AspNetCore.Mvc;

namespace BigsunAPIProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController : ControllerBase
    {
        private readonly ILibraryService _libraryService;
        private readonly ILogger<MembersController> _logger;

        public MembersController(ILibraryService libraryService, ILogger<MembersController> logger)
        {
            _libraryService = libraryService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<ActionResult> AddMember([FromBody] CreateMemberDto memberDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var member = await _libraryService.AddMemberAsync(memberDto);
                return CreatedAtAction(nameof(GetMember), new { id = member.MemberId },
                    new { message = "Member added successfully", memberId = member.MemberId });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding member");
                return StatusCode(500, new { error = "An error occurred while adding the member" });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MemberDto>> GetMember(int id)
        {
            try
            {
                var member = await _libraryService.GetMemberByIdAsync(id);
                if (member == null)
                {
                    return NotFound(new { error = "Member not found" });
                }

                var memberDto = new MemberDto
                {
                    MemberId = member.MemberId,
                    Name = member.Name,
                    Email = member.Email,
                    Phone = member.Phone,
                    JoinDate = member.JoinDate
                };

                return Ok(memberDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving member with ID: {MemberId}", id);
                return StatusCode(500, new { error = "An error occurred while retrieving the member" });
            }
        }
    }
}
