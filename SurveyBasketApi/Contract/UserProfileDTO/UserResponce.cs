namespace SurveyBasketApi.Contract.UserProfileDTO
{
    public class UserResponce
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public bool IsDisabled { get; set; }
        public IEnumerable<string> Roles { get; set; }
    }
}
