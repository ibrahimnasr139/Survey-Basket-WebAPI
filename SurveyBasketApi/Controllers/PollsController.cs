using Microsoft.AspNetCore.RateLimiting;

namespace SurveyBasketApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PollsController: ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper ;

        public PollsController(IUnitOfWork unitOfWork ,IMapper mapper )
        {
            this._mapper = mapper;
            this._unitOfWork = unitOfWork;
        }

        [HttpGet("")]
        [HasPermission(Permissions.GetPolls)]
        public async Task<IActionResult> GetAll()
        {
            var polls = await _unitOfWork._PollRepository.GetAllAsync();

            var responce = _mapper.Map<IEnumerable<PollResponce>>(polls);

            return Ok(responce);
        }


        [HttpGet("{id}")]
        [HasPermission(Permissions.GetPolls)]
        public async Task<IActionResult> Get([FromRoute] int id)
        {
            var poll = await _unitOfWork._PollRepository.GetAsync(id);

            return poll.Match<IActionResult>(
                 poll =>
                 {
                     var responce = _mapper.Map<PollResponce>(poll);
                     return Ok(responce);
                 },
                 error => Problem(statusCode: StatusCodes.Status404NotFound, title: error.Code, detail: error.Description)
            );
        }


        [HttpGet("published-Poll")]
        [Authorize(Roles = DefaultRoles.Member)]
        [EnableRateLimiting("UserLimit")]
        public async Task<IActionResult> GetCurrent()
        {
            var result = await _unitOfWork._PollRepository.AllPollPublishedAsync();
            return Ok(result.AsT0);
        }


        [HttpPost("")]
        [HasPermission(Permissions.AddPolls)]
        public async Task<IActionResult> Add([FromBody] PollRequest Request)
        {
            var poll = _mapper.Map<Poll>(Request);

            var newpoll = await _unitOfWork._PollRepository.AddPollAsync(poll);
            await _unitOfWork.CompleteAsync();

            return newpoll.Match<IActionResult>(
                poll =>
                {
                    var pollResponce = _mapper.Map<PollResponce>(poll);
                    return CreatedAtAction(nameof(Get), new { id = pollResponce.Id }, pollResponce);
                },
                error => Problem(statusCode: StatusCodes.Status400BadRequest, title: error.Code, detail: error.Description)
            );
        }


        [HttpPut("{id}")]
        [HasPermission(Permissions.UpdatePolls)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] PollRequest request)
        {
            var poll = _mapper.Map<Poll>(request);

            var isUpdated = await _unitOfWork._PollRepository.UpdateAsync(id, poll);

            if (isUpdated.IsT1) // يعني العملية فشلت
                return Problem(statusCode: StatusCodes.Status404NotFound, title: isUpdated.AsT1.Code, detail: isUpdated.AsT1.Description); // يعني حصل Error
            
            await _unitOfWork.CompleteAsync();
            return NoContent();
        }


        [HttpDelete("{id}")]
        [HasPermission(Permissions.DeletePolls)]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var isDeleted = await _unitOfWork._PollRepository.DeleteAsync(id);

            if (isDeleted.IsT0) // يعني العملية نجحت
            {
                await _unitOfWork.CompleteAsync();
                return NoContent();
            }
            return Problem(statusCode: StatusCodes.Status404NotFound, title: isDeleted.AsT1.Code, detail: isDeleted.AsT1.Description); // يعني حصل Error

        }


        [HttpPut("{id}/toggle-publish")]
        [HasPermission(Permissions.UpdatePolls)]
        public async Task<IActionResult> TogglePublish([FromRoute] int id)
        {
            var isUpdated = await _unitOfWork._PollRepository.TogglePublishStatusAsync(id);

            if (isUpdated.IsT0)
            {
                //await _unitOfWork.CompleteAsync();  
                return NoContent();
            }
            return Problem(statusCode: StatusCodes.Status404NotFound, title: isUpdated.AsT1.Code, detail: isUpdated.AsT1.Description);  
        }
    }
}