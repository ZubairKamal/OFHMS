using System.Data.SqlClient;
using MyEnums;
using OFHMS.Classes;

namespace OFHMS.Api
{
    /// <summary>spUsersAuthenticate wrapper for API authorization.</summary>
    public static class PermissionService
    {
        /// <summary>True when the user may perform the operation on the object.</summary>
        public static bool Check(Objects obj, Operations op)
        {
            if (!SessionContext.IsAuthenticated) return false;

            var result = DbGateway.Run("spUsersAuthenticate",
                new SqlParameter("@pINUSCODE", System.Data.SqlDbType.Int) { Value = SessionContext.UserId },
                new SqlParameter("@pINAMCODE", System.Data.SqlDbType.Int) { Value = SessionContext.CompanyId },
                new SqlParameter("@pINOBCODE", System.Data.SqlDbType.Int) { Value = (int)obj },
                new SqlParameter("@pINOPCODE", System.Data.SqlDbType.Int) { Value = (int)op });

            // 1001 = INSUFFICINT_PRIVILGES -> deny; anything else (incl. SUCCESS) -> allow,
            // matching legacy AuthenticateUser which only blocks on 1001.
            return result.RetVal != (int)ErrCode.INSUFFICINT_PRIVILGES;
        }
    }
}
