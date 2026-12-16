using System;
using System.Web.Http;

namespace OFHMS.Api.Controllers
{
    [RoutePrefix("api/health")]
    public class HealthController : ApiController
    {
        [HttpGet, Route("")]
        public IHttpActionResult Get()
        {
            return Json(ApiResult.Success(new { status = "ok", utc = DateTime.UtcNow }));
        }
    }
}
