using MySoapServiceReference;

namespace CustomerCRUDproject.Services
{
    public class WcfBookServiceClient
    {
        private readonly IBookService _bookService;

        public WcfBookServiceClient(IBookService bookService)
        {
            _bookService = bookService;
        }

        // 1. GET ALL
        public async Task<List<Book>> GetAllBooksAsync()
        {
            try
            {
                var books = await _bookService.GetAllBooksAsync();
                return books.ToList();
            }
            catch (Exception)
            {
                return new List<Book>();
            }
        }

        // 2. GET BY ID
        public async Task<Book?> GetBookByIdAsync(int id)
        {
            try
            {
                return await _bookService.GetBookByIdAsync(id.ToString());
            }
            catch (Exception)
            {
                return null; 
            }
        }

        // 3. CREATE (POST)
        // Note: The WCF service interface IBookService does not expose a Create method. 
        // We throw an exception or return null if called.
        public Task<Book?> CreateBookAsync(Book newBook)
        {
            // Not supported by the SOAP service based on the generated contract
            return Task.FromResult<Book?>(null);
        }

        // 4. UPDATE (PUT)
        public async Task<Book?> UpdateBookAsync(int id, Book updatedBook)
        {
            try
            {
                return await _bookService.UpdateBookAsync(id.ToString(), updatedBook);
            }
            catch (Exception)
            {
                return null;
            }
        }

        // 5. DELETE
        public async Task<bool> DeleteBookAsync(int id)
        {
            try
            {
                return await _bookService.DeleteBookAsync(id.ToString());
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}