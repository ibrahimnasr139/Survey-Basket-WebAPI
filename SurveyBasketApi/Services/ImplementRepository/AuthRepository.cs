using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.WebUtilities;

namespace SurveyBasketApi.Services.ImplementRepository
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtProvider _jwtProvider;
        private readonly IMapper _mapper;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<AuthRepository> _logger;
        private readonly IEmailSender _emailSender;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private readonly int _refreshTokenExpiryDays = 14; 

        public AuthRepository(AppDbContext context,
            UserManager<ApplicationUser> userManager,
            IJwtProvider jwtProvider,
            IMapper mapper,
            SignInManager<ApplicationUser> signInManager,
            ILogger<AuthRepository> logger,
            IEmailSender emailSender,
            IHttpContextAccessor httpContextAccessor)
        {
            this._context = context;
            this._userManager = userManager;
            this._jwtProvider = jwtProvider;
            this._mapper = mapper;
            this._signInManager = signInManager;
            this._logger = logger;
            this._emailSender = emailSender;
            this._httpContextAccessor = httpContextAccessor;
        }

        public async Task<OneOf<AuthResponce,Error>> GetTokenAsync(string email, string password)
        {
            // 1] Check Email :- 
            ApplicationUser? user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                return UserErrors.InvalidCredentials;

            // 2] Check User Not Disabled :-
            if (user.IsDisabled)
                return UserErrors.DisabledUser;

            // 3] Check Password And Check User Confirmed Email :-
            var IsValidPassword = await _signInManager.PasswordSignInAsync(user, password, false, true);

            if (IsValidPassword.Succeeded)
            {
                // 4] Generate JWT Token :-
                (IEnumerable<string> userRoles, IEnumerable<string> userPermissions) = await GetUserRolesAndPermissions(user);
                (string token, int expiration) = _jwtProvider.GenerateToken(user, userRoles, userPermissions);

                // 5] Generate RefreshToken :-
                var refreshToken = _jwtProvider.GenerateRefreshToken();

                // 6] Add RefershToken In DataBase
                user.RefreshTokens.Add(
                    new RefreshToken()
                    {
                        Token = refreshToken,
                        ExpiresAt = DateTime.UtcNow.AddDays(_refreshTokenExpiryDays)
                    }
                );
                await _userManager.UpdateAsync(user);

                // 7] Return new AuthResponce() :-
                return new AuthResponce()
                {
                    Id = user.Id,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Token = token,
                    ExpiresIn = expiration,
                    RefreshToken = refreshToken,
                    RefreshTokenExpiration = DateTime.UtcNow.AddDays(_refreshTokenExpiryDays)
                };
            }

            var error = IsValidPassword.IsNotAllowed ? UserErrors.EmailNotConfirmed: IsValidPassword.IsLockedOut
                    ? UserErrors.LockedUser : UserErrors.InvalidCredentials;

            return new Error(error.Code, error.Description);
        }

        public async Task<OneOf<AuthResponce,Error>> GetRefreshTokenAsync(string token, string refreshToken)
        {
            // 1] Get UserId From JwtToken Which Sending By Request
            var userId = _jwtProvider.ValidateToken(token);
            if (userId is null)
                return UserErrors.InvalidToken;

            // 2] Get this User Which Had a UserId
            var User = await _userManager.Users.Include(u => u.RefreshTokens).FirstOrDefaultAsync(u => u.Id == userId);
            if (User is null)
                return UserErrors.InvalidCredentials;

            // 3] Check User Is Disabled
            if (User.IsDisabled)
                return UserErrors.DisabledUser;

            // 4] Check User Is Locked 
            if (User.LockoutEnd > DateTime.UtcNow)
                return UserErrors.DisabledUser;

            // 5] Check [User] Already Have Same [refreshToken] Sending with request and Still Dont Expire Or Not
            var UserRefreshToken = User.RefreshTokens.FirstOrDefault(x => x.Token == refreshToken && x.IsActive);
            if (UserRefreshToken is null) 
                return UserErrors.InvalidRefreshToken;

            // 6] If [refreshToken] Is Active --> Update [RevokedAt] To Sign This RefreshToken IsRevoked
            UserRefreshToken.RevokedAt = DateTime.UtcNow;
            UserRefreshToken.IsRevoked = true;

            // 7] Geneate New [JwtToken] & New [RefreshToken]
            (IEnumerable<string> userRoles, IEnumerable<string> userPermissions) = await GetUserRolesAndPermissions(User);
            (string newToken, int newExpiration) = _jwtProvider.GenerateToken(User, userRoles, userPermissions);

            var RefreshToken = _jwtProvider.GenerateRefreshToken();

            // 8] Update RefershToken Table
            User.RefreshTokens.Add(new RefreshToken()
            {
                Token = RefreshToken,
                ExpiresAt = DateTime.UtcNow.AddDays(_refreshTokenExpiryDays)
            });
            await _userManager.UpdateAsync(User);

            // 9] return [AuthResponce]
            return new AuthResponce()
            {
                Id = User.Id,
                Email = User.Email,
                FirstName = User.FirstName,
                LastName = User.LastName,
                Token = newToken,
                ExpiresIn = newExpiration,
                RefreshToken = RefreshToken,
                RefreshTokenExpiration = DateTime.UtcNow.AddDays(_refreshTokenExpiryDays)
            };

        }

        public async Task<OneOf<bool,Error>> RevokeRefreshTokenAsync(string token, string refreshToken)
        {
            // 1] Get UserId From JwtToken After Check Is Valid
            var UserId = _jwtProvider.ValidateToken(token);
            if (UserId is null)
                return UserErrors.InvalidToken;

            // 2] Get User From DB For This User Have a UserId
            var User = await _userManager.Users.Include(u => u.RefreshTokens).FirstOrDefaultAsync(u => u.Id == UserId);
            if (User is null) 
                return UserErrors.InvalidCredentials;

            // 3] Check RefreshToken From User Match RefreshToken In DB Or Not
            var UserRefreshToken = User.RefreshTokens.FirstOrDefault(urt => urt.Token == refreshToken && urt.IsActive);
            if (UserRefreshToken is null) 
                return UserErrors.InvalidRefreshToken;

            // 4] Case RefreshToken From User Match RefreshToken In DB --> Update Revoked In DB
            UserRefreshToken.RevokedAt = DateTime.UtcNow;
            UserRefreshToken.IsRevoked = true;
            await _userManager.UpdateAsync(User);

            return true;
        }

        public async Task<OneOf<bool, Error>> RegisterAsync(RegisterRequest request)
        {
            var emailExsist = await _userManager.Users.AnyAsync(u => u.Email == request.Email);
            if (emailExsist)
                return UserErrors.DuplicatedEmail;

            var newUser = _mapper.Map<ApplicationUser>(request);
            newUser.UserName = request.Email;

            var result = await _userManager.CreateAsync(newUser, request.Password);
            if (result.Succeeded)
            {
                var code = await _userManager.GenerateEmailConfirmationTokenAsync(newUser);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

                _logger.LogInformation("Confirmation Code: {code}", code);


                await SendConfirmationEmail(newUser, code);
                return true;
            }

            var error = result.Errors.First();
            return new Error(error.Code, error.Description);
        }

        public async Task<OneOf<bool, Error>> ConfirmEmailAsync(ConfirmEmailRequest request)
        {
            var user = await _userManager.FindByIdAsync(request.UserId);
            if (user is null)
                return UserErrors.InavalidCode;

            if (user.EmailConfirmed)
                return UserErrors.AlreadyConfirmed;

            var code = request.Code;
            try
            {
                code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            }
            catch (FormatException)
            {
                return UserErrors.InavalidCode;
            }

            var result = await _userManager.ConfirmEmailAsync(user, code);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, DefaultRoles.Member);
                return true;
            }
            var error = result.Errors.First();
            return new Error(error.Code, error.Description);
        }

        public async Task<OneOf<bool, Error>> ResendConfirmationEmailAsync(ResendConfirmationEmailRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user is null)
                return UserErrors.EmailNotFound;

            if (user.EmailConfirmed)
                return UserErrors.AlreadyConfirmed;

            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

            _logger.LogInformation("Confirmation Code: {code}", code);

            await SendConfirmationEmail(user, code);

            return true;
        }

        public async Task<OneOf<bool,Error>> SendResetPasswordCodeAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user is null)
                return true;

            if (!user.EmailConfirmed)
                return UserErrors.EmailNotConfirmed;

            var code = await _userManager.GeneratePasswordResetTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            _logger.LogInformation("Reset Code {code}: ", code);
            await SendResetPasswordEmail(user, code);
            return true;
        }

        public async Task<OneOf<bool,Error>> ResetPasswordAsync(ResetPasswordRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user is null || !user.EmailConfirmed)
                return UserErrors.InavalidCode;

            IdentityResult result ;
            var code = request.Code;
            try
            {
                code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
                result = await _userManager.ResetPasswordAsync(user, code, request.NewPassword);
            }
            catch(FormatException)
            {
                result = IdentityResult.Failed(_userManager.ErrorDescriber.InvalidToken());
            }

            if(result.Succeeded)
                return true;

            var error = result.Errors.First();
            return new Error(error.Code, error.Description);
        }
         


        private async Task<(IEnumerable<string> userRoles, IEnumerable<string> userPermissions)> GetUserRolesAndPermissions(ApplicationUser user)
        {
            var userRoles = await _userManager.GetRolesAsync(user);

            var userPermissions = await (from role in _context.Roles
                                         join permission in _context.RoleClaims
                                         on role.Id equals permission.RoleId
                                         where userRoles.Contains(role.Name!)
                                         select permission.ClaimValue
                                        ).Distinct().ToListAsync();
            return (userRoles, userPermissions);
        }

        private async Task SendConfirmationEmail(ApplicationUser user , string code)
        {
            var origin = _httpContextAccessor.HttpContext?.Request.Headers.Origin;

            var placeHolder = new Dictionary<string, string>()
            {
                {"{{name}}",user.FirstName},
                {"{{action_url}}",$"{origin}/auth/emailConfirmation?userId={user.Id}&code={code}"}
            };

            var emailBody = EmailBodyBuilder.GenrateEmailBody("EmailConfirmation", placeHolder);

            BackgroundJob.Enqueue(() => _emailSender.SendEmailAsync(user.Email!, "Survey Basket:- Email Confiramtion!!!", emailBody));
            await Task.CompletedTask;
        }

        private async Task SendResetPasswordEmail(ApplicationUser user, string code)
        {
            var origin = _httpContextAccessor.HttpContext?.Request.Headers.Origin;

            var placeHolder = new Dictionary<string, string>()
            {
                {"{{name}}",user.FirstName},
                {"{{action_url}}",$"{origin}/auth/forgetPassword?email={user.Email}&code={code}"}
            };

            var emailBody = EmailBodyBuilder.GenrateEmailBody("ForgetPassword", placeHolder);
            BackgroundJob.Enqueue(() => _emailSender.SendEmailAsync(user.Email!, $"Survey Basket: Change Password", emailBody));
            await Task.CompletedTask;
        }
    }
}
