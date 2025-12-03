namespace SurveyBasketApi.Contract.RolesDTO
{
    public class RoleRequest
    {   
        public string Name { get; set; } 
        public IEnumerable<string> Permissions { get; set; }
    }
}
