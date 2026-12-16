using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using MyEnums;

namespace OFHMS.Api.Controllers
{
    [RoutePrefix("api/auth")]
    public class AuthController : ApiController
    {
        /// <summary>Service list for the login dropdown (legacy default id 10).</summary>
        [HttpGet, Route("services")]
        public IHttpActionResult Services()
        {
            var table = DbGateway.Query("spAcmstCombo");
            var list = new List<object>();
            if (table != null)
            {
                foreach (DataRow r in table.Rows)
                {
                    list.Add(new
                    {
                        id = Convert.ToInt32(r["INAMCODE"]),
                        name = r["VCAMDESC"].ToString()
                    });
                }
            }
            return Json(ApiResult.Success(new { services = list, defaultId = 10 }));
        }

        /// <summary>spUsersLogin – same parameters/outputs as Login.aspx.cs.</summary>
        [HttpPost, Route("login")]
        public IHttpActionResult Login(LoginRequest req)
        {
            if (req == null) return Json(ApiResult.Fail(400, "Request body required"));

            var result = DbGateway.Run("spUsersLogin",
                new SqlParameter("@pINAMCODE", SqlDbType.Int) { Value = req.serviceId },
                new SqlParameter("@pVCUSIDNT", SqlDbType.VarChar) { Value = req.userId ?? string.Empty },
                new SqlParameter("@pVCUSPSWD", SqlDbType.VarChar) { Value = req.password ?? string.Empty },
                new SqlParameter("@pINUSCODE", SqlDbType.Int) { Direction = ParameterDirection.Output },
                new SqlParameter("@pVCUSNAME", SqlDbType.VarChar, 50) { Direction = ParameterDirection.Output },
                new SqlParameter("@pVCAMDESC", SqlDbType.VarChar, 50) { Direction = ParameterDirection.Output },
                new SqlParameter("@pVCOBIURL", SqlDbType.VarChar, 100) { Direction = ParameterDirection.Output });

            if (result.RetVal == (int)ErrCode.SUCCESS)
            {
                var sess = HttpContext.Current.Session;
                sess["@pINUSCODE"] = Convert.ToInt32(result.Outputs["@pINUSCODE"]);
                sess["@pINAMCODE"] = req.serviceId;
                sess["@pVCUSNAME"] = Convert.ToString(result.Outputs["@pVCUSNAME"]);
                sess["@pVCAMDESC"] = Convert.ToString(result.Outputs["@pVCAMDESC"]);

                return Json(ApiResult.Success(new
                {
                    userName = sess["@pVCUSNAME"],
                    serviceName = sess["@pVCAMDESC"]
                }));
            }

            if (result.RetVal == (int)ErrCode.INVALID_USER_ID)
                return ResponseMessage(Request.CreateResponse(System.Net.HttpStatusCode.Unauthorized,
                    ApiResult.Fail((int)ErrCode.INVALID_USER_ID,
                        ErrorMap.ToMessage((int)ErrCode.INVALID_USER_ID))));

            // Other codes -> mapped status via exception filter path
            throw new ApiException(ErrorMap.ToHttpStatus(result.RetVal),
                ErrorMap.ToMessage(result.RetVal), result.RetVal);
        }

        [HttpPost, Route("logout"), SessionAuth]
        public IHttpActionResult Logout()
        {
            HttpContext.Current.Session.Abandon();
            return Json(ApiResult.Success());
        }

        [HttpGet, Route("me"), SessionAuth]
        public IHttpActionResult Me()
        {
            return Json(ApiResult.Success(new
            {
                userId = SessionContext.UserId,
                companyId = SessionContext.CompanyId,
                userName = SessionContext.UserName,
                serviceName = SessionContext.ServiceName
            }));
        }
    }

    public class LoginRequest
    {
        public int serviceId { get; set; }
        public string userId { get; set; }
        public string password { get; set; }
    }
}
