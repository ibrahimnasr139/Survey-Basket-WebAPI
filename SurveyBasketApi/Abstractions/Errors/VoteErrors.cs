namespace SurveyBasketApi.Abstractions.Errors
{
    public class VoteErrors
    {
        public static readonly Error AlreadyVoting =
            new Error("Vote.AlreadyVote", "This User already Voted for this poll.");

        public static readonly Error InvalidQuestion =
            new Error("Vote.InvalidQuestion", "invalid Question.");
    }
}
