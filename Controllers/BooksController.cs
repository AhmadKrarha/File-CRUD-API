using MySoapServiceReference;
using CustomerCRUDproject.Services;
using Microsoft.AspNetCore.Mvc;

namespace CustomerCRUDproject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly WcfBookServiceClient _wcfClient;

        public BooksController(WcfBookServiceClient wcfClient)
        {
            _wcfClient = wcfClient;
        }

        // GET: api/books
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Book>>> GetAll()
        {
            var books = await _wcfClient.GetAllBooksAsync();
            return Ok(books);
        }

        // GET: api/books/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetById(int id)
        {
            var book = await _wcfClient.GetBookByIdAsync(id);
            if (book == null)
            {
                return NotFound(new { message = $"Book with ID {id} not found." });
            }
            return Ok(book);
        }

        // POST: api/books
        [HttpPost]
        public async Task<ActionResult<Book>> Create([FromBody] Book book)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var createdBook = await _wcfClient.CreateBookAsync(book);
            if (createdBook == null)
            {
                return StatusCode(501, new { message = "Creating books is not supported by the connected WCF service." });
            }

            return CreatedAtAction(nameof(GetById), new { id = createdBook.Id }, createdBook);
        }

        // PUT: api/books/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Book book)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updated = await _wcfClient.UpdateBookAsync(id, book);
            if (updated == null)
            {
                return NotFound(new { message = $"Book with ID {id} not found or failed to update." });
            }

            return Ok(updated);
        }

        // DELETE: api/books/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _wcfClient.DeleteBookAsync(id);
            if (!deleted)
            {
                return NotFound(new { message = $"Book with ID {id} not found or failed to delete." });
            }

            return NoContent();
        }
    }
}