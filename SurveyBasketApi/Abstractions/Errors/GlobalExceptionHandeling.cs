namespace SurveyBasketApi.Abstractions.Errors
{
    public class GlobalExceptionHandeling : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandeling> logger;
        public GlobalExceptionHandeling(ILogger<GlobalExceptionHandeling> logger)
        {
            this.logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            logger.LogError(exception, "An unhandled exception occurred: {Message}.",exception.Message);

            var ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Internal Server Error.",
                Detail = exception.Message,
                Type = "https://stackoverflow.com/questions/32830923/500-internal-server-error-when-trying-to-execute-curl"
            };

            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await httpContext.Response.WriteAsJsonAsync(ProblemDetails, cancellationToken);
            return true;
        }
    }
}
