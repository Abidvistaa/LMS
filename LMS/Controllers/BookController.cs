using LMS.Model;
using LMS.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static LMS.Common.CustomError;

namespace LMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : Controller
    {
        IBookService _bookService;

        public BookController(IBookService bookService) 
        {
            _bookService = bookService;
        }

        [HttpGet("GetBookList")]
        public async Task<IActionResult> GetBookList()
        {
            var books = await _bookService.GetAllAsync();
            return Ok(books);
        }


        [HttpGet("GetBook/{id}")]
        public async Task<IActionResult> GetBook(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            return Ok(book);

        }

        [HttpPost("AddBook")]
        public async Task<IActionResult> AddBook([FromBody] Book model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _bookService.AddAsync(model);

            return Ok(new { Success = true, Message = "Book added successfully.", data = model });
        }

        [HttpPut("UpdateBook/{id}")]
        public async Task<IActionResult> UpdateBook(int id, [FromBody] Book model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _bookService.UpdateAsync(id, model);

            return Ok(new { Success = true, Message = "Book updated successfully" });

        }

        [HttpDelete("DeleteBook/{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            await _bookService.DeleteAsync(id);

            return Ok(new { Success = true, Message = $"Book with ID {id} deleted successfully." });
        }
    }
}
