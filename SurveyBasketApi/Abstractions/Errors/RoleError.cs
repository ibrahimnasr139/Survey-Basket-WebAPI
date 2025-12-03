namespace SurveyBasketApi.Abstractions.Errors
{
    public class RoleError
    {
        public static readonly Error RoleNotFound =
            new Error("Role.NotFound", "The Spacific Role was not Found.");

        public static readonly Error RoleAlreadyExsit =
            new Error("Role.AlreadyExsit", "The Role with the Spacific Name already Exsit.");

        public static readonly Error InvalidPermissions =
            new Error("Role.InvalidPermissions", "One or more of the provided permissions are invalid.");
    }
}
