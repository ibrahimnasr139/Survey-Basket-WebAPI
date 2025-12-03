namespace SurveyBasketApi.Abstractions.Errors
{
    public static class UserErrors
    {
        public static readonly Error UserNotFound =
          new Error("USER_NOTFOUNDUSER", "User Not Found.");

        public static readonly Error InvalidCredentials = 
            new Error("USER_INVALID_CREDENTIALS", "Inavlid UserName Or Password.");

        public static readonly Error InvalidToken = 
            new Error("USER_INVALID_TOKEN", "The provided Token is invalid Or Expired.");

        public static readonly Error InvalidRefreshToken = 
            new Error("USER_INVALID_REFRESHTOKEN", "The provided Refresh Token is invalid Or Expired.");

        public static readonly Error DuplicatedEmail =
            new Error("USER_DUPLICATEDEMAIL", "Another user With the same email is already exists.");

        public static readonly Error LockedUser =
            new Error("USER_LOCKEDUSER", "Your Account Is Locked, Please Contact Your Adminstrator.");

        public static readonly Error DisabledUser =
            new Error("USER_DISABLEDUSER", "Please Contact Your Adminstrator.");

        public static readonly Error EmailNotConfirmed = 
            new Error("USER_EMAILNOTCONFIRMED", "Email Is Not Confirmed.");

        public static readonly Error InavalidCode = 
            new Error("USER_INVALIDCODE", "Invalid Code.");

        public static readonly Error AlreadyConfirmed =
            new Error("USER_ALREADYCONFIRMATION", "This Email Already Confirmed.");

        public static readonly Error EmailNotFound =
            new Error("USER_EMAILNOTFOUND", "Email Not Found.");

        public static readonly Error InavlidRole =
            new Error("USER_INVALIDROLE", "Invalid Role.");
    }
}
