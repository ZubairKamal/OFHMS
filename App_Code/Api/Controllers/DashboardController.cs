using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.Http;
using MyEnums;

namespace OFHMS.Api.Controllers
{
    /// <summary>
    /// Dashboard aggregates — spDashboard(@pINAMCODE, @pFROM, @pTO, @pRETVAL).
    /// Returns the SP's raw CODE|PARTICULARS|AMOUNT rows; the client maps them
    /// to widgets. Session auth only: the dashboard is the landing page and
    /// Objects.DASHB has no USPRV grants on this database.
    /// </summary>
    [RoutePrefix("api/dashboard"), SessionAuth]
    public class DashboardController : ApiController
    {
        private static SqlParameter IntP(string name, int value)
        {
            return new SqlParameter(name, SqlDbType.Int) { Value = value };
        }

        private static SqlParameter DateP(string name, DateTime value)
        {
            return new SqlParameter(name, SqlDbType.DateTime) { Value = value };
        }

        /// <summary>GET /api/dashboard?period=this-month|last-month|this-year</summary>
        [HttpGet, Route("")]
        public IHttpActionResult Get(string period)
        {
            DateTime from, to;
            var now = DateTime.Now;
            switch ((period ?? "this-month").ToLowerInvariant())
            {
                case "last-month":
                    from = new DateTime(now.Year, now.Month, 1).AddMonths(-1);
                    to = from.AddMonths(1).AddDays(-1);
                    break;
                case "this-year":
                    from = new DateTime(now.Year, 1, 1);
                    to = now;
                    break;
                default: // this-month
                    from = new DateTime(now.Year, now.Month, 1);
                    to = now;
                    break;
            }

            var result = DbGateway.Run("spDashboard",
                IntP("@pINAMCODE", SessionContext.CompanyId),
                DateP("@pFROM", from),
                DateP("@pTO", to));

            DbGateway.ThrowOnError(result.RetVal);
            return Json(ApiResult.Success(new
            {
                period = period ?? "this-month",
                from = from.ToString("yyyy-MM-dd"),
                to = to.ToString("yyyy-MM-dd"),
                rows = Rows(result.Table)
            }));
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
}
