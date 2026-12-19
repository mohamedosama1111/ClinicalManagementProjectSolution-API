using Microsoft.AspNetCore.Diagnostics;

namespace ClinicalManagementProject.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        /*
         httpContext --> info about req , response
         exception --> exception that happened
         true --> ex handled
         false --> handler couldn't handle this ex , pass to the next handler
         */
        //public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        //{
        //    IResult result;
        //    if (exception is AppException appEx) //ex : user defined 
        //    {
        //        result = Results.Problem(
        //            statusCode: appEx.StatusCode,
        //            detail: appEx.Message,
        //            instance: httpContext.Request.Path
        //            );
        //    }
        //    else
        //    {
        //        result = Results.Problem(
        //            statusCode: StatusCodes.Status500InternalServerError,
        //            detail: "An unexpected error happened",
        //            instance: httpContext.Request.Path
        //            );
        //    }

        //    await result.ExecuteAsync(httpContext);
        //    /*
        //     1] Set the httpCode
        //     2] Set the response content type [application/json]
        //     3] Serliaze from problemdetails obj to json 
        //     4] write json to the http response

        //     */

        //    return true;
        //}
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var result = exception is AppException appEx
                ? Results.Problem(statusCode: appEx.StatusCode, detail: appEx.Message, instance: httpContext.Request.Path)
                : Results.Problem(statusCode: StatusCodes.Status500InternalServerError, detail: "An unexpected error happened", instance: httpContext.Request.Path);

            await result.ExecuteAsync(httpContext);
            return true;
        }
    }
}