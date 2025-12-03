namespace SurveyBasketApi.Controllers
{
    [Route("me")]
    [ApiController]
    [Authorize]
    public class AccountController : ControllerBase
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            this._userService = userService;
        }


        [HttpGet("")]
        public async Task<IActionResult> Info()
        {
            var userId = HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _userService.GetUserProfileAsync(userId!);
            return Ok(result.AsT0);
        }


        [HttpPut("info")]
        public async Task<IActionResult> Update([FromBody] UpdateProfileRequest request)
        {
            var userId = HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _userService.UpdateProfileAsync(userId!,request);
            return NoContent();
        }


        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            var userId = HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _userService.ChangePasswordAsync(userId!, request);

            return result.IsT0 
                ? NoContent() 
                : Problem(statusCode: StatusCodes.Status400BadRequest, title: result.AsT1.Code, detail: result.AsT1.Description);
        }
    }
}
