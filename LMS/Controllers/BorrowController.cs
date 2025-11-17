using LMS.Model;
using LMS.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static LMS.Common.CustomError;

namespace LMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BorrowController : Controller
    {
        IBorrowService _borrowService;
        public BorrowController(IBorrowService borrowService) 
        {
            _borrowService = borrowService;
        }

        [HttpGet("GetBorrowList")]
        public async Task<IActionResult> GetBorrowList()
        {
            var borrows = await _borrowService.GetAllAsync();
            return Ok(borrows);
        }

        [HttpGet("GetBorrow/{id}")]
        public async Task<IActionResult> GetBorrow(int id)
        {
            var borrow = await _borrowService.GetByIdAsync(id);
            return Ok(borrow);
        }

        [HttpPost("AddBorrow")]
        public async Task<IActionResult> AddBorrow([FromBody] Borrow model)
        {
            await _borrowService.AddAsync(model);

            return Ok(new { Success = true, Message = "Borrowed successfully.", data = model });
        }

        [HttpPut("UpdateBorrow/{id}")]
        public async Task<IActionResult> UpdateBook(int id, [FromBody] Borrow model)
        {
            await _borrowService.UpdateAsync(id, model);

            return Ok(new { Success = true, Message = "Borrow updated successfully" });
        }

        [HttpDelete("DeleteBorrow/{id}")]
        public async Task<IActionResult> DeleteBorrow(int id)
        {
            await _borrowService.DeleteAsync(id);

            return Ok(new { Success = true, Message = $"Borrow with ID {id} deleted successfully." });
        }

        [HttpDelete("ReturnBorrow/{id}")]
        public async Task<IActionResult> ReturnBorrow(int id)
        {
            await _borrowService.ReturnBookAsync(id);

            return Ok(new { Success = true, Message = $"Borrow with ID {id} returned successfully." });
        }
    }
}
