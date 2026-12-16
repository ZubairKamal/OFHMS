using System;
using System.Web;
using System.Web.Http;
using OFHMS.Api;

namespace OFHMS.Api
{
    public partial class GlobalAsax : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            GlobalConfiguration.Configure(WebApiConfig.Register);
        }

        // Spec asked to enable session for /api/* in PostAuthorizeRequest – but
        // HttpApplication.Session is not yet acquired at that pipeline stage
        // (throws HttpException). Session acquisition is decided earlier, at
        // AcquireRequestState, based on whether the resolved handler implements
        // IRequiresSessionState – and Web API's HttpControllerHandler does not.
        // So we wrap the handler at PostResolveRequestCache (after routing,
        // before session acquisition) for /api/* paths only. Legacy pages are
        // untouched: their handlers already require session.
        void Application_MapRequestHandler(object sender, EventArgs e)
        {
            var ctx = ((HttpApplication)sender).Context;
            if (!(ctx.Request.Path ?? "").StartsWith("/api", StringComparison.OrdinalIgnoreCase)) return;

            var asyncHandler = ctx.Handler as IHttpAsyncHandler;
            if (asyncHandler != null && !(ctx.Handler is System.Web.SessionState.IRequiresSessionState))
            {
                ctx.Handler = new WebApiSessionHandler(asyncHandler);
            }
        }
    }
}
