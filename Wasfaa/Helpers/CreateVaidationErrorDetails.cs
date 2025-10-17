namespace Wasfa.Helpers
{
    public static class CreateVaidationErrorDetails
    {
        public static HttpValidationProblemDetails Create(string code, string[] errors)
        {
            var errosDetails = new Dictionary<string, string[]> { { code, errors } };
            return new HttpValidationProblemDetails(errosDetails);
        }
    }
}
