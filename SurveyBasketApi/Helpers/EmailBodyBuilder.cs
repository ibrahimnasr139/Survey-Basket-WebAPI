namespace SurveyBasketApi.Helpers
{
    public static class EmailBodyBuilder
    {
        public static string GenrateEmailBody(string template, Dictionary<string, string> templateModel)
        {
            // To Get Path Of Template in my App
            var templatePath = $"{Directory.GetCurrentDirectory()}/Templates/{template}.html";

            // To Read a Template
            var streamReader = new StreamReader(templatePath);

            // All Body Of Template in [ body ]
            var body = streamReader.ReadToEnd();
            streamReader.Close();

            // To Replace a PlaceHolder in template to data of user
            foreach (var item in templateModel)
                body = body.Replace(item.Key, item.Value);

            return body;
        }
    }
}
