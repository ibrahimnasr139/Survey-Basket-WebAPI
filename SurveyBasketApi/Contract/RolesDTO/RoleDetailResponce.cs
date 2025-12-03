namespace SurveyBasketApi.Contract.RolesDTO
{
    public class RoleDetailResponce
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public bool IsDeleted { get; set; }
        public IEnumerable<string> Permissions { get; set; }
    }
}
