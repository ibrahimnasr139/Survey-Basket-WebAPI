namespace SurveyBasketApi.Abstractions.Errors
{
    public class QuestionErrors
    {
        public static readonly Error QuestionNotAdded =
            new Error("Question.NotAdded", "The question could not be added.");

        public static readonly Error QuestionNotFound =
            new Error("Question.NotFound", "The question was not found.");

        public static readonly Error QuestionDuplicated =
            new Error("Question.Duplicated", "A question with the same content already exists.");
    }
}
