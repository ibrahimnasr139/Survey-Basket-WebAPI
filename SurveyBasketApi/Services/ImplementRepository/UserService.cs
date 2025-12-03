using System.Formats.Asn1;

namespace SurveyBasketApi.Services.ImplementRepository
{
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManger;
        private readonly AppDbContext _context;

        public UserService(UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager, AppDbContext context)
        {
            this._userManager = userManager;
            this._roleManger = roleManager;
            this._context = context;
        }

        public async Task<OneOf<UserProfileResponce>> GetUserProfileAsync(string userId)
        {
            var user = await _userManager.Users
                .Where(u => u.Id == userId)
                .Select(u => new UserProfileResponce
                {
                    Email = u.Email!,
                    UserName = u.UserName!,
                    FirstName = u.FirstName,
                    LastName = u.LastName
                }).SingleAsync();

            return user;
        }

        public async Task<OneOf<bool>> UpdateProfileAsync(string userId, UpdateProfileRequest request)
        {
            // 1] Way 
            //var user = await _userManager.FindByIdAsync(userId);
            //user!.FirstName = request.FirstName;
            //user.LastName = request.LastName;
            //await _userManager.UpdateAsync(user);


            // 2] Best Way
            await _userManager.Users
                .Where(u => u.Id == userId)
                .ExecuteUpdateAsync(setters =>
                    setters
                        .SetProperty(x => x.FirstName, request.FirstName)
                        .SetProperty(x => x.LastName, request.LastName)
                );

            return true;
        }

        public async Task<OneOf<bool, Error>> ChangePasswordAsync(string userId, ChangePasswordRequest request)
        {
            var user = await _userManager.FindByIdAsync(userId);
            var result = await _userManager.ChangePasswordAsync(user!, request.CurrentPassword, request.NewPassword);

            if (result.Succeeded)
                return true;

            var error = result.Errors.First();
            return new Error(error.Code, error.Description);
        }

        public async Task<List<UserResponce>> GetAllUserAsync()
        {
            var response = await (from u in _context.Users
                                  join ur in _context.UserRoles
                                  on u.Id equals ur.UserId
                                  join r in _context.Roles
                                  on ur.RoleId equals r.Id
                                  where r.Name != DefaultRoles.Member
                                  select new
                                  {
                                      u.Id,
                                      u.FirstName,
                                      u.LastName,
                                      u.Email,
                                      u.IsDisabled,
                                      RoleName = r.Name
                                  })
                                .GroupBy(x => new
                                {
                                    x.Id,
                                    x.FirstName,
                                    x.LastName,
                                    x.Email,
                                    x.IsDisabled
                                })
                                .Select(g => new UserResponce
                                {
                                    Id = g.Key.Id,
                                    FirstName = g.Key.FirstName,
                                    LastName = g.Key.LastName,
                                    Email = g.Key.Email,
                                    IsDisabled = g.Key.IsDisabled,
                                    Roles = g.Select(x => x.RoleName).ToList()
                                }).ToListAsync();

            return response;
        }

        public async Task<OneOf<UserResponce, Error>> GetUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            var responce = new UserResponce
            {
                Id = user!.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
                IsDisabled = user.IsDisabled,
                Roles = await _userManager.GetRolesAsync(user)
            };
            return responce;
        }

        public async Task<OneOf<UserResponce, Error>> AddUserAsync(CreateUserRequest request)
        {
            var emailIsExsited = await _userManager.FindByEmailAsync(request.Email);
            if (emailIsExsited is not null)
                return UserErrors.DuplicatedEmail;

            var allowedRoles = await _roleManger.Roles.ToListAsync();
            if (request.Roles.Except(allowedRoles.Select(r => r.Name)).Any())
                return UserErrors.InavlidRole;

            var user = new ApplicationUser
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                UserName = request.Email,
                EmailConfirmed = true
            };
            var result = await _userManager.CreateAsync(user, request.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRolesAsync(user, request.Roles);

                var responce = new UserResponce
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email!,
                    IsDisabled = user.IsDisabled,
                    Roles = request.Roles
                };
                return responce;
            }
            var error = result.Errors.First();
            return new Error(error.Code, error.Description);
        }

        public async Task<OneOf<bool, Error>> UpdateUserAsync(string userId, UpdateUserRequest request)
        {
            var emailExsit = await _context.Users.AnyAsync(u => u.Email == request.Email && u.Id != userId);
            if (emailExsit)
                return UserErrors.DuplicatedEmail;

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            var allowedRoles = await _roleManger.Roles.ToListAsync();
            if (request.Roles.Except(allowedRoles.Select(r => r.Name)).Any())
                return UserErrors.InavlidRole;

            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.Email = request.Email;
            user.UserName = request.Email;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
               await _context.UserRoles
                    .Where(ur => ur.UserId == userId)
                    .ExecuteDeleteAsync();

                await _userManager.AddToRolesAsync(user, request.Roles);
                return true;
            }
            var error = result.Errors.First();
            return new Error(error.Code, error.Description);
        }

        public async Task<OneOf<bool,Error>> ToggleStatusAync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return UserErrors.UserNotFound;

            user.IsDisabled = !user.IsDisabled;
            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
                return true;

            var error = result.Errors.First();
            return new Error(error.Code, error.Description);
        }

        public async Task<OneOf<bool,Error>> UnlockAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if(user is null)
                return UserErrors.UserNotFound;
            
            var result = await _userManager.SetLockoutEndDateAsync(user, null);

            if (result.Succeeded)
                return true;

            var error = result.Errors.First();
            return new Error(error.Code, error.Description);
        }
    }
}