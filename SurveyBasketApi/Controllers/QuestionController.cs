using SurveyBasketApi.Contract.Common;
using SurveyBasketApi.Models;
using System.Threading.Tasks;

namespace SurveyBasketApi.Controllers
{
    [Route("api/polls/{pollId}/[controller]")]
    [ApiController]
    public class QuestionController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public QuestionController(IUnitOfWork unitOfWork , IMapper mapper)
        {
            this._unitOfWork = unitOfWork;
            this._mapper = mapper;
        }

        [HttpGet("")]
        [HasPermission(Permissions.GetQuestions)]
        public async Task<IActionResult> GetAll([FromRoute] int pollId, [FromQuery] RequestFilters filters)
        {
            var result = await _unitOfWork._QuestionRepository.GetQuestionsByPollIdAsync(pollId, filters);

            if (result.IsT0)
            {
                var response = _mapper.Map<PaginatedResponse<QuestionResponce>>(result.Value);
                return Ok(response);
            }
            return Problem(statusCode: StatusCodes.Status404NotFound, title: result.AsT1.Code, detail: result.AsT1.Description);
        }


        [HttpGet("{id}")]
        [HasPermission(Permissions.GetQuestions)]
        public async Task<IActionResult> GetById([FromRoute] int pollid, [FromRoute] int id)
        {
            var result = await _unitOfWork._QuestionRepository.GetQuestionByIdAsync(pollid, id);

            if(result.IsT0)
            {
                var questionResponce = _mapper.Map<QuestionResponce>(result.AsT0);
                return Ok(questionResponce);
            }
            return Problem(statusCode: StatusCodes.Status404NotFound, title: result.AsT1.Code, detail: result.AsT1.Description);
        }


        [HttpPost("")]
        [HasPermission(Permissions.AddQuestions)]
        public async Task<IActionResult> Create([FromRoute] int pollid , [FromBody] QuestionRequest request)
        {
            var result = await _unitOfWork._QuestionRepository.AddQuestionAsync(pollid, request);

            if (result.IsT0)
            {
                await _unitOfWork.CompleteAsync();
                var questionResponce = _mapper.Map<QuestionResponce>(result.AsT0);
                return CreatedAtAction(nameof(GetById), new { pollid, id = questionResponce.Id }, questionResponce);
            }

            return result.Equals(PollErrors.PollNotFound)
                         ? Problem(statusCode: StatusCodes.Status404NotFound, title: result.AsT1.Code, detail: result.AsT1.Description)
                         : Problem(statusCode: StatusCodes.Status400BadRequest, title: result.AsT1.Code, detail: result.AsT1.Description);
        }


        [HttpPut("{id}")]
        [HasPermission(Permissions.UpdateQuestions)]
        public async Task<IActionResult> Update ([FromRoute] int pollid, [FromRoute] int id , [FromBody] QuestionRequest request)
        {
            var result = await _unitOfWork._QuestionRepository.UpdateAsync(pollid, id, request);
            if (result.IsT0)
            {
                await _unitOfWork.CompleteAsync();
                return NoContent();
            }
            return Problem(statusCode: StatusCodes.Status404NotFound, title: result.AsT1.Code, detail: result.AsT1.Description);
        }


        [HttpPut("{id}/toggle-status")]
        [HasPermission(Permissions.UpdateQuestions)]
        public async Task<IActionResult> ToggleStatus([FromRoute] int pollid , [FromRoute] int id)
        {
            var result = await _unitOfWork._QuestionRepository.ToggleStatusAsync(pollid, id);

            if (result.IsT0)
            {
                await _unitOfWork.CompleteAsync();
                return NoContent();
            }
            return Problem(statusCode: StatusCodes.Status404NotFound, title: result.AsT1.Code, detail: result.AsT1.Description);
        }
    }
}
