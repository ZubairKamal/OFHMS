using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.Http;
using MyEnums;

namespace OFHMS.Api.Controllers
{
    /// <summary>
    /// Chart of Accounts CRUD — mirrors UC/AccountHead.ascx + spAcchd* procedures.
    /// Row shape: INACCODE, VCACNAME, INACPRNT, VCACPRNT, VCACDESC, INYSCODE, VCYSDESC, INACVRSN.
    /// spAcchdDiscard exists in legacy code-behind but has no UI trigger — not exposed.
    /// </summary>
    [RoutePrefix("api/account-head"), SessionAuth]
    public class AccountHeadController : ApiController
    {
        private static SqlParameter IntP(string name, int value)
        {
            return new SqlParameter(name, SqlDbType.Int) { Value = value };
        }

        private static SqlParameter SmallIntP(string name, int value)
        {
            return new SqlParameter(name, SqlDbType.SmallInt) { Value = (short)value };
        }

        private static SqlParameter VarcharP(string name, int size, string value)
        {
            return new SqlParameter(name, SqlDbType.VarChar, size) { Value = value ?? string.Empty };
        }

        private static SqlParameter IntOut(string name)
        {
            return new SqlParameter(name, SqlDbType.Int) { Direction = ParameterDirection.Output };
        }

        /// <summary>GET /api/account-head — grid rows (spAcchdGrid).</summary>
        [HttpGet, Route(""), RequirePermission(Objects.ACCHD, Operations.VIEW)]
        public IHttpActionResult List()
        {
            var result = DbGateway.Run("spAcchdGrid",
                IntP("@pINAMCODE", SessionContext.CompanyId));
            DbGateway.ThrowOnError(result.RetVal);
            return Json(ApiResult.Success(new { items = Rows(result.Table) }));
        }

        /// <summary>POST /api/account-head — spAcchdAdd; returns new INACCODE as newId.</summary>
        [HttpPost, Route(""), RequirePermission(Objects.ACCHD, Operations.ADD)]
        public IHttpActionResult Create(AcchdRequest req)
        {
            if (req == null) return Json(ApiResult.Fail(400, "Request body required"));

            var result = DbGateway.Run("spAcchdAdd",
                IntP("@pINUSCODE", SessionContext.UserId),
                VarcharP("@pVCACNAME", 50, req.VCACNAME),
                SmallIntP("@pINACPRNT", req.INACPRNT ?? 0),
                VarcharP("@pVCACDESC", 1000, req.VCACDESC),
                IntP("@pINAMCODE", SessionContext.CompanyId),
                IntP("@pINYSCODE", req.INYSCODE ?? 0),
                IntOut("@pINACCODE"));

            if (result.RetVal != (int)ErrCode.SUCCESS)
                throw new ApiException(ErrorMap.ToHttpStatus(result.RetVal),
                    ErrorMap.ToMessage(result.RetVal), result.RetVal);

            int? newId = null;
            object idv;
            if (result.Outputs.TryGetValue("@pINACCODE", out idv) && idv != null)
            {
                int n;
                if (int.TryParse(idv.ToString(), out n)) newId = n;
            }
            return Json(ApiResult.Success(null, newId));
        }

        /// <summary>PUT /api/account-head/{id} — spAcchdEdit with INACVRSN concurrency check.</summary>
        [HttpPut, Route("{id:int}"), RequirePermission(Objects.ACCHD, Operations.EDIT)]
        public IHttpActionResult Update(int id, AcchdRequest req)
        {
            if (req == null) return Json(ApiResult.Fail(400, "Request body required"));

            var result = DbGateway.Run("spAcchdEdit",
                IntP("@pINUSCODE", SessionContext.UserId),
                IntP("@pINACCODE", id),
                VarcharP("@pVCACNAME", 50, req.VCACNAME),
                SmallIntP("@pINACPRNT", req.INACPRNT ?? 0),
                VarcharP("@pVCACDESC", 1000, req.VCACDESC),
                IntP("@pINAMCODE", SessionContext.CompanyId),
                IntP("@pINYSCODE", req.INYSCODE ?? 0),
                IntP("@pINACVRSN", req.INACVRSN ?? 0));

            DbGateway.ThrowOnError(result.RetVal);
            return Json(ApiResult.Success());
        }

        /// <summary>DELETE /api/account-head/{id} — spAcchdDelete (no version param in legacy).</summary>
        [HttpDelete, Route("{id:int}"), RequirePermission(Objects.ACCHD, Operations.DELETE)]
        public IHttpActionResult Delete(int id)
        {
            var result = DbGateway.Run("spAcchdDelete",
                IntP("@pINACCODE", id),
                IntP("@pINAMCODE", SessionContext.CompanyId));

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

    public class AcchdRequest
    {
        public string VCACNAME { get; set; }
        public int? INACPRNT { get; set; }
        public string VCACDESC { get; set; }
        public int? INYSCODE { get; set; }
        public int? INACVRSN { get; set; }
    }
}
