using System;
using System.Web;

namespace OFHMS.Api
{
    /// <summary>Read-only view of the legacy session keys.</summary>
    public static class SessionContext
    {
        private static System.Web.SessionState.HttpSessionState S
        {
            get { return HttpContext.Current != null ? HttpContext.Current.Session : null; }
        }

        public static bool IsAuthenticated
        {
            get { return S != null && S["@pINUSCODE"] != null; }
        }

        public static int UserId { get { return ToInt(S != null ? S["@pINUSCODE"] : null); } }
        public static int CompanyId { get { return ToInt(S != null ? S["@pINAMCODE"] : null); } }
        public static string UserName { get { return S != null ? S["@pVCUSNAME"] as string : null; } }
        public static string ServiceName { get { return S != null ? S["@pVCAMDESC"] as string : null; } }

        private static int ToInt(object v)
        {
            int n;
            return v != null && int.TryParse(v.ToString(), out n) ? n : 0;
        }
    }
}
