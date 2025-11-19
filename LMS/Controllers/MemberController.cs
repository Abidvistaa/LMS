using LMS.Model;
using LMS.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static LMS.Common.CustomError;

namespace LMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MemberController : Controller
    {
        IMemberService _memberService;

        public MemberController(IMemberService memberService) 
        {
            _memberService = memberService;
        }

        [Authorize]
        [HttpGet("GetMemberList")]
        public async Task<IActionResult> GetMemberList()
        {
            var members = await _memberService.GetAllAsync();
            return Ok(members);
        }

        [Authorize]
        [HttpGet("GetMember/{id}")]
        public async Task<IActionResult> GetMember(int id)
        {
            var member = await _memberService.GetByIdAsync(id);
            return Ok(member);

        }

        [Authorize]
        [HttpPost("AddMember")]
        public async Task<IActionResult> AddMember([FromBody] Member model)
        {
            await _memberService.AddAsync(model);

            return Ok(new { Success = true, Message = "Member added successfully.", data = model });
        }

        [Authorize]
        [HttpPut("UpdateMember/{id}")]
        public async Task<IActionResult> UpdateMember(int id, [FromBody] Member model)
        {
            await _memberService.UpdateAsync(id, model);

            return Ok(new { Success = true, Message = "Member updated successfully" });

        }

        [Authorize]
        [HttpDelete("DeleteMember/{id}")]
        public async Task<IActionResult> DeleteMember(int id)
        {
            await _memberService.DeleteAsync(id);

            return Ok(new { Success = true, Message = $"Member with ID {id} deleted successfully." });
        }
    }
}
