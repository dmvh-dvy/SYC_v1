using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.Features;
using SYC.Data.DTOs;

namespace SYC.App.Middleware
{
    public class CustomExceptionHandler : IExceptionHandler
    {
        public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            // get error info for maintenance support
            var text = CreateErrorLogContents(exception, httpContext);
            var loggedTime = DateTime.UtcNow;

            // log error info (to file on HD)
            LogError(text, loggedTime);

            // create user-friendly error message in browser
            var errorMessage = SetErrorMessage(httpContext.TraceIdentifier, loggedTime);
            httpContext.Features.Set<IError>(errorMessage);

            // Return false to continue with the default behavior
            // - or - return true to signal that this exception is handled
            return ValueTask.FromResult(false);
        }

        private IEnumerable<string> CreateErrorLogContents(Exception exception, HttpContext context)
        {
            // ERROR / EXCEPTION DATA:
            var errorMessage = exception.Message;
            var stackTrace = exception.StackTrace;

            // CONTEXT DATA:
            //      -   unique error report identifier for communication with user:      *   trace identifier in [ HttpContext ]
            var id = context.TraceIdentifier;

            //      -   what is status code?                                             *   status code [ HttpContext - Response - StatusCode ]
            var statusCode = context.Response.StatusCode;

            //      -   when did the error happen?                                       *   StartTimeUtc in Activity [ HttpContext - Features - IHttpActivityFeature ]
            //                                                                           *   Duration in Activity [ HttpContext - Features - IHttpActivityFeature ]
            var activity = context.Features.GetRequiredFeature<IHttpActivityFeature>().Activity;
            var startDate = activity.StartTimeUtc;
            var duration = activity.Duration;

            //      -   at what location in code? (path or route)                        *   Path in ExceptionHandler   [ HttpContext - Features - IExceptionHandlerFeature ]   or  [ HttpContext - Features - IExceptionHandlerPathFeature ]
            var exceptionHandler = context.Features.GetRequiredFeature<IExceptionHandlerFeature>();
            var path = exceptionHandler.Path;

            // filter and/or order contents when saving to document
            return new string[] { errorMessage, stackTrace!, id, statusCode.ToString(), startDate.ToString(), duration.Seconds.ToString(), path };
        }

        private void LogError(IEnumerable<string> text, DateTime time)
        {
            // create fileName with logging date in naming to save
            var fileName = $"Error_Log[{time.ToString("yyyy-MM-dd-HH-mm")}].txt";

            // create location path for document to save
            var docPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            // save all error content {text} to file {fileName} at location {docPath}
            File.WriteAllLinesAsync(Path.Combine(docPath, fileName), text);
        }

        private ErrorDto SetErrorMessage(string reportId, DateTime time)
        {
            // create custom error message
            var title = "Internal Server Error";

            var line_1 = "The server was unable to complete your request. Please try again later.";
            var line_2 = "If this problem persists, please contact support at support@dmvh.eu .";
            var line_3 = $"Server logs contain details of this error:";
            var line_4 = $"Time: {time.ToString("yyyy-MM-dd-HH-mm")}";
            var line_5 = $"Request ID: {reportId}";

            return new ErrorDto
            {
                Title = title,
                Message = new [] {line_1, line_2, line_3, line_4, line_5 },
            };
        }
    }
}
