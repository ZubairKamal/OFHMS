using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.Http;

namespace OFHMS.Api.Controllers
{
    /// <summary>Generic combo endpoint: name -> whitelisted lookup SP.</summary>
    [RoutePrefix("api/lookups"), SessionAuth]
    public class LookupController : ApiController
    {
        // name -> SP; some combos also require @pINAMCODE (company id).
        private class LookupDef { public string Sp; public bool NeedsCompany; }

        private static readonly Dictionary<string, LookupDef> Map = new Dictionary<string, LookupDef>(StringComparer.OrdinalIgnoreCase)
        {
            { "status", new LookupDef { Sp = "spYsttsCombo" } },
            { "department", new LookupDef { Sp = "spDepttCombo", NeedsCompany = true } },
            { "customer", new LookupDef { Sp = "spCustmCombo" } },
            { "item", new LookupDef { Sp = "spItemsCombo" } },
            { "costCenter", new LookupDef { Sp = "spCstcnCombo", NeedsCompany = true } },
            { "accountHeadParent", new LookupDef { Sp = "spAcchdCombo" } },
            { "service", new LookupDef { Sp = "spAcmstCombo" } },
            { "object", new LookupDef { Sp = "spYobjtCombo" } },
            { "operation", new LookupDef { Sp = "spYoprnCombo" } },
            { "purchaseOrder", new LookupDef { Sp = "spPordrCombo" } },
            { "quotation", new LookupDef { Sp = "spQuotnCombo", NeedsCompany = true } },
            { "deliveryChallan", new LookupDef { Sp = "spDchlnCombo", NeedsCompany = true } },
            { "vctype", new LookupDef { Sp = "spVctypInvtyCombo" } },
            { "invoice", new LookupDef { Sp = "spInvceCombo", NeedsCompany = true } },
            { "employee", new LookupDef { Sp = "spEmplyCombo" } },
            { "vendor", new LookupDef { Sp = "spVendorCombo" } },
            { "accountTrans", new LookupDef { Sp = "spAcchdTransCombo", NeedsCompany = true } },
            { "accountGjrnl", new LookupDef { Sp = "spAcchdGjrnlCombo", NeedsCompany = true } }
        };

        [HttpGet, Route("{name}")]
        public IHttpActionResult Get(string name)
        {
            LookupDef def;
            if (name == null || !Map.TryGetValue(name, out def) || !SpCatalog.IsAllowed(def.Sp))
                return Json(ApiResult.Fail(404, "Unknown lookup: " + name));

            var result = def.NeedsCompany
                ? DbGateway.Run(def.Sp,
                    new SqlParameter("@pINAMCODE", SqlDbType.Int) { Value = SessionContext.CompanyId })
                : DbGateway.Run(def.Sp);
            DbGateway.ThrowOnError(result.RetVal);
            return Json(ApiResult.Success(new { items = Rows(result.Table) }));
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
