using Microsoft.AspNetCore.RateLimiting;

namespace SurveyBasketApi.Controllers
{
    [Route("api/Polls/{pollId}/[controller]")]
    [ApiController]
    [Authorize(Roles = DefaultRoles.Member)]
    [EnableRateLimiting("concurrency")]
    public class VotesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public VotesController(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }

        [HttpGet("")]
        public async Task<IActionResult> Start([FromRoute] int pollId)
        {
            var UserId = HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _unitOfWork._QuestionRepository.GetAllQuestionAvailableAsync(pollId, UserId!);

            if (result.IsT0)
                return Ok(result.AsT0);

            return result.IsT1.Equals(VoteErrors.AlreadyVoting)
                ? Problem(statusCode: StatusCodes.Status409Conflict, title: result.AsT1.Code, detail: result.AsT1.Description)
                : Problem(statusCode: StatusCodes.Status400BadRequest, title: result.AsT1.Code, detail: result.AsT1.Description);
        }


        [HttpPost("")]
        public async Task<IActionResult> Vote([FromRoute]int pollId, [FromBody] VoteRequest request)
        {
            var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _unitOfWork._voteRepository.AddAsync(pollId, userId!, request);

            if (result.IsT0)
            {
                await _unitOfWork.CompleteAsync();
                return Created();
            }

            return result.Equals(PollErrors.PollNotFound)
                ? Problem(statusCode: StatusCodes.Status404NotFound, title: result.AsT1.Code, detail: result.AsT1.Description)
                : Problem(statusCode: StatusCodes.Status400BadRequest, title: result.AsT1.Code, detail: result.AsT1.Description);
        }
    }
}
