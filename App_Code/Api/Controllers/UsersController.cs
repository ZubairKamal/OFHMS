using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.Http;
using MyEnums;

namespace OFHMS.Api.Controllers
{
    /// <summary>
    /// Users CRUD — mirrors UC/Users.ascx + spUsers* procedures.
    /// Password: sent plaintext to the SP which stores HashBytes('SHA1', ...) —
    /// the API never hashes, logs, or returns VCUSPSWD (stripped from grid rows).
    /// spUsersEdit always rewrites the password hash, so it is required on edit
    /// (same as the legacy RequiredFieldValidator).
    /// </summary>
    [RoutePrefix("api/users"), SessionAuth]
    public class UsersController : ApiController
    {
        private static SqlParameter IntP(string name, int value)
        {
            return new SqlParameter(name, SqlDbType.Int) { Value = value };
        }

        private static SqlParameter VarcharP(string name, string value)
        {
            return new SqlParameter(name, SqlDbType.VarChar) { Value = value ?? string.Empty };
        }

        private static SqlParameter IntOut(string name)
        {
            return new SqlParameter(name, SqlDbType.Int) { Direction = ParameterDirection.Output };
        }

        /// <summary>GET /api/users — grid rows (spUsersGrid); VCUSPSWD stripped.</summary>
        [HttpGet, Route(""), RequirePermission(Objects.USERS, Operations.VIEW)]
        public IHttpActionResult List()
        {
            var result = DbGateway.Run("spUsersGrid",
                IntP("@pINAMCODE", SessionContext.CompanyId));
            DbGateway.ThrowOnError(result.RetVal);

            var items = Rows(result.Table);
            foreach (var row in items) row.Remove("VCUSPSWD");
            return Json(ApiResult.Success(new { items = items }));
        }

        /// <summary>POST /api/users — spUsersAdd; returns new INUSCODE as newId.</summary>
        [HttpPost, Route(""), RequirePermission(Objects.USERS, Operations.ADD)]
        public IHttpActionResult Create(UserRequest req)
        {
            if (req == null) return Json(ApiResult.Fail(400, "Request body required"));
            if (string.IsNullOrEmpty(req.VCUSPSWD))
                return Json(ApiResult.Fail(400, "Password is required"));

            var result = DbGateway.Run("spUsersAdd",
                IntP("@pINUSLOGN", SessionContext.UserId),
                VarcharP("@pVCUSIDNT", req.VCUSIDNT),
                VarcharP("@pVCUSNAME", req.VCUSNAME),
                VarcharP("@pVCUSPSWD", req.VCUSPSWD),
                IntP("@pINAMCODE", req.INAMCODE ?? SessionContext.CompanyId),
                IntP("@pINYSCODE", req.INYSCODE ?? 0),
                IntP("@pINUSVRSN", 0),
                IntOut("@pINUSCODE"));

            if (result.RetVal != (int)ErrCode.SUCCESS)
                throw new ApiException(ErrorMap.ToHttpStatus(result.RetVal),
                    ErrorMap.ToMessage(result.RetVal), result.RetVal);

            int? newId = null;
            object idv;
            if (result.Outputs.TryGetValue("@pINUSCODE", out idv) && idv != null)
            {
                int n;
                if (int.TryParse(idv.ToString(), out n)) newId = n;
            }
            return Json(ApiResult.Success(null, newId));
        }

        /// <summary>PUT /api/users/{id} — spUsersEdit with INUSVRSN concurrency check.</summary>
        [HttpPut, Route("{id:int}"), RequirePermission(Objects.USERS, Operations.EDIT)]
        public IHttpActionResult Update(int id, UserRequest req)
        {
            if (req == null) return Json(ApiResult.Fail(400, "Request body required"));
            if (string.IsNullOrEmpty(req.VCUSPSWD))
                return Json(ApiResult.Fail(400, "Password is required"));

            var result = DbGateway.Run("spUsersEdit",
                IntP("@pINUSLOGN", SessionContext.UserId),
                IntP("@pINUSCODE", id),
                VarcharP("@pVCUSIDNT", req.VCUSIDNT),
                VarcharP("@pVCUSNAME", req.VCUSNAME),
                VarcharP("@pVCUSPSWD", req.VCUSPSWD),
                IntP("@pINAMCODE", req.INAMCODE ?? SessionContext.CompanyId),
                IntP("@pINAMLOGN", SessionContext.CompanyId),
                IntP("@pINYSCODE", req.INYSCODE ?? 0),
                IntP("@pINUSVRSN", req.INUSVRSN ?? 0));

            DbGateway.ThrowOnError(result.RetVal);
            return Json(ApiResult.Success());
        }

        /// <summary>DELETE /api/users/{id}?version= — spUsersDelete with version check.</summary>
        [HttpDelete, Route("{id:int}"), RequirePermission(Objects.USERS, Operations.DELETE)]
        public IHttpActionResult Delete(int id, int? version)
        {
            var result = DbGateway.Run("spUsersDelete",
                IntP("@pINUSLOGN", SessionContext.UserId),
                IntP("@pINUSCODE", id),
                IntP("@pINAMCODE", SessionContext.CompanyId),
                IntP("@pINUSVRSN", version ?? 0));

            DbGateway.ThrowOnError(result.RetVal);
            return Json(ApiResult.Success());
        }

        internal static List<Dictionary<string, object>> Rows(DataTable t)
        {
            var list = new List<Dictionary<string, object>>();
            if (t == null) return list;
            foreach (DataRow r in t.Rows)
            {
                var d = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                foreach (DataColumn c in t.Columns)
                    d[c.ColumnName] = r[c] == DBNull.Value ? null : r[c];
                list.Add(d);
            }
            return list;
        }
    }

    public class UserRequest
    {
        public string VCUSIDNT { get; set; }
        public string VCUSNAME { get; set; }
        public string VCUSPSWD { get; set; }
        public int? INAMCODE { get; set; }
        public int? INYSCODE { get; set; }
        public int? INUSVRSN { get; set; }
    }
}
