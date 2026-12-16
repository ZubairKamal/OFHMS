using System;
using System.Web.Http;
using MyEnums;

namespace OFHMS.Api.Controllers
{
    /// <summary>
    /// User privileges sub-resource — mirrors the OrderDetail grid in UC/Users.ascx
    /// (spUsprvGrid / spUsprvAdd / spUsprvDelete). VCOPCODE stores a cumulative
    /// comma-separated op list (e.g. "10, 20, 30, 40, 50, 60") chosen from spYoprnCombo.
    /// Legacy checked only Objects.USERS.VIEW at page level; reads require VIEW,
    /// mutations require EDIT (documented tightening — USPRV object grants are
    /// not uniformly assigned, so gating on them would break existing admins).
    /// </summary>
    [RoutePrefix("api/users/{userId:int}/privileges"), SessionAuth]
    public class UserPrivilegesController : ApiController
    {
        /// <summary>GET — privilege rows for the user (spUsprvGrid).</summary>
        [HttpGet, Route(""), RequirePermission(Objects.USERS, Operations.VIEW)]
        public IHttpActionResult List(int userId)
        {
            var result = DbGateway.Run("spUsprvGrid",
                new System.Data.SqlClient.SqlParameter("@pINUSCODE", System.Data.SqlDbType.Int) { Value = userId });
            DbGateway.ThrowOnError(result.RetVal);
            return Json(ApiResult.Success(new { items = UsersController.Rows(result.Table) }));
        }

        /// <summary>POST — add object+operation grant (spUsprvAdd).</summary>
        [HttpPost, Route(""), RequirePermission(Objects.USERS, Operations.EDIT)]
        public IHttpActionResult Create(int userId, PrivilegeRequest req)
        {
            if (req == null) return Json(ApiResult.Fail(400, "Request body required"));

            var result = DbGateway.Run("spUsprvAdd",
                new System.Data.SqlClient.SqlParameter("@pINUSLOGN", System.Data.SqlDbType.Int) { Value = SessionContext.UserId },
                new System.Data.SqlClient.SqlParameter("@pINUSCODE", System.Data.SqlDbType.Int) { Value = userId },
                new System.Data.SqlClient.SqlParameter("@pINAMCODE", System.Data.SqlDbType.Int) { Value = req.serviceId ?? SessionContext.CompanyId },
                new System.Data.SqlClient.SqlParameter("@pINOBCODE", System.Data.SqlDbType.Int) { Value = req.objectCode ?? 0 },
                new System.Data.SqlClient.SqlParameter("@pVCOPCODE", System.Data.SqlDbType.VarChar, 50) { Value = req.operationCode ?? string.Empty },
                new System.Data.SqlClient.SqlParameter("@pINUPVRSN", System.Data.SqlDbType.Int) { Value = 0 },
                new System.Data.SqlClient.SqlParameter("@pINUPCODE", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Output });

            if (result.RetVal != (int)ErrCode.SUCCESS)
                throw new ApiException(ErrorMap.ToHttpStatus(result.RetVal),
                    ErrorMap.ToMessage(result.RetVal), result.RetVal);

            int? newId = null;
            object idv;
            if (result.Outputs.TryGetValue("@pINUPCODE", out idv) && idv != null)
            {
                long n;
                if (long.TryParse(idv.ToString(), out n)) newId = (int)n;
            }
            return Json(ApiResult.Success(null, newId));
        }

        /// <summary>DELETE /{inupcode}?version= — spUsprvDelete (@pINUSCODE = acting user).</summary>
        [HttpDelete, Route("{inupcode}"), RequirePermission(Objects.USERS, Operations.EDIT)]
        public IHttpActionResult Delete(int userId, long inupcode, int? version)
        {
            var result = DbGateway.Run("spUsprvDelete",
                new System.Data.SqlClient.SqlParameter("@pINUSCODE", System.Data.SqlDbType.Int) { Value = SessionContext.UserId },
                new System.Data.SqlClient.SqlParameter("@pINUPCODE", System.Data.SqlDbType.BigInt) { Value = inupcode },
                new System.Data.SqlClient.SqlParameter("@pINUPVRSN", System.Data.SqlDbType.Int) { Value = version ?? 0 });

            DbGateway.ThrowOnError(result.RetVal);
            return Json(ApiResult.Success());
        }
    }

    public class PrivilegeRequest
    {
        public int? objectCode { get; set; }
        public string operationCode { get; set; }
        public int? serviceId { get; set; }
    }
}
