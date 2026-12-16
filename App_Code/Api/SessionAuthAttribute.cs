using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;

namespace OFHMS.Api
{
    /// <summary>Returns 401 JSON when the legacy session is empty.</summary>
    public class SessionAuthAttribute : AuthorizeAttribute
    {
        protected override bool IsAuthorized(HttpActionContext actionContext)
        {
            return SessionContext.IsAuthenticated;
        }

        protected override void HandleUnauthorizedRequest(HttpActionContext actionContext)
        {
            actionContext.Response = actionContext.Request.CreateResponse(
                HttpStatusCode.Unauthorized,
                ApiResult.Fail(401, "Authentication required"));
        }
    }
}
