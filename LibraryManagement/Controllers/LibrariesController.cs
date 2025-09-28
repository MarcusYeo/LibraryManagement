using LibraryManagement.Contracts;
using LibraryManagement.Mapper;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibrariesController : ControllerBase
    {
        private readonly ILibrariesRepository _librariesRepository;
        private readonly LibraryMapper _mapper;

        public LibrariesController(ILibrariesRepository librariesRepository, LibraryMapper mapper)
        {
            _librariesRepository = librariesRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LibraryDto>>> Get([FromQuery] QueryParameters? queryParameters = null)
        {
            if (queryParameters != null && queryParameters.PageSize > 0)
            {
                var pagedResult = await _librariesRepository.GetAllAsync(queryParameters);
                var mappedResults = _mapper.ListLibraryToListLibraryDto(pagedResult.Results);

                var pagedResponse = new PagedResult<LibraryDto>
                {
                    Results = mappedResults,
                    TotalCount = pagedResult.TotalCount,
                    PageIndex = pagedResult.PageIndex,
                    PageSize = pagedResult.PageSize,
                    RecordNumber = pagedResult.RecordNumber
                };

                return Ok(pagedResponse);
            }

            var items = await _librariesRepository.GetAllAsync();
            return Ok(_mapper.ListLibraryToListLibraryDto(items));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LibraryDto>> Get(int id)
        {
            var item = await _librariesRepository.GetAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.LibraryToLibraryDto(item));
        }

        [HttpPost]
        public async Task<ActionResult<LibraryDto>> Post(CreateLibraryDto dto)
        {
            var entity = _mapper.CreateLibraryDtoToLibrary(dto);
            await _librariesRepository.AddAsync(entity);
            var result = _mapper.LibraryToLibraryDto(entity);
            return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, UpdateLibraryDto dto)
        {
            var entity = await _librariesRepository.GetAsync(id);
            if (entity == null) return NotFound();
            _mapper.UpdateLibraryDtoToLibrary(dto, entity);
            await _librariesRepository.UpdateAsync(entity);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await _librariesRepository.Exists(id)) return NotFound();
            await _librariesRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}
