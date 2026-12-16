using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Http;
using MyEnums;

namespace OFHMS.Api.Controllers
{
    /// <summary>
    /// Department CRUD — mirrors UC/Department.ascx + spDeptt* procedures.
    /// Row shape: INDPCODE, VCDPACRN, VCDPDESC, INYSCODE, INDPVRSN.
    /// </summary>
    [RoutePrefix("api/department"), SessionAuth]
    public class DepartmentController : ApiController
    {
        private static SqlParameter IntP(string name, int value)
        {
            return new SqlParameter(name, SqlDbType.Int) { Value = value };
        }

        private static SqlParameter IntOut(string name)
        {
            return new SqlParameter(name, SqlDbType.Int) { Direction = ParameterDirection.Output };
        }

        /// <summary>GET /api/deptt — grid rows (spDepttGrid).</summary>
        [HttpGet, Route(""), RequirePermission(Objects.DEPTT, Operations.VIEW)]
        public IHttpActionResult List()
        {
            var result = DbGateway.Run("spDepttGrid",
                IntP("@pINAMCODE", SessionContext.CompanyId));
            DbGateway.ThrowOnError(result.RetVal);
            return Json(ApiResult.Success(new { items = Rows(result.Table) }));
        }

        /// <summary>POST /api/deptt — spDepttAdd; returns new INDPCODE as newId.</summary>
        [HttpPost, Route(""), RequirePermission(Objects.DEPTT, Operations.ADD)]
        public IHttpActionResult Create(DepttRequest req)
        {
            if (req == null) return Json(ApiResult.Fail(400, "Request body required"));

            var ps = new List<SqlParameter>
            {
                IntP("@pINUSCODE", SessionContext.UserId),
                new SqlParameter("@pVCDPACRN", SqlDbType.VarChar, 3) { Value = req.VCDPACRN ?? string.Empty },
                new SqlParameter("@pVCDPDESC", SqlDbType.VarChar) { Value = req.VCDPDESC ?? string.Empty },
                IntP("@pINAMCODE", SessionContext.CompanyId),
                IntP("@pINDPVRSN", 0),
                IntOut("@pINDPCODE")
            };
            if (req.INYSCODE.HasValue) ps.Insert(5, IntP("@pINYSCODE", req.INYSCODE.Value));

            var result = DbGateway.Run("spDepttAdd", ps.ToArray());

            if (result.RetVal != (int)ErrCode.SUCCESS)
                throw new ApiException(ErrorMap.ToHttpStatus(result.RetVal),
                    ErrorMap.ToMessage(result.RetVal), result.RetVal);

            int? newId = null;
            object idv;
            if (result.Outputs.TryGetValue("@pINDPCODE", out idv) && idv != null)
            {
                int n;
                if (int.TryParse(idv.ToString(), out n)) newId = n;
            }
            return Json(ApiResult.Success(null, newId));
        }

        /// <summary>PUT /api/deptt/{id} — spDepttEdit with INDPVRSN concurrency check.</summary>
        [HttpPut, Route("{id:int}"), RequirePermission(Objects.DEPTT, Operations.EDIT)]
        public IHttpActionResult Update(int id, DepttRequest req)
        {
            if (req == null) return Json(ApiResult.Fail(400, "Request body required"));

            var ps = new List<SqlParameter>
            {
                IntP("@pINUSCODE", SessionContext.UserId),
                IntP("@pINDPCODE", id),
                new SqlParameter("@pVCDPACRN", SqlDbType.VarChar, 3) { Value = req.VCDPACRN ?? string.Empty },
                new SqlParameter("@pVCDPDESC", SqlDbType.VarChar) { Value = req.VCDPDESC ?? string.Empty },
                IntP("@pINAMCODE", SessionContext.CompanyId),
                IntP("@pINDPVRSN", req.INDPVRSN ?? 0)
            };
            if (req.INYSCODE.HasValue) ps.Add(IntP("@pINYSCODE", req.INYSCODE.Value));

            var result = DbGateway.Run("spDepttEdit", ps.ToArray());

            DbGateway.ThrowOnError(result.RetVal);
            return Json(ApiResult.Success());
        }

        /// <summary>DELETE /api/deptt/{id}?version= — spDepttDelete with version check.</summary>
        [HttpDelete, Route("{id:int}"), RequirePermission(Objects.DEPTT, Operations.DELETE)]
        public IHttpActionResult Delete(int id, int? version)
        {
            var result = DbGateway.Run("spDepttDelete",
                IntP("@pINUSCODE", SessionContext.UserId),
                IntP("@pINDPCODE", id),
                IntP("@pINAMCODE", SessionContext.CompanyId),
                IntP("@pINDPVRSN", version ?? 0));

            DbGateway.ThrowOnError(result.RetVal);
            return Json(ApiResult.Success());
        }

        private static List<Dictionary<string, object>> Rows(DataTable t)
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

    public class DepttRequest
    {
        public string VCDPACRN { get; set; }
        public string VCDPDESC { get; set; }
        public int? INYSCODE { get; set; }
        public int? INDPVRSN { get; set; }
    }
}
