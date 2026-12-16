using System;
using System.Net.Http;
using System.Web.Http.Filters;

namespace OFHMS.Api
{
    /// <summary>Turns ApiException into the mapped HTTP status + ApiResult JSON.</summary>
    public class ApiExceptionFilterAttribute : ExceptionFilterAttribute
    {
        public override void OnException(HttpActionExecutedContext actionExecutedContext)
        {
            var ex = actionExecutedContext.Exception as ApiException;
            if (ex == null) return; // let Web API default handling take other errors

            actionExecutedContext.Response = actionExecutedContext.Request.CreateResponse(
                (System.Net.HttpStatusCode)ex.HttpStatus,
                ApiResult.Fail(ex.HttpStatus, ex.Message));
            actionExecutedContext.Exception = null;
        }
    }
}
