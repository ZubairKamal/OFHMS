namespace OFHMS.Api
{
    /// <summary>Uniform JSON envelope for all API responses.</summary>
    public class ApiResult
    {
        public bool ok { get; set; }
        public int code { get; set; }
        public string message { get; set; }
        public object data { get; set; }
        public int? newId { get; set; }

        public static ApiResult Success(object data = null, int? newId = null)
        {
            return new ApiResult { ok = true, code = 200, message = "OK", data = data, newId = newId };
        }

        public static ApiResult Fail(int code, string message, object data = null)
        {
            return new ApiResult { ok = false, code = code, message = message, data = data };
        }
    }
}
