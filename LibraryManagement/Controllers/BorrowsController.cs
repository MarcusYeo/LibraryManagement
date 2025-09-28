using LibraryManagement.Contracts;
using LibraryManagement.Mapper;
using LibraryManagement.Models;
using LibraryManagement.Repository;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowsController : ControllerBase
    {
        private readonly IBorrowsRepository _borrowsRepository;
        private readonly IBooksRepository _booksRepository;
        private readonly IMembersRepository _membersRepository;
        private readonly LibraryMapper _mapper;

        public BorrowsController(IBorrowsRepository borrowsRepository, IBooksRepository booksRepository, IMembersRepository membersRepository, LibraryMapper mapper)
        {
            _borrowsRepository = borrowsRepository;
            _booksRepository = booksRepository;
            _membersRepository = membersRepository;
            _mapper = mapper;
        }

        private async Task<ActionResult?> Validate(BaseBorrowDto dto)
        {
            var bookExists = await _booksRepository.Exists(dto.BookId);
            if (!bookExists)
            {
                return NotFound(new { Message = $"Book with ID {dto.BookId} not found." });
            }

            var memberExists = await _membersRepository.Exists(dto.MemberId);
            if (!memberExists)
            {
                return NotFound(new { Message = $"Member with ID {dto.MemberId} not found." });
            }

            return null;
        }



        [HttpGet]
        public async Task<ActionResult<IEnumerable<BorrowDto>>> Get([FromQuery] QueryParameters? queryParameters = null)
        {
            if (queryParameters != null && queryParameters.PageSize > 0)
            {
                var pagedResult = await _borrowsRepository.GetAllAsync(queryParameters);
                var mappedResults = _mapper.ListBorrowToListBorrowDto(pagedResult.Results);

                var pagedResponse = new PagedResult<BorrowDto>
                {
                    Results = mappedResults,
                    TotalCount = pagedResult.TotalCount,
                    PageIndex = pagedResult.PageIndex,
                    PageSize = pagedResult.PageSize,
                    RecordNumber = pagedResult.RecordNumber
                };

                return Ok(pagedResponse);
            }

            var items = await _borrowsRepository.GetAllAsync();
            return Ok(_mapper.ListBorrowToListBorrowDto(items));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BorrowDto>> Get(int id)
        {
            var item = await _borrowsRepository.GetAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.BorrowToBorrowDto(item));
        }

        [HttpPost]
        public async Task<ActionResult<BorrowDto>> Post(CreateBorrowDto dto)
        {
            var validationResult = await Validate(dto);
            if (validationResult != null)
            {
                return validationResult;
            }


            var entity = _mapper.CreateBorrow(dto);
            entity.BorrowDate = dto.BorrowDate ?? DateTime.UtcNow;
            await _borrowsRepository.AddAsync(entity);
            var result = _mapper.BorrowToBorrowDto(entity);
            return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, UpdateBorrowDto dto)
        {
            var validationResult = await Validate(dto);
            if (validationResult != null)
            {
                return validationResult;
            }

            var entity = await _borrowsRepository.GetAsync(id);
            if (entity == null) return NotFound();
            _mapper.UpdateBorrowFromBorrowDto(dto, entity);
            await _borrowsRepository.UpdateAsync(entity);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await _borrowsRepository.Exists(id)) return NotFound();
            await _borrowsRepository.DeleteAsync(id);
            return NoContent();
        }

        [HttpPost("{id}/return")]
        public async Task<ActionResult<BorrowDto>> ReturnBook(int id)
        {
            var borrow = await _borrowsRepository.GetAsync(id);
            if (borrow == null) return NotFound();

            if (borrow.IsReturned)
                return BadRequest("Book has already been returned.");

            borrow.BorrowDate = null;
            borrow.ReturnDate = DateTime.UtcNow;
            await _borrowsRepository.UpdateAsync(borrow);

            return Ok(_mapper.BorrowToBorrowDto(borrow));
        }

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<BorrowDto>>> GetActiveBorrows()
        {
            var activeBorrows = await _borrowsRepository.GetActiveBorrowsAsync();
            return Ok(_mapper.ListBorrowToListBorrowDto(activeBorrows));
        }

        [HttpGet("overdue")]
        public async Task<ActionResult<IEnumerable<BorrowDto>>> GetOverdueBorrows([FromQuery] int days = 14)
        {
            var overdueBorrows = await _borrowsRepository.GetOverdueBorrowsAsync(days);
            return Ok(_mapper.ListBorrowToListBorrowDto(overdueBorrows));
        }

        [HttpGet("member/{memberId}")]
        public async Task<ActionResult<IEnumerable<BorrowDto>>> GetMemberBorrows(int memberId)
        {
            var memberExists = await _membersRepository.Exists(memberId);
            if (!memberExists)
                return NotFound($"Member with ID {memberId} not found.");

            var borrows = await _borrowsRepository.GetBorrowsByMemberAsync(memberId);
            return Ok(_mapper.ListBorrowToListBorrowDto(borrows));
        }

        [HttpGet("member/{memberId}/active")]
        public async Task<ActionResult<IEnumerable<BorrowDto>>> GetMemberActiveBorrows(int memberId)
        {
            var memberExists = await _membersRepository.Exists(memberId);
            if (!memberExists)
                return NotFound($"Member with ID {memberId} not found.");

            var activeBorrows = await _borrowsRepository.GetActiveBorrowsByMemberAsync(memberId);
            return Ok(_mapper.ListBorrowToListBorrowDto(activeBorrows));
        }

        [HttpGet("book/{bookId}")]
        public async Task<ActionResult<IEnumerable<BorrowDto>>> GetBookBorrowHistory(int bookId)
        {
            var bookExists = await _booksRepository.Exists(bookId);
            if (!bookExists)
                return NotFound($"Book with ID {bookId} not found.");

            var borrows = await _borrowsRepository.GetBorrowsByBookAsync(bookId);
            return Ok(_mapper.ListBorrowToListBorrowDto(borrows));
        }
    }
}
