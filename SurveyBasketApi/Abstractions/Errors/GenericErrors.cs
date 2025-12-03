namespace SurveyBasketApi.Abstractions.Errors
{
    public class GenericErrors
    {
        public static readonly Error ItemNotFound = 
            new Error("Item.NotFound", "The Spacific Item was not Found.");
    }
}
