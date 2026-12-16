using System.Collections.Generic;
using MyEnums;

namespace OFHMS.Api
{
    /// <summary>Maps MyEnums.ErrCode to HTTP status + friendly message.</summary>
    public static class ErrorMap
    {
        private static readonly Dictionary<int, string> Messages = new Dictionary<int, string>
        {
            { (int)ErrCode.SUCCESS, "OK" },
            { (int)ErrCode.INSUFFICINT_PRIVILGES, "Insufficient user privileges!" },
            { (int)ErrCode.INVALID_USER_ID, "Invalid User ID or Password or Service!" },
            { (int)ErrCode.FAILURE, "Operation failed." },
            { (int)ErrCode.INSUFFICIENT_FUND, "Insufficient fund: cost center does not have enough amount." },
            { (int)ErrCode.CONCURRENCY, "This record was changed by another user, please reload." },
            { (int)ErrCode.USER_LOG_FAILURE, "User log failure." },
            { (int)ErrCode.INAPPROPRIATE_LIAB_CREATION_PARAM, "Inappropriate liability creation parameters." },
            { (int)ErrCode.INAPPROPRIATE_LIAB_PAYMENT_PARAM, "Inappropriate liability payment parameters." },
            { (int)ErrCode.LIAB_PAYMENT_SHOULD_BE_LESS_THAN_BALANCE, "Liability payment should be less than the balance." },
            { (int)ErrCode.INAPPROPRIATE_REC_CREATION_PARAM, "Inappropriate receivable creation parameters." },
            { (int)ErrCode.INAPPROPRIATE_REC_CLEARING_PARAM, "Inappropriate receivable clearing parameters." },
            { (int)ErrCode.REC_CLEARING_SHOULD_BE_LESS_THAN_BALANCE, "Receivable clearing should be less than the balance." },
            { (int)ErrCode.REC_ALREADY_GENERATED, "Receivable is already generated." }
        };

        public static int ToHttpStatus(int errCode)
        {
            switch (errCode)
            {
                case (int)ErrCode.SUCCESS: return 200;
                case (int)ErrCode.INSUFFICINT_PRIVILGES: return 403;
                case (int)ErrCode.CONCURRENCY: return 409;
                case (int)ErrCode.USER_LOG_FAILURE: return 500;
                case (int)ErrCode.INSUFFICIENT_FUND:
                case (int)ErrCode.INAPPROPRIATE_LIAB_CREATION_PARAM:
                case (int)ErrCode.INAPPROPRIATE_LIAB_PAYMENT_PARAM:
                case (int)ErrCode.LIAB_PAYMENT_SHOULD_BE_LESS_THAN_BALANCE:
                case (int)ErrCode.INAPPROPRIATE_REC_CREATION_PARAM:
                case (int)ErrCode.INAPPROPRIATE_REC_CLEARING_PARAM:
                case (int)ErrCode.REC_CLEARING_SHOULD_BE_LESS_THAN_BALANCE:
                case (int)ErrCode.REC_ALREADY_GENERATED:
                    return 400;
                case (int)ErrCode.INVALID_USER_ID:
                case (int)ErrCode.FAILURE:
                default:
                    return errCode == (int)ErrCode.FAILURE ? 500 : 400;
            }
        }

        public static string ToMessage(int errCode)
        {
            string msg;
            return Messages.TryGetValue(errCode, out msg) ? msg : "Unexpected error (code " + errCode + ").";
        }
    }
}
