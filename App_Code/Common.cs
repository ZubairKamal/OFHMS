using System.Configuration;
using System.Web.UI.HtmlControls;

namespace OFHMS.Classes
{
    public static class Common
    {
        public static string getConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString;
        }

        public static void setMessage(HtmlGenericControl divMsg, string strMessage, bool blnIsError)
        {
            divMsg.Attributes["class"] = blnIsError
                ? "vp-alert vp-alert-danger"
                : "vp-alert vp-alert-warning";

            divMsg.InnerText = strMessage;
            divMsg.Visible = true;
        }

        public static string resolveControlName(int intFeatureID)
        {
            switch (intFeatureID)
            {
                case Constants.FEATURE_DASHB:
                    return Constants.UCNAME_DASHB;
                case Constants.FEATURE_ACCHD:
                    return Constants.UCNAME_ACCHD;
                case Constants.FEATURE_DEPTT:
                    return Constants.UCNAME_DEPTT;
                case Constants.FEATURE_TRANS:
                    return Constants.UCNAME_TRANS;
                case Constants.FEATURE_VENDR:
                    return Constants.UCNAME_VENDR;
                case Constants.FEATURE_GJRNL:
                    return Constants.UCNAME_GJRNL;
                case Constants.FEATURE_SUPPL:
                    return Constants.UCNAME_SUPPL;
                case Constants.FEATURE_INVTY:
                    return Constants.UCNAME_INVTY;
                case Constants.FEATURE_SPJNL:
                    return Constants.UCNAME_SPJNL;
                case Constants.FEATURE_VCTMP:
                    return Constants.UCNAME_VCTMP;
                case Constants.FEATURE_RTRPT:
                    return Constants.UCNAME_RTRPT;
                case Constants.FEATURE_RVRPT:
                    return Constants.UCNAME_RVRPT;
                case Constants.FEATURE_EXRPT:
                    return Constants.UCNAME_EXRPT;
                case Constants.FEATURE_GLDGR:
                    return Constants.UCNAME_GLDGR;
                case Constants.FEATURE_SPJLS:
                    return Constants.UCNAME_SPJLS;
                case Constants.FEATURE_TRBLN:
                    return Constants.UCNAME_TRBLN;
                case Constants.FEATURE_QUOTN:
                    return Constants.UCNAME_QUOTN;
                case Constants.FEATURE_ITEMS:
                    return Constants.UCNAME_ITEMS;
                case Constants.FEATURE_CUSTM:
                    return Constants.UCNAME_CUSTM;
                case Constants.FEATURE_QSRPT:
                    return Constants.UCNAME_QSRPT;
                case Constants.FEATURE_DCHLN:
                    return Constants.UCNAME_DCHLN;
                case Constants.FEATURE_DSRPT:
                    return Constants.UCNAME_DSRPT;
                case Constants.FEATURE_INVCE:
                    return Constants.UCNAME_INVCE;
                case Constants.FEATURE_PORDR:
                    return Constants.UCNAME_PORDR;
                case Constants.FEATURE_ISRPT:
                    return Constants.UCNAME_ISRPT;
                case Constants.FEATURE_STRPT:
                    return Constants.UCNAME_STRPT;
                case Constants.FEATURE_USERS:
                    return Constants.UCNAME_USERS;
                case Constants.FEATURE_USMOD:
                    return Constants.UCNAME_USMOD;
                case Constants.FEATURE_USPRV:
                    return Constants.UCNAME_USPRV;
                case Constants.FEATURE_SPJNR:
                    return Constants.UCNAME_SPJNR;
                case Constants.FEATURE_PCLTR:
                    return Constants.UCNAME_PCLTR;
                case Constants.FEATURE_INSTM:
                    return Constants.UCNAME_INSTM;
                case Constants.FEATURE_BLSHT:
                    return Constants.UCNAME_BLSHT;
                case Constants.FEATURE_INSMM:
                    return Constants.UCNAME_INSMM;
                case Constants.FEATURE_EMATD:
                    return Constants.UCNAME_EMATD;
                case Constants.FEATURE_JCARD:
                    return Constants.UCNAME_JCARD;
                case Constants.FEATURE_JDLAY:
                    return Constants.UCNAME_JDLAY;
                case Constants.FEATURE_EMPLY:
                    return Constants.UCNAME_EMPLY;
                case Constants.FEATURE_EMSLB:
                    return Constants.UCNAME_EMSLB;
                case Constants.FEATURE_EMPAT:
                    return Constants.UCNAME_EMPAT;
                case Constants.FEATURE_PRJOB:
                    return Constants.UCNAME_PRJOB;
                case Constants.FEATURE_MIPRS:
                    return Constants.UCNAME_MIPRS;
                case Constants.FEATURE_OVRTM:
                    return Constants.UCNAME_OVRTM;
                case Constants.FEATURE_DIPRS:
                    return Constants.UCNAME_DIPRS;
                case Constants.FEATURE_MEXPN:
                    return Constants.UCNAME_MEXPN;
                case Constants.FEATURE_MINCO:
                    return Constants.UCNAME_MINCO;
                case Constants.FEATURE_FATWA:
                    return Constants.UCNAME_FATWA;
                case Constants.FEATURE_PLANG:
                    return Constants.UCNAME_PLANG;
                case Constants.FEATURE_GRCVB:
                    return Constants.UCNAME_GRCVB;
                case Constants.FEATURE_RRCVB:
                    return Constants.UCNAME_RRCVB;
                case Constants.FEATURE_RPYVB:
                    return Constants.UCNAME_RPYVB;

                default:
                    return string.Empty;
            }
        }
    }
}