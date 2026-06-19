using DomainModel;
using Microsoft.AspNetCore.Mvc;
using Store.Api.Services;

namespace Store.Api.Controllers
{
    [ApiController]
    [Route("api/store/[controller]")]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet("{id}", Name = "GetStoreBookById")]
        public async Task<ActionResult<Book>> GetById(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            
            if (book == null)
            {
                return NotFound(new { message = $"Book with ID {id} not found" });
            }

            return Ok(book);
        }

        [HttpGet(Name = "GetStoreBooks")]
        public async Task<ActionResult<IEnumerable<Book>>> GetAll()
        {
            var books = await _bookService.GetAllBooksAsync();
            return Ok(books);
        }

        [HttpPost(Name = "CreateStoreBook")]
        public async Task<ActionResult<Book>> Create([FromBody] Book book)
        {
            var createdBook = await _bookService.CreateBookAsync(book);
            return CreatedAtRoute("GetStoreBookById", new { id = createdBook.Id }, createdBook);
        }

        [HttpPut("{id}", Name = "UpdateStoreBook")]
        public async Task<ActionResult<Book>> Update(int id, [FromBody] Book book)
        {
            var updatedBook = await _bookService.UpdateBookAsync(id, book);
            
            if (updatedBook == null)
            {
                return NotFound(new { message = $"Book with ID {id} not found" });
            }

            return Ok(updatedBook);
        }

        [HttpDelete("{id}", Name = "DeleteStoreBook")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _bookService.DeleteBookAsync(id);
            
            if (!result)
            {
                return NotFound(new { message = $"Book with ID {id} not found" });
            }

            return NoContent();
        }
    }
}
