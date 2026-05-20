using System.Diagnostics;
using LibraryManagement.Models;
using LibraryManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _service;

        public BooksController(IBookService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult AddBook(Book book)
        {
            try
            {
                _service.AddBook(book);

                return Ok(new
                {
                    Message = "Book added successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public IActionResult GetAllBooks()
        {
            return Ok(_service.GetAllBooks());
        }

        [HttpGet("{id}")]
        public IActionResult GetBookById(int id)
        {
            var book = _service.GetBookById(id);

            if (book == null)
                return NotFound();

            return Ok(book);
        }

        [HttpGet("search")]
        public IActionResult SearchBooks(string title)
        {
            return Ok(_service.SearchBooks(title));
        }

    }
}