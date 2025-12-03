using SurveyBasketApi.Contract.RolesDTO;

namespace SurveyBasketApi.Services.Repository
{
    public interface IRoleService
    {
        Task<IEnumerable<RolesResponce>> GetAllAsync(bool? includeDisabled = false);
        Task<OneOf<RoleDetailResponce, Error>> GetByIdAsync(string id);
        Task<OneOf<RoleDetailResponce, Error>> AddRoleAsync(RoleRequest request);
        Task<OneOf<bool, Error>> UpdateRoleAsync(string id, RoleRequest request);
        Task<OneOf<bool, Error>> ToggleStatusAsync(string id);
    }
}
