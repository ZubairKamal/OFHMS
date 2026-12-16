using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.Http;
using MyEnums;
using Newtonsoft.Json.Linq;

namespace OFHMS.Api.Controllers
{
    /// <summary>
    /// Generic master-detail document API for Quotation, DeliveryChallan,
    /// Invoice and PurchaseOrder. Mirrors the legacy UC/*.ascx + sp*Grid/Add/
    /// Edit/Delete + sp*item* procedures; SP names and parameter names are
    /// unchanged. Logic notes carried over from legacy:
    ///  - Invoice has no header Edit/Delete SPs of its own: update/delete act
    ///    on the linked Delivery Challan (spDchlnEdit / spDchlnDelete).
    ///  - Invoice MNICGSTX / MNICAMNT are hardcoded 0 by legacy code.
    ///  - INAMCODE is always the session company (legacy hardcodes 10 in places).
    /// </summary>
    [RoutePrefix("api/docs"), SessionAuth]
    public class MasterDocController : ApiController
    {
        private enum FKind { Text, Int, Money, Date }

        private class FSpec
        {
            public string Key;      // body/row property name (grid column)
            public string Param;    // SP parameter suffix after "@p"
            public FKind Kind;
        }

        private class DocSpec
        {
            public string Route;
            public Objects Obj;
            public string GridSp, AddSp, EditSp, DeleteSp;
            public string ItemGridSp, ItemAddSp, ItemDeleteSp;
            public string KeyCol;        // header PK column, e.g. INQTCODE
            public string VerCol;        // header version column, e.g. INQTVRSN
            public string ItemKeyCol;    // item PK column, e.g. INQICODE
            public string ItemVerCol;    // item version column, e.g. INQIVRSN
            // Invoice only: header edit/delete target the linked challan.
            public string EditKeyCol;    // defaults to KeyCol
            public string EditVerCol;    // defaults to VerCol
            public List<FSpec> Fields = new List<FSpec>();
            public List<FSpec> EditFields;   // defaults to Fields
            public List<FSpec> ItemFields = new List<FSpec>();
            public bool ZeroAmount;      // invoice: MNICGSTX/MNICAMNT forced 0
        }

        private static FSpec T(string key) { return new FSpec { Key = key, Param = key, Kind = FKind.Text }; }
        private static FSpec I(string key) { return new FSpec { Key = key, Param = key, Kind = FKind.Int }; }
        private static FSpec M(string key) { return new FSpec { Key = key, Param = key, Kind = FKind.Money }; }
        private static FSpec D(string key) { return new FSpec { Key = key, Param = key, Kind = FKind.Date }; }

        private static readonly Dictionary<string, DocSpec> Specs = BuildSpecs();

        private static Dictionary<string, DocSpec> BuildSpecs()
        {
            var d = new Dictionary<string, DocSpec>(StringComparer.OrdinalIgnoreCase);
            d.Add("quotation", new DocSpec
            {
                Route = "quotation", Obj = Objects.QUOTN,
                GridSp = "spQuotnGrid", AddSp = "spQuotnAdd", EditSp = "spQuotnEdit", DeleteSp = "spQuotnDelete",
                ItemGridSp = "spQitemGrid", ItemAddSp = "spQitemAdd", ItemDeleteSp = "spQitemDelete",
                KeyCol = "INQTCODE", VerCol = "INQTVRSN",
                ItemKeyCol = "INQICODE", ItemVerCol = "INQIVRSN",
                Fields = new List<FSpec>
                {
                    I("INCSCODE"), T("VCQTOREF"), D("DTQTOREF"), T("VCQTYREF"), D("DTQTYREF"),
                    M("MNQTAMNT"), I("TICSTERM"), I("INYSCODE")
                },
                ItemFields = new List<FSpec>
                {
                    I("INITCODE"), I("INQIQNTY"), M("MNQIRATE"), T("VCQIDESC")
                }
            });
            d.Add("challan", new DocSpec
            {
                Route = "challan", Obj = Objects.DCHLN,
                GridSp = "spDchlnGrid", AddSp = "spDchlnAdd", EditSp = "spDchlnEdit", DeleteSp = "spDchlnDelete",
                ItemGridSp = "spDitemGrid", ItemAddSp = "spDitemAdd", ItemDeleteSp = "spDitemDelete",
                KeyCol = "INDCCODE", VerCol = "INDCVRSN",
                ItemKeyCol = "INDICODE", ItemVerCol = "INDIVRSN",
                Fields = new List<FSpec>
                {
                    T("VCDCYREF"), T("VCDCNMBR"), D("DTDCDATE"), I("INCSCODE"), I("INPOCODE"), I("INYSCODE")
                },
                ItemFields = new List<FSpec>
                {
                    I("INITCODE"), I("INDIQNTY"), M("MNDIRATE"), T("VCDIDESC")
                },
                // spDchlnEdit has no @pVCDCNMBR — challan number is immutable.
                EditFields = new List<FSpec>
                {
                    T("VCDCYREF"), D("DTDCDATE"), I("INCSCODE"), I("INPOCODE"), I("INYSCODE")
                }
            });
            d.Add("invoice", new DocSpec
            {
                Route = "invoice", Obj = Objects.INVCE,
                GridSp = "spInvceGrid", AddSp = "spInvceAdd", EditSp = "spDchlnEdit", DeleteSp = "spDchlnDelete",
                ItemGridSp = "spIitemGrid", ItemAddSp = "spIitemAdd", ItemDeleteSp = "spIitemDelete",
                KeyCol = "INICCODE", VerCol = "INICVRSN",
                ItemKeyCol = "INIICODE", ItemVerCol = "INIIVRSN",
                EditKeyCol = "INDCCODE", EditVerCol = "INDCVRSN",
                Fields = new List<FSpec>
                {
                    I("INCSCODE"), T("VCICNMBR"), D("DTICDATE"), M("MNICGSTX"), M("MNICAMNT"),
                    I("INDCCODE"), I("INYSCODE")
                },
                // Header edit/delete edit the linked challan (legacy behaviour).
                EditFields = new List<FSpec>
                {
                    T("VCDCYREF"), D("DTDCDATE"), I("INCSCODE"), I("INPOCODE"), I("INYSCODE")
                },
                ItemFields = new List<FSpec>
                {
                    I("INITCODE"), I("INIIQNTY"), M("MNIIRATE"), T("VCIIDESC")
                },
                ZeroAmount = true
            });
            d.Add("porder", new DocSpec
            {
                Route = "porder", Obj = Objects.PORDR,
                GridSp = "spPordrGrid", AddSp = "spPordrAdd", EditSp = "spPordrEdit", DeleteSp = "spPordrDelete",
                ItemGridSp = "spPitemGrid", ItemAddSp = "spPitemAdd", ItemDeleteSp = "spPitemDelete",
                KeyCol = "INPOCODE", VerCol = "INPOVRSN",
                ItemKeyCol = "INPICODE", ItemVerCol = "INPIVRSN",
                Fields = new List<FSpec>
                {
                    I("INCSCODE"), T("VCPOSACC"), T("VCPONMBR"), D("DTPODATE"), T("VCPOADDR"),
                    M("MNPOGSTX"), M("MNPOAMNT"), D("DTPODLVR"), I("INQTCODE"), I("INYSCODE")
                },
                ItemFields = new List<FSpec>
                {
                    I("INITCODE"), I("INPIQNTY"), M("MNPIRATE"), T("VCPIDESC")
                }
            });
            return d;
        }

        private static DocSpec GetSpec(string doc)
        {
            DocSpec s;
            if (doc == null || !Specs.TryGetValue(doc, out s)) return null;
            return s;
        }

        private static SqlParameter IntP(string name, int value)
        {
            return new SqlParameter(name, SqlDbType.Int) { Value = value };
        }

        private static SqlParameter IntOut(string name)
        {
            return new SqlParameter(name, SqlDbType.Int) { Direction = ParameterDirection.Output };
        }

        private static object Coerce(FKind kind, JToken v)
        {
            if (v == null || v.Type == JTokenType.Null || v.Type == JTokenType.Undefined)
                return kind == FKind.Text ? string.Empty : (object)DBNull.Value;
            switch (kind)
            {
                case FKind.Int:
                    if (v.Type == JTokenType.Integer || v.Type == JTokenType.Float)
                        return Convert.ToInt32(v);
                    int i;
                    return int.TryParse(v.ToString(), out i) ? (object)i : DBNull.Value;
                case FKind.Money:
                    if (v.Type == JTokenType.Integer || v.Type == JTokenType.Float)
                        return Convert.ToDecimal(v);
                    decimal m;
                    return decimal.TryParse(v.ToString(), out m) ? (object)m : DBNull.Value;
                case FKind.Date:
                    DateTime d;
                    if (v.Type == JTokenType.Date) return (DateTime)v;
                    return DateTime.TryParse(v.ToString(), out d) ? (object)d : DBNull.Value;
                default:
                    return v.ToString() ?? string.Empty;
            }
        }

        private static SqlParameter FieldP(FSpec f, JObject body, bool zero)
        {
            object v = zero ? (object)0m : Coerce(f.Kind, body == null ? null : body[f.Key]);
            switch (f.Kind)
            {
                case FKind.Int:
                    return new SqlParameter("@p" + f.Param, SqlDbType.Int)
                    { Value = v == DBNull.Value ? 0 : v };
                case FKind.Money:
                    return new SqlParameter("@p" + f.Param, SqlDbType.Money)
                    { Value = v == DBNull.Value ? 0m : v };
                case FKind.Date:
                    return new SqlParameter("@p" + f.Param, SqlDbType.DateTime) { Value = v };
                default:
                    var s = v == DBNull.Value ? string.Empty : v.ToString();
                    return new SqlParameter("@p" + f.Param, SqlDbType.VarChar, 200) { Value = s };
            }
        }

        private static int Version(JObject body, string col)
        {
            var t = body == null ? null : body[col];
            int v;
            return t != null && int.TryParse(t.ToString(), out v) ? v : 0;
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

        private static DateTime ParseDate(string s, bool end)
        {
            DateTime d;
            if (DateTime.TryParse(s, out d))
                return end ? d.Date.AddDays(1).AddSeconds(-1) : d.Date;
            var now = DateTime.Now;
            return end ? now : new DateTime(now.Year, now.Month, 1);
        }

        // GET /api/docs/{doc}?from=&to=&search= — header grid.
        [HttpGet, Route("{doc}")]
        public IHttpActionResult List(string doc, string from, string to, string search)
        {
            var spec = GetSpec(doc);
            if (spec == null) return Json(ApiResult.Fail(404, "Unknown document: " + doc));

            var result = DbGateway.Run(spec.GridSp,
                IntP("@pINAMCODE", SessionContext.CompanyId),
                new SqlParameter("@pFROM", SqlDbType.DateTime) { Value = ParseDate(from, false) },
                new SqlParameter("@pTO", SqlDbType.DateTime) { Value = ParseDate(to, true) },
                new SqlParameter("@pSEARCH", SqlDbType.VarChar, 200) { Value = search ?? string.Empty });
            DbGateway.ThrowOnError(result.RetVal);
            return Json(ApiResult.Success(new { items = Rows(result.Table) }));
        }

        // GET /api/docs/{doc}/{id}/items — item grid for a header record.
        [HttpGet, Route("{doc}/{id:int}/items")]
        public IHttpActionResult Items(string doc, int id)
        {
            var spec = GetSpec(doc);
            if (spec == null) return Json(ApiResult.Fail(404, "Unknown document: " + doc));

            var result = DbGateway.Run(spec.ItemGridSp,
                IntP("@pINAMCODE", SessionContext.CompanyId),
                IntP("@p" + spec.KeyCol, id));
            DbGateway.ThrowOnError(result.RetVal);
            return Json(ApiResult.Success(new { items = Rows(result.Table) }));
        }

        // POST /api/docs/{doc} — add header.
        [HttpPost, Route("{doc}")]
        public IHttpActionResult Create(string doc, [FromBody] JObject body)
        {
            var spec = GetSpec(doc);
            if (spec == null) return Json(ApiResult.Fail(404, "Unknown document: " + doc));
            if (!PermissionService.Check(spec.Obj, Operations.ADD))
                return Json(ApiResult.Fail(403, "Insufficient user privileges!"));

            var ps = new List<SqlParameter>
            {
                IntP("@pINUSCODE", SessionContext.UserId)
            };
            foreach (var f in spec.Fields)
            {
                bool zero = spec.ZeroAmount && (f.Key == "MNICGSTX" || f.Key == "MNICAMNT");
                ps.Add(FieldP(f, body, zero));
            }
            ps.Add(IntP("@pINAMCODE", SessionContext.CompanyId));
            ps.Add(IntP("@p" + spec.VerCol, 0));
            var outKey = IntOut("@p" + spec.KeyCol);
            ps.Add(outKey);

            var result = DbGateway.Run(spec.AddSp, ps.ToArray());
            if (result.RetVal != (int)ErrCode.SUCCESS && result.RetVal != 0)
                throw new ApiException(ErrorMap.ToHttpStatus(result.RetVal),
                    ErrorMap.ToMessage(result.RetVal), result.RetVal);

            int? newId = null;
            object idv;
            if (result.Outputs.TryGetValue("@p" + spec.KeyCol, out idv) && idv != null)
            {
                int n;
                if (int.TryParse(idv.ToString(), out n)) newId = n;
            }
            return Json(ApiResult.Success(null, newId));
        }

        // PUT /api/docs/{doc}/{id} — edit header. For invoice, id is the
        // linked challan code and the body carries challan fields.
        [HttpPut, Route("{doc}/{id:int}")]
        public IHttpActionResult Update(string doc, int id, [FromBody] JObject body)
        {
            var spec = GetSpec(doc);
            if (spec == null) return Json(ApiResult.Fail(404, "Unknown document: " + doc));
            if (!PermissionService.Check(spec.Obj, Operations.EDIT))
                return Json(ApiResult.Fail(403, "Insufficient user privileges!"));

            var editKey = spec.EditKeyCol ?? spec.KeyCol;
            var editVer = spec.EditVerCol ?? spec.VerCol;
            var fields = spec.EditFields ?? spec.Fields;

            var ps = new List<SqlParameter>
            {
                IntP("@pINUSCODE", SessionContext.UserId),
                IntP("@p" + editKey, id)
            };
            foreach (var f in fields)
                ps.Add(FieldP(f, body, false));
            ps.Add(IntP("@pINAMCODE", SessionContext.CompanyId));
            ps.Add(IntP("@p" + editVer, Version(body, editVer)));

            var result = DbGateway.Run(spec.EditSp, ps.ToArray());
            DbGateway.ThrowOnError(result.RetVal);
            return Json(ApiResult.Success());
        }

        // DELETE /api/docs/{doc}/{id}?version= — delete header (and items, per SP).
        [HttpDelete, Route("{doc}/{id:int}")]
        public IHttpActionResult Delete(string doc, int id, int? version)
        {
            var spec = GetSpec(doc);
            if (spec == null) return Json(ApiResult.Fail(404, "Unknown document: " + doc));
            if (!PermissionService.Check(spec.Obj, Operations.DELETE))
                return Json(ApiResult.Fail(403, "Insufficient user privileges!"));

            var editKey = spec.EditKeyCol ?? spec.KeyCol;
            var editVer = spec.EditVerCol ?? spec.VerCol;

            var result = DbGateway.Run(spec.DeleteSp,
                IntP("@pINUSCODE", SessionContext.UserId),
                IntP("@p" + editKey, id),
                IntP("@pINAMCODE", SessionContext.CompanyId),
                IntP("@p" + editVer, version ?? 0));
            DbGateway.ThrowOnError(result.RetVal);
            return Json(ApiResult.Success());
        }

        // POST /api/docs/{doc}/{id}/items — add item to a header.
        [HttpPost, Route("{doc}/{id:int}/items")]
        public IHttpActionResult AddItem(string doc, int id, [FromBody] JObject body)
        {
            var spec = GetSpec(doc);
            if (spec == null) return Json(ApiResult.Fail(404, "Unknown document: " + doc));
            if (!PermissionService.Check(spec.Obj, Operations.ADD))
                return Json(ApiResult.Fail(403, "Insufficient user privileges!"));

            var ps = new List<SqlParameter>
            {
                IntP("@pINUSCODE", SessionContext.UserId),
                IntP("@p" + spec.KeyCol, id)
            };
            foreach (var f in spec.ItemFields)
                ps.Add(FieldP(f, body, false));
            var outItem = IntOut("@p" + spec.ItemKeyCol);
            ps.Add(outItem);

            var result = DbGateway.Run(spec.ItemAddSp, ps.ToArray());
            if (result.RetVal != (int)ErrCode.SUCCESS && result.RetVal != 0)
                throw new ApiException(ErrorMap.ToHttpStatus(result.RetVal),
                    ErrorMap.ToMessage(result.RetVal), result.RetVal);

            int? newId = null;
            object idv;
            if (result.Outputs.TryGetValue("@p" + spec.ItemKeyCol, out idv) && idv != null)
            {
                int n;
                if (int.TryParse(idv.ToString(), out n)) newId = n;
            }
            return Json(ApiResult.Success(null, newId));
        }

        // DELETE /api/docs/{doc}/{id}/items/{itemId}?version= — delete item.
        [HttpDelete, Route("{doc}/{id:int}/items/{itemId:int}")]
        public IHttpActionResult DeleteItem(string doc, int id, int itemId, int? version)
        {
            var spec = GetSpec(doc);
            if (spec == null) return Json(ApiResult.Fail(404, "Unknown document: " + doc));
            if (!PermissionService.Check(spec.Obj, Operations.DELETE))
                return Json(ApiResult.Fail(403, "Insufficient user privileges!"));

            var result = DbGateway.Run(spec.ItemDeleteSp,
                IntP("@pINUSCODE", SessionContext.UserId),
                IntP("@p" + spec.ItemKeyCol, itemId),
                IntP("@p" + spec.ItemVerCol, version ?? 0));
            DbGateway.ThrowOnError(result.RetVal);
            return Json(ApiResult.Success());
        }
    }
}
