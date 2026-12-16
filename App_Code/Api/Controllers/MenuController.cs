using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Http;
using OFHMS.Classes;

namespace OFHMS.Api.Controllers
{
    [RoutePrefix("api/menu"), SessionAuth]
    public class MenuController : ApiController
    {
        /// <summary>spYmodlList – modules for the toolbar; first row is default.</summary>
        [HttpGet, Route("modules")]
        public IHttpActionResult Modules()
        {
            var result = DbGateway.Run("spYmodlList",
                new SqlParameter("@pINUSCODE", SqlDbType.Int) { Value = SessionContext.UserId },
                new SqlParameter("@pINAMCODE", SqlDbType.Int) { Value = SessionContext.CompanyId });
            DbGateway.ThrowOnError(result.RetVal);

            var modules = new List<object>();
            int? def = null;
            if (result.Table != null)
            {
                foreach (DataRow r in result.Table.Rows)
                {
                    int id = Convert.ToInt32(r["TIYMCODE"]);
                    if (def == null) def = id;
                    modules.Add(new { moduleId = id, name = r["VCYMNAME"].ToString() });
                }
            }
            return Json(ApiResult.Success(new { modules = modules, defaultModuleId = def }));
        }

        /// <summary>
        /// spYfeatList – same tree logic as Default.aspx.cs getFeaturesByModuleID.
        /// Rows with empty VCYFPNAM are top-level items; others group under the
        /// parent name in first-appearance order. featureId = TIYFCODE (the
        /// Constants.cs feature IDs); legacyValue = the exact node value legacy
        /// used (TIYFCODE top-level, SysName for children).
        /// </summary>
        [HttpGet, Route("features")]
        public IHttpActionResult Features(int moduleId)
        {
            var result = DbGateway.Run("spYfeatList",
                new SqlParameter("@pTIYMCODE", SqlDbType.TinyInt) { Value = moduleId },
                new SqlParameter("@pINAMCODE", SqlDbType.Int) { Value = SessionContext.CompanyId });
            DbGateway.ThrowOnError(result.RetVal);

            var nodes = new List<object>();
            var groups = new Dictionary<string, List<object>>(StringComparer.Ordinal);
            var groupOrder = new List<string>();
            int? defaultFeatureId = null;
            string currentGroup = null;

            bool hasSysName = result.Table != null && result.Table.Columns.Contains("SysName");

            if (result.Table != null)
            {
                foreach (DataRow r in result.Table.Rows)
                {
                    int featureId = ToInt(r["TIYFCODE"]);
                    if (defaultFeatureId == null) defaultFeatureId = featureId;

                    string parent = Convert.ToString(r["VCYFPNAM"]);
                    string name = Convert.ToString(r["VCYFNAME"]);
                    // LM's spYfeatList has no SysName column (flat tree); DBs that do
                    // return it use it as the child node value, as legacy does.
                    string sysName = hasSysName ? Convert.ToString(r["SysName"]) : featureId.ToString();

                    if (string.IsNullOrEmpty(parent))
                    {
                        currentGroup = null;
                        nodes.Add(Item(name, featureId, featureId.ToString(), ControlName(featureId)));
                    }
                    else
                    {
                        if (parent != currentGroup)
                        {
                            currentGroup = parent;
                            if (!groups.ContainsKey(parent))
                            {
                                groups[parent] = new List<object>();
                                groupOrder.Add(parent);
                                nodes.Add(new { kind = "group", name = parent });
                            }
                        }
                        // child node value in legacy = SysName (numeric feature id)
                        int childId = ToInt(sysName);
                        groups[currentGroup].Add(Item(name, featureId, sysName, ControlName(childId)));
                    }
                }
            }

            // attach children to group nodes (they were appended as placeholders)
            var output = new List<object>();
            foreach (var n in nodes)
            {
                var d = (Newtonsoft.Json.Linq.JObject)Newtonsoft.Json.Linq.JObject.FromObject(n);
                if ((string)d["kind"] == "group")
                {
                    var gname = (string)d["name"];
                    d["children"] = Newtonsoft.Json.Linq.JArray.FromObject(groups[gname]);
                }
                output.Add(d);
            }

            return Json(ApiResult.Success(new
            {
                nodes = output,
                defaultFeatureId = defaultFeatureId,
                defaultControlName = defaultFeatureId.HasValue ? ControlName(defaultFeatureId.Value) : null
            }));
        }

        private static object Item(string name, int featureId, string legacyValue, string controlName)
        {
            return new { kind = "item", name = name, featureId = featureId, legacyValue = legacyValue, controlName = controlName };
        }

        private static string ControlName(int featureId)
        {
            if (featureId <= 0) return null;
            try { return Common.resolveControlName(featureId); } catch { return null; }
        }

        private static int ToInt(object v)
        {
            int n;
            return v != null && int.TryParse(Convert.ToString(v), out n) ? n : 0;
        }
    }
}
