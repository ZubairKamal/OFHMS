using System.Net;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using MyEnums;

namespace OFHMS.Api
{
    /// <summary>Requires session + spUsersAuthenticate permission, else 401/403 JSON.</summary>
    public class RequirePermissionAttribute : ActionFilterAttribute
    {
        private readonly Objects _obj;
        private readonly Operations _op;

        public RequirePermissionAttribute(Objects obj, Operations op)
        {
            _obj = obj; _op = op;
        }

        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            if (!SessionContext.IsAuthenticated)
            {
                actionContext.Response = actionContext.Request.CreateResponse(
                    HttpStatusCode.Unauthorized, ApiResult.Fail(401, "Authentication required"));
                return;
            }
            if (!PermissionService.Check(_obj, _op))
            {
                actionContext.Response = actionContext.Request.CreateResponse(
                    HttpStatusCode.Forbidden, ApiResult.Fail(403, ErrorMap.ToMessage((int)ErrCode.INSUFFICINT_PRIVILGES)));
            }
        }
    }
}
