namespace SurveyBasketApi.Authentication.Filter
{
    public class PermissionRequirement : IAuthorizationRequirement
    {
        public string Permission { get; }
        public PermissionRequirement(string permission)
        {
            this.Permission = permission;
        }
    }
}
