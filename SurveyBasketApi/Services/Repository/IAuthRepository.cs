namespace SurveyBasketApi.Services.Repository
{
    public interface IAuthRepository
    {
        Task<OneOf<AuthResponce, Error>> GetTokenAsync(string email , string password); 
        Task<OneOf<AuthResponce,Error>> GetRefreshTokenAsync(string token , string refreshToken); 
        Task<OneOf<bool,Error>> RevokeRefreshTokenAsync(string token , string refreshToken); 
        Task<OneOf<bool,Error>> RegisterAsync(RegisterRequest request); 
        Task<OneOf<bool,Error>> ConfirmEmailAsync(ConfirmEmailRequest request);
        Task<OneOf<bool,Error>> ResendConfirmationEmailAsync(ResendConfirmationEmailRequest request);
        Task<OneOf<bool,Error>> SendResetPasswordCodeAsync(string email);
        Task<OneOf<bool, Error>> ResetPasswordAsync(ResetPasswordRequest request);
    }
}
