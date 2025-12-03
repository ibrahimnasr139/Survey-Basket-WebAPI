namespace SurveyBasketApi.Services.Repository
{
    public interface IUserService
    {
        Task<OneOf<UserProfileResponce>> GetUserProfileAsync(string userId);
        Task<OneOf<bool>> UpdateProfileAsync(string userId, UpdateProfileRequest request);
        Task<OneOf<bool, Error>> ChangePasswordAsync(string userId, ChangePasswordRequest request);
        Task<List<UserResponce>> GetAllUserAsync();
        Task<OneOf<UserResponce, Error>> GetUserAsync(string userId);
        Task<OneOf<UserResponce, Error>> AddUserAsync(CreateUserRequest request);
        Task<OneOf<bool, Error>> UpdateUserAsync(string userId, UpdateUserRequest request);
        Task<OneOf<bool, Error>> ToggleStatusAync(string userId);
        Task<OneOf<bool, Error>> UnlockAsync(string userId);
    }
}
