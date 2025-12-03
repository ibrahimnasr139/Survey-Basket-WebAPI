namespace SurveyBasketApi.Controllers
{
    [Route("api/Polls/{pollId}/[controller]")]
    [ApiController]
    [HasPermission(Permissions.Results)]
    public class ResultController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public ResultController(IUnitOfWork unitOfWork)
        {
            this._unitOfWork = unitOfWork;
        }


        [HttpGet("")]
        public async Task<IActionResult> GetVoteResult([FromRoute] int pollId)
        {
            var result = await _unitOfWork._resultRepository.GetPollVoteResultAsync(pollId);

            return result.IsT0 ? Ok(result.AsT0) : Problem(statusCode: StatusCodes.Status404NotFound, title: result.AsT1.Code, detail: result.AsT1.Description); ;
        }


        [HttpGet("votes-per-day")]
        public async Task<IActionResult> VotesPerDay([FromRoute] int pollId)
        {
            var result = await _unitOfWork._resultRepository.GetVotesPerDayAsync(pollId);

            return result.IsT0 ? Ok(result.AsT0) : Problem(statusCode: StatusCodes.Status404NotFound, title: result.AsT1.Code, detail: result.AsT1.Description); ;
        }


        [HttpGet("votes-per-question")]
        public async Task<IActionResult> VotesPerAnswer([FromRoute] int pollId)
        {
            var result = await _unitOfWork._resultRepository.GetVotesPerQuestionAsync(pollId);

            return result.IsT0 ? Ok(result.AsT0) : Problem(statusCode: StatusCodes.Status404NotFound, title: result.AsT1.Code, detail: result.AsT1.Description); ;
        }
    }
}
