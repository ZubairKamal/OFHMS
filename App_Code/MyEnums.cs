using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

/// <summary>
/// Summary description for MyEnums
/// System Objects and Operations are used in Privileges
/// </summary>
namespace MyEnums
{

    public enum Objects
    {
        /// <summary>
        /// System objects
        /// </summary>
        DASHB = 10,
        MRCPY = 20,
        CSTCN = 30,
        VCTMP = 40,
        SPJNL = 50,
        WDFEX = 60,
        ACCHD = 70,
        DEPTT = 80,
        TRANS = 90,
        VENDR = 100,
        GJRNL = 110,
        SUPPL = 120,
        INVTY = 130,
        CCNST = 140,
        USERS1 = 150,
        USPRV1 = 160,
        CCTRF = 170,
        FNDAD = 180,
        GLDGR1 = 190,
        RTRPT1 = 200,
        DLIAB = 210,
        DTEMP = 220,
        BKLOG = 230,
        EXRPT1 = 240,
        RTRPT = 250,
        RVRPT = 260,
        EXRPT = 270,
        GLDGR = 280,
        SPJLS = 290,
        TRBLN = 300,
        QUOTN = 310,
        QITEM = 320,
        ITEMS = 330,
        CUSTM = 340,
        QSRPT = 350,
        DCHLN = 360,
        DITEM = 370,
        DSRPT = 380,
        INVCE = 390,
        PORDR = 400,
        PITEM = 410,
        IITEM = 420,
        ISRPT = 430,
        STRPT = 440,
        USERS = 450,
        USMOD = 460,
        USPRV = 470,
        SPJNR = 480,
        PCLTR = 490,
        INSTM = 500,
        BLSHT = 510,
        INSMM = 520,
        EMATD = 530,
        JCARD = 540,
        JDLAY = 550,
        EMPLY = 560,
        EMSLB = 570,
        EMPAT = 580,
        PRJOB = 590,
        MIPRS = 600,
        OVRTM = 610,
        DIPRS = 620,
        MEXPN = 630,
        MINCO = 640,
        FATWA = 650,
        PLANG = 660,
        GRCVB = 670,
        RRCVB = 680

    }

    public enum Operations
    {
        /// <summary>
        /// System operations
        /// </summary>
        VIEW = 10,
        ADD = 20,
        DELETE = 30,
        EDIT = 40,
        DISCARD = 50,
        RESTORE = 60

    }

    public enum ErrCode
    {
        /// <summary>
        /// System Error Codes
        /// </summary>
        SUCCESS = 101,
        INSUFFICINT_PRIVILGES = 1001,
        INVALID_USER_ID = 1003,
        FAILURE = 2001,
        INSUFFICIENT_FUND = 2002, // Cost Center does not have enough amount to make payment
        CONCURRENCY = 2003,
        USER_LOG_FAILURE = 2004,
        INAPPROPRIATE_LIAB_CREATION_PARAM = 2005, // To create Liability, VT : Debit, CC : None, Account : Other than Accounts Payable
        INAPPROPRIATE_LIAB_PAYMENT_PARAM = 2006, // To pay Liability, VT : Credit, CC : Other than None, Account : Cash or Bank
        LIAB_PAYMENT_SHOULD_BE_LESS_THAN_BALANCE = 2007, // At the time of Payment Liability, the paid amount should be less the Vendor Balance Amount
        INAPPROPRIATE_REC_CREATION_PARAM = 2008, // To create Receivable, VT : Credit, CC : None, Account : Other than Accounts Receivable
        INAPPROPRIATE_REC_CLEARING_PARAM = 2009, // To clear Receivable, VT : Debit, CC : Other than None, Account : Cash or Bank
        REC_CLEARING_SHOULD_BE_LESS_THAN_BALANCE = 2010, // At the time of clearing Receivable, the received amount should be less the Customer Balance Amount
        REC_ALREADY_GENERATED = 2011 // If Receivable is already generated then this error code is raised
    }

}