namespace SurveyBasketApi.Abstractions.Errors
{
    public class PollErrors
    {
        public static readonly Error PollNotFound =
            new Error("Poll.NotFound", "The Spacific Poll was not Found.");

        public static readonly Error PollNotAdded =
            new Error("Poll.NotFound", "The Spacific Poll was not Added.");

        public static readonly Error PollNotUpdated =
            new Error("Poll.NotUpdated", "The specified Poll was not Found.");

        public static readonly Error PollTitleDuplicated =
            new Error("Poll.TitleDuplicated", "Another Poll With the same title is already exists.");

        public static readonly Error PollNotPublished =
            new Error("Poll.NotPublished", "There is not found poll published");
    }
}
