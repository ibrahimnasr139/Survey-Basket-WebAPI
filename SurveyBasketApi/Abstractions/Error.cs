namespace SurveyBasketApi.Abstractions
{
    public class Error
    {
        public string Code { get; set; }
        public string Description { get; set; }
        public Error(string Code , string Description)
        {
            this.Code = Code;
            this.Description = Description;
        }

        public static readonly Error None = new Error(string.Empty, string.Empty);
    }
}
