using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using OFHMS.Classes;

namespace OFHMS.Api
{
    /// <summary>Result of a stored-procedure call: first result set + OUTPUT params.</summary>
    public class DbResult
    {
        public DataTable Table { get; set; }
        public Dictionary<string, object> Outputs { get; set; }
        public int RetVal { get; set; }
        public int? NewId { get; set; }
        public int RowsAffected { get; set; }
    }

    /// <summary>
    /// Thin SP runner for the API layer. Only catalog-whitelisted procedures
    /// may run. Always adds @pRetVal as OUTPUT when absent. Connections are
    /// always disposed. Never logs the connection string.
    /// </summary>
    public static class DbGateway
    {
        public static DbResult Run(string spName, params SqlParameter[] parameters)
        {
            if (!SpCatalog.IsAllowed(spName))
                throw new InvalidOperationException("Stored procedure not in API catalog: " + spName);

            var result = new DbResult { Outputs = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase) };

            using (var con = new SqlConnection(Common.getConnectionString()))
            using (var cmd = new SqlCommand(spName, con) { CommandType = CommandType.StoredProcedure })
            {
                bool hasRetVal = false;
                if (parameters != null)
                {
                    foreach (var p in parameters)
                    {
                        cmd.Parameters.Add(p);
                        if (string.Equals(p.ParameterName, "@pRetVal", StringComparison.OrdinalIgnoreCase))
                            hasRetVal = true;
                    }
                }
                if (!hasRetVal)
                    cmd.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;

                con.Open();
                using (var adapter = new SqlDataAdapter(cmd))
                {
                    var ds = new DataSet();
                    adapter.Fill(ds);
                    if (ds.Tables.Count > 0) result.Table = ds.Tables[0];
                }

                foreach (SqlParameter p in cmd.Parameters)
                {
                    if (p.Direction == ParameterDirection.Output || p.Direction == ParameterDirection.InputOutput)
                    {
                        object v = p.Value == DBNull.Value ? null : p.Value;
                        result.Outputs[p.ParameterName] = v;
                    }
                }
            }

            object rv;
            result.RetVal = result.Outputs.TryGetValue("@pRetVal", out rv) && rv != null
                ? Convert.ToInt32(rv) : 0;

            // Generated ids: convention @pOUTID / @pNEWID / @pID outputs
            foreach (var kv in result.Outputs)
            {
                string n = kv.Key.TrimStart('@').ToUpperInvariant();
                if ((n == "POUTID" || n == "PNEWID" || n == "PID") && kv.Value != null)
                {
                    int id;
                    if (int.TryParse(kv.Value.ToString(), out id)) { result.NewId = id; break; }
                }
            }
            return result;
        }

        /// <summary>Convenience: run SP, return first table (or null).</summary>
        public static DataTable Query(string spName, params SqlParameter[] parameters)
        {
            var r = Run(spName, parameters);
            ThrowOnError(r.RetVal);
            return r.Table;
        }

        /// <summary>Throw ApiException carrying the mapped HTTP status.</summary>
        public static void ThrowOnError(int retVal)
        {
            if (retVal != (int)MyEnums.ErrCode.SUCCESS && retVal != 0)
                throw new ApiException(ErrorMap.ToHttpStatus(retVal), ErrorMap.ToMessage(retVal), retVal);
        }
    }

    public class ApiException : Exception
    {
        public int HttpStatus { get; private set; }
        public int ErrCode { get; private set; }
        public ApiException(int httpStatus, string message, int errCode) : base(message)
        {
            HttpStatus = httpStatus; ErrCode = errCode;
        }
    }
}
