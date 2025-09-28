using LibraryManagement.Contracts;
using LibraryManagement.Mapper;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        private readonly IMembersRepository _membersRepository;
        private readonly LibraryMapper _mapper;

        public MembersController(IMembersRepository membersRepository, LibraryMapper mapper)
        {
            _membersRepository = membersRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MemberDto>>> Get([FromQuery] QueryParameters? queryParameters = null)
        {
            if (queryParameters != null && queryParameters.PageSize > 0)
            {
                var pagedResult = await _membersRepository.GetAllAsync(queryParameters);
                var mappedResults = _mapper.ListMemberToListMemberDto(pagedResult.Results);

                var pagedResponse = new PagedResult<MemberDto>
                {
                    Results = mappedResults,
                    TotalCount = pagedResult.TotalCount,
                    PageIndex = pagedResult.PageIndex,
                    PageSize = pagedResult.PageSize,
                    RecordNumber = pagedResult.RecordNumber
                };

                return Ok(pagedResponse);
            }

            var items = await _membersRepository.GetAllAsync();
            return Ok(_mapper.ListMemberToListMemberDto(items));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MemberDto>> Get(int id)
        {
            var item = await _membersRepository.GetAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.MemberToMemberDto(item));
        }

        [HttpPost]
        public async Task<ActionResult<MemberDto>> Post(CreateMemberDto dto)
        {
            var entity = _mapper.CreateMemberDtoToMember(dto);
            entity.JoinedOn = dto.JoinedOn ?? DateTime.UtcNow;
            await _membersRepository.AddAsync(entity);
            var result = _mapper.MemberToMemberDto(entity);
            return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, UpdateMemberDto dto)
        {
            var entity = await _membersRepository.GetAsync(id);
            if (entity == null) return NotFound();
            _mapper.UpdateMemberDtoToMember(dto, entity);
            await _membersRepository.UpdateAsync(entity);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!await _membersRepository.Exists(id)) return NotFound();
            await _membersRepository.DeleteAsync(id);
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<MemberDto>>> SearchMembers([FromQuery] string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return BadRequest("Search term is required.");

            var members = await _membersRepository.SearchMembersAsync(searchTerm);
            return Ok(_mapper.ListMemberToListMemberDto(members));
        }
    }
}
