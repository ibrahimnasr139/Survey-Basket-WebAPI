namespace SurveyBasketApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        public UsersController(IUserService userService)
        {
            this._userService = userService;
        }

        [HttpGet("users")]
        [HasPermission(Permissions.GetUsers)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _userService.GetAllUserAsync();
            return Ok(result);
        }


        [HttpGet("{userId}")]
        [HasPermission(Permissions.GetUsers)]
        public async Task<IActionResult> Get([FromRoute] string userId)
        {
            var result = await _userService.GetUserAsync(userId);
            return result.IsT0
                ? Ok(result.Value)
                : Problem(statusCode: StatusCodes.Status404NotFound, title: result.AsT1.Code, detail: result.AsT1.Description);
        }


        [HttpPost("")]
        [HasPermission(Permissions.AddUsers)]
        public async Task<IActionResult> Add([FromBody] CreateUserRequest request)
        {
            var result = await _userService.AddUserAsync(request);
            return result.IsT0
                ? CreatedAtAction(nameof(Get), new { userId = result.AsT0.Id }, result.AsT0)
                : Problem(statusCode: StatusCodes.Status400BadRequest, title: result.AsT1.Code, detail: result.AsT1.Description);
        }


        [HttpPut("{userId}")]
        [HasPermission(Permissions.UpdateUsers)]
        public async Task<IActionResult> Update([FromRoute] string userId, [FromBody] UpdateUserRequest request)
        {
            var result = await _userService.UpdateUserAsync(userId, request);
            return result.IsT0
                ? NoContent()
                : Problem(statusCode: StatusCodes.Status400BadRequest, title: result.AsT1.Code, detail: result.AsT1.Description);
        }


        [HttpPut("{userId}/toggle-status")]
        [HasPermission(Permissions.UpdateUsers)]
        public async Task<IActionResult> Update([FromRoute] string userId)
        {
            var result = await _userService.ToggleStatusAync(userId);
            return result.IsT0
                ? NoContent()
                : Problem(statusCode: StatusCodes.Status404NotFound, title: result.AsT1.Code, detail: result.AsT1.Description);
        }


        [HttpPut("{userId}/unlock")]
        [HasPermission(Permissions.UpdateUsers)]
        public async Task<IActionResult> Unlock([FromRoute] string userId)
        {
            var result = await _userService.UnlockAsync(userId);
            return result.IsT0
                ? NoContent()
                : Problem(statusCode: StatusCodes.Status400BadRequest, title: result.AsT1.Code, detail: result.AsT1.Description);
        }
    }
}
