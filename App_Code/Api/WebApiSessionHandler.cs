using System;
using System.Web;
using System.Web.SessionState;

namespace OFHMS.Api
{
    /// <summary>
    /// Web API's HttpControllerHandler does not implement IRequiresSessionState,
    /// so SessionStateModule skips session acquisition for /api/* requests
    /// (HttpContext.Session == null). Global.asax wraps the resolved handler in
    /// this decorator at PostResolveRequestCache — before AcquireRequestState —
    /// so session is acquired normally and controllers see the same
    /// ASP.NET_SessionId session the legacy pages use.
    /// </summary>
    public class WebApiSessionHandler : IHttpAsyncHandler, IRequiresSessionState
    {
        private readonly IHttpAsyncHandler _inner;

        public WebApiSessionHandler(IHttpAsyncHandler inner)
        {
            _inner = inner;
        }

        public void ProcessRequest(HttpContext context)
        {
            _inner.ProcessRequest(context);
        }

        public IAsyncResult BeginProcessRequest(HttpContext context, AsyncCallback cb, object extraData)
        {
            return _inner.BeginProcessRequest(context, cb, extraData);
        }

        public void EndProcessRequest(IAsyncResult result)
        {
            _inner.EndProcessRequest(result);
        }

        public bool IsReusable
        {
            get { return _inner.IsReusable; }
        }
    }
}
