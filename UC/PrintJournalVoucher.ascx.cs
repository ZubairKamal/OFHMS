using System;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Configuration;
using OFHMS.Classes;
using System.Web.UI.WebControls;
using MyEnums;


public partial class UC_PrintJournalVoucher : System.Web.UI.UserControl
{

    protected int ID = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        this.Page.LoadComplete += new EventHandler(redirect);

        //if (Session["UserID"] == null)
        //{
        //    Response.Redirect("~/Login.aspx");
        //}

        //divMsg.Visible = false;

        ID = ((_Default)this.Page.Page).ReportRecordID;
    }

    protected void btnBack_Click(object sender, EventArgs e)
    {
        RedirectTo = Constants.UCNAME_GJRNL;
    }

    public void redirect(Object obj, EventArgs e)
    {
        if (RedirectTo != null)
        {
            ((_Default)this.Page.Page).loadUserControl(RedirectTo);
        }
    }

    private string RedirectTo
    {
        get
        {
            return (string)ViewState["RedirectTo"];
        }
        set
        {
            ViewState["RedirectTo"] = value;
        }
    }

}