
namespace SurveyBasketApi.Authentication.Filter
{
    public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
    {
        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            var user = context.User.Identity;
            if (user is null || !user.IsAuthenticated)
                return;
            
            if(context.User.Claims.Any(c => c.Type == Permissions.Type && c.Value == requirement.Permission))
                context.Succeed(requirement);
            return;
        }
    }
}
