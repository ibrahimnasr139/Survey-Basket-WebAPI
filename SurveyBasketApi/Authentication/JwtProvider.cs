using Newtonsoft.Json;
using System.Security.Cryptography;
namespace SurveyBasketApi.Authentication
{
    public class JwtProvider : IJwtProvider
    {
        private readonly JwtOptions _jwtoptions;
        public JwtProvider(IOptions<JwtOptions> jwtoptions )
        {
            _jwtoptions = jwtoptions.Value;
        }

        // To Genrate JwtToken
        public (string token, int expiresIn) GenerateToken(ApplicationUser user, IEnumerable<string> roles, IEnumerable<string> permissions)
        {
            // 1] Claims
            List<Claim> claims = new List<Claim>()
            {
                new Claim(JwtRegisteredClaimNames.Sub , user.Id),
                new Claim(JwtRegisteredClaimNames.Email , user.Email!),
                new Claim(JwtRegisteredClaimNames.GivenName , user.FirstName),
                new Claim(JwtRegisteredClaimNames.FamilyName , user.LastName),
                new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),
                new Claim(nameof(roles), JsonConvert.SerializeObject(roles), JsonClaimValueTypes.JsonArray),
                new Claim(nameof(Permissions), JsonConvert.SerializeObject(permissions), JsonClaimValueTypes.JsonArray)
            };

            // 2] Security Key
            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtoptions.Key));

            // 3] Signin Credential
            var signingCredential = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            // 5] Create Token  
            var token = new JwtSecurityToken(
                issuer: _jwtoptions.Issuer,
                audience: _jwtoptions.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtoptions.ExpiryMinutes),
                signingCredentials: signingCredential
            );

            // 6] return Token
            return (token: new JwtSecurityTokenHandler().WriteToken(token), expiresIn: _jwtoptions.ExpiryMinutes * 60);
        }


        // To Validate JwtToken If Valid return [UserId]
        public string? ValidateToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtoptions.Key));

            try
            {
                tokenHandler.ValidateToken(token, new TokenValidationParameters { 
                    IssuerSigningKey = symmetricSecurityKey,
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero,
                },out SecurityToken validatedToken);

                var jwtToken = (JwtSecurityToken) validatedToken;
                return jwtToken.Claims.First(jt => jt.Type == JwtRegisteredClaimNames.Sub).Value;
            }
            catch
            {
                return null;
            }
        }


        // To Genrate RefreshToken
        public string GenerateRefreshToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        }
    }
}
