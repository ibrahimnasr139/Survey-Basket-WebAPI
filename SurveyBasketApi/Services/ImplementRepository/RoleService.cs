using SurveyBasketApi.Contract.RolesDTO;

namespace SurveyBasketApi.Services.ImplementRepository
{
    public class RoleService : IRoleService
    {
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IMapper _mapper;
        private readonly AppDbContext _context;

        public RoleService(RoleManager<ApplicationRole> roleManager, IMapper mapper, AppDbContext context)
        {
            this._roleManager = roleManager;
            this._mapper = mapper;
            this._context = context;
        }

        public async Task<IEnumerable<RolesResponce>> GetAllAsync(bool? includeDisabled = false)
        {
            var roles = await _roleManager.Roles
                .Where(r => !r.IsDefault && (!r.IsDeleted || includeDisabled == true))
                .ToListAsync();
            return _mapper.Map<IEnumerable<RolesResponce>>(roles);
        }

        public async Task<OneOf<RoleDetailResponce, Error>> GetByIdAsync(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role is null)
                return RoleError.RoleNotFound;

            var permissions = await _roleManager.GetClaimsAsync(role);

            var responce = new RoleDetailResponce
            {
                Id = role.Id,
                Name = role.Name!,
                IsDeleted = role.IsDeleted,
                Permissions = permissions.Select(p => p.Value)
            };
            return responce;
        }

        public async Task<OneOf<RoleDetailResponce, Error>> AddRoleAsync(RoleRequest request)
        {
            var roleIsExsit = await _roleManager.FindByNameAsync(request.Name);
            if (roleIsExsit is not null)
                return RoleError.RoleAlreadyExsit;

            var allowedPermissions = Permissions.GetAllPermissions();
            if (request.Permissions.Except(allowedPermissions).Any())
                return RoleError.InvalidPermissions;

            var role = new ApplicationRole
            {
                Name = request.Name,
                ConcurrencyStamp = Guid.NewGuid().ToString()
            };

            var result = await _roleManager.CreateAsync(role);
            if (result.Succeeded)
            {
                var claims = request.Permissions
                    .Select(p => new IdentityRoleClaim<string>
                    {
                        ClaimType = Permissions.Type,
                        ClaimValue = p,
                        RoleId = role.Id
                    }).ToList();

                await _context.AddRangeAsync(claims);
                await _context.SaveChangesAsync();

                var responce = new RoleDetailResponce
                {
                    Id = role.Id,
                    Name = role.Name!,
                    Permissions = request.Permissions
                };
                return responce;
            }
            var error = result.Errors.First();
            return new Error(error.Code, error.Description);
        }

        public async Task<OneOf<bool, Error>> UpdateRoleAsync(string id ,RoleRequest request)
        {
            var roleIsExists = await _roleManager.Roles.AnyAsync(r => r.Name == request.Name && r.Id != id);
            if (roleIsExists)
                return RoleError.RoleAlreadyExsit;

            var role = await _roleManager.FindByIdAsync(id);
            if (role is null)
                return RoleError.RoleNotFound;

            var allowedPermissions = Permissions.GetAllPermissions();
            if (request.Permissions.Except(allowedPermissions).Any())
                return RoleError.InvalidPermissions;

            role.Name = request.Name;
            var result = await _roleManager.UpdateAsync(role);

            if (result.Succeeded)
            {
                var currentPermissions = await _context.RoleClaims
                    .Where(x => x.RoleId == id && x.ClaimType == Permissions.Type)
                    .Select(x => x.ClaimValue)
                    .ToListAsync();

                var newPermissions = request.Permissions.Except(currentPermissions)
                    .Select(p => new IdentityRoleClaim<string>
                    {
                        ClaimType = Permissions.Type,
                        ClaimValue = p,
                        RoleId = role.Id
                    });

                var removedPermissions = currentPermissions.Except(request.Permissions);

                await _context.RoleClaims
                    .Where(p => p.RoleId == id && removedPermissions.Contains(p.ClaimValue))
                .ExecuteDeleteAsync();


                await _context.AddRangeAsync(newPermissions);
                await _context.SaveChangesAsync();
                return true;
            }
            var error = result.Errors.First();
            return new Error(error.Code, error.Description);
        }

        public async Task<OneOf<bool, Error>> ToggleStatusAsync(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if(role is null)
                return RoleError.RoleNotFound;

            role.IsDeleted = !role.IsDeleted;
            await _roleManager.UpdateAsync(role);
            return true;
        }
    }
}