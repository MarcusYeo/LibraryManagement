using LibraryManagement.Contracts;
using LibraryManagement.Mapper;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBooksRepository _booksRepository;
        private readonly ILibrariesRepository _librariesRepository;
        private readonly LibraryMapper _mapper;

        public BooksController(IBooksRepository booksRepository, ILibrariesRepository librariesRepository, LibraryMapper mapper)
        {
            _booksRepository = booksRepository;
            _librariesRepository = librariesRepository;
            _mapper = mapper;
        }

        private async Task<bool> ValidateLibraryExists(int libraryId)
        {
            return await _librariesRepository.Exists(libraryId);
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> Get([FromQuery] QueryParameters? queryParameters = null)
        {
            if (queryParameters != null)
            {
                var pagedResult = await _booksRepository.GetAllAsync(queryParameters);
                var mappedResults = _mapper.ListBookToListBookDto(pagedResult.Results);

                var pagedResponse = new PagedResult<BookDto>
                {
                    Results = mappedResults,
                    TotalCount = pagedResult.TotalCount,
                    PageIndex = pagedResult.PageIndex,
                    PageSize = pagedResult.PageSize,
                    RecordNumber = pagedResult.RecordNumber
                };

                return Ok(pagedResponse);
            }

            var books = await _booksRepository.GetAllAsync();
            return Ok(_mapper.ListBookToListBookDto(books));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookDto>> Get(int id)
        {
            var book = await _booksRepository.GetAsync(id);
            if (book == null) return NotFound();
            return Ok(_mapper.BookToBookDto(book));
        }

        [HttpPost]
        public async Task<ActionResult<BookDto>> Post(CreateBookDto dto)
        {
            var libraryExists = await ValidateLibraryExists(dto.LibraryId);
            if (!libraryExists)
            {
                return BadRequest($"Library with ID {dto.LibraryId} does not exist.");
            }

            var entity = _mapper.CreateBookDtoToBook(dto);
            await _booksRepository.AddAsync(entity);
            var result = _mapper.BookToBookDto(entity);
            return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, UpdateBookDto dto)
        {
            var libraryExists = await ValidateLibraryExists(dto.LibraryId);
            if (!libraryExists)
            {
                return BadRequest($"Library with ID {dto.LibraryId} does not exist.");
            }

            var entity = await _booksRepository.GetAsync(id);
            if (entity == null) return NotFound();

            _mapper.UpdateBookDtoToBook(dto, entity);
            await _booksRepository.UpdateAsync(entity);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await _booksRepository.Exists(id)) return NotFound();
            await _booksRepository.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<BookDto>>> SearchBooks([FromQuery] string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return BadRequest("Search term is required.");

            var books = await _booksRepository.SearchBooksAsync(searchTerm);
            return Ok(_mapper.ListBookToListBookDto(books));
        }

        [HttpGet("library/{libraryId}")]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetBooksByLibrary(int libraryId)
        {
            var libraryExists = await ValidateLibraryExists(libraryId);
            if (!libraryExists)
                return NotFound($"Library with ID {libraryId} does not exist.");

            var books = await _booksRepository.GetBooksByLibraryAsync(libraryId);
            return Ok(_mapper.ListBookToListBookDto(books));
        }

        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetAvailableBooks()
        {
            var books = await _booksRepository.GetAvailableBooksAsync();
            return Ok(_mapper.ListBookToListBookDto(books));
        }

        [HttpGet("author/{author}")]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetBooksByAuthor(string author)
        {
            if (string.IsNullOrWhiteSpace(author))
                return BadRequest("Author name is required.");

            var books = await _booksRepository.GetBooksByAuthorAsync(author);
            return Ok(_mapper.ListBookToListBookDto(books));
        }
    }
}
