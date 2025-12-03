using Microsoft.AspNetCore.RateLimiting;

namespace SurveyBasketApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [EnableRateLimiting("IpLimit")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _authRepository;
        private readonly ILogger<AuthController> logger;

        public AuthController(IAuthRepository authRepository , ILogger<AuthController> logger)
        {
            _authRepository = authRepository;
            this.logger = logger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var authResult = await _authRepository.RegisterAsync(request);

            return authResult.IsT0 
                ? Ok() 
                :Problem(statusCode: StatusCodes.Status400BadRequest, title: authResult.AsT1.Code, detail: authResult.AsT1.Description);
        }


        [HttpPost("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailRequest request)
        {
            var authResult = await _authRepository.ConfirmEmailAsync(request);

            return authResult.IsT0
                ? Ok()
                : Problem(statusCode: StatusCodes.Status400BadRequest, title: authResult.AsT1.Code, detail: authResult.AsT1.Description);
        }


        [HttpPost("resend-confirmation-email")]
        public async Task<IActionResult> ResendConfirmationEmail([FromBody] ResendConfirmationEmailRequest request)
        {
            var authResult = await _authRepository.ResendConfirmationEmailAsync(request);

            return authResult.IsT0
                ? Ok()
                : Problem(statusCode: StatusCodes.Status400BadRequest, title: authResult.AsT1.Code, detail: authResult.AsT1.Description);
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var authResult = await _authRepository.GetTokenAsync(request.Email, request.Password);

            return authResult.Match<IActionResult>(
                authResponce => Ok(authResponce),
                error => Problem(statusCode: StatusCodes.Status401Unauthorized, title: error.Code, detail: error.Description)
            );
        }


        [HttpPost("refreshToken")]
        public async Task<IActionResult> ResfreshToken([FromBody] RefreshTokenRequest request)
        {
            var authResult = await _authRepository.GetRefreshTokenAsync(request.Token, request.RefreshToken);

            return authResult.Match<IActionResult>(
                authResponce => Ok(authResponce),
                error => Problem(statusCode: StatusCodes.Status404NotFound, title: error.Code, detail: error.Description)
            );
        }


        [HttpPut("revoked-refreshToken")]
        public async Task<IActionResult> RevokedRefreshToken([FromBody] RefreshTokenRequest request)
        {
            var authResult = await _authRepository.RevokeRefreshTokenAsync(request.Token, request.RefreshToken);

            return authResult.Match<IActionResult>(
                _ => Ok(),
                error => Problem(statusCode: StatusCodes.Status404NotFound, title: error.Code, detail: error.Description)
            );
        }


        [HttpPost("forget-password")]
        public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordRequest request)
        {
            var result = await _authRepository.SendResetPasswordCodeAsync(request.Email);
            return result.IsT0
                ? NoContent()
                : Problem(statusCode: StatusCodes.Status400BadRequest , title: result.AsT1.Code, detail: result.AsT1.Description);
        }


        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            var result = await _authRepository.ResetPasswordAsync(request);
            return result.IsT0
                ? Ok()
                : Problem(statusCode: StatusCodes.Status400BadRequest, title: result.AsT1.Code, detail: result.AsT1.Description);
        }
    }
}   
