using System;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Configuration;
using OFHMS.Classes;
using System.Web.UI.WebControls;
using MyEnums;
using Microsoft.Reporting.WebForms;

public partial class UC_SpecialJournals : System.Web.UI.UserControl
{
    #region Page Variables
    // Variables for RadComoBox Selected Value
    protected string MyReportID = "SpecialJournal";
    protected string MyDepartmentID = "";
    protected string MyAccountID = "";


    // Div Message String & Others
    //protected string strDivMessage;
    protected string strDivMessage;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["@pINUSCODE"] == null)
        {
            Response.Redirect("~/Login.aspx");
            return;
        }

        if (this.ViewState["IsPostBack"] == null)
        {

            /// <summary>
            /// Checks User's Privileges
            /// </summary>
            if (AuthenticateUser(Convert.ToInt32(Session["@pINUSCODE"]), Convert.ToInt32(Session["@pINAMCODE"]), Objects.SPJLS, Operations.VIEW) == ErrCode.INSUFFICINT_PRIVILGES)
            {
                return;
            }

            this.ViewState["IsPostBack"] = true;
        }

        if (IsPostBack)
        {
            RadComboBox cboEdtVCVNNAME = (RadComboBox)oPanel.FindControl("cboEdtVCVNNAME");
            cboEdtVCVNNAME.DataSource = vendorCombo();
            cboEdtVCVNNAME.DataValueField = "INVNCODE";
            cboEdtVCVNNAME.DataTextField = "VCVNNAME";
            cboEdtVCVNNAME.DataBind();
            cboEdtVCVNNAME.Items.Insert(0, new RadComboBoxItem("None", "0"));
        }

        this.Page.LoadComplete += new EventHandler(redirect);

        DateTime date = DateTime.Now;
        var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
        var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
        rdpFrom.SelectedDate = firstDayOfMonth; //Convert.ToDateTime("7/1/2019"); // System.DateTime.Now.AddDays(-2); 
        rdpTo.SelectedDate = lastDayOfMonth; //System.DateTime.Now.AddDays(1);

        //rdpTo.SelectedDate = System.DateTime.Now.AddDays(1);

        Label lblService = (Label)this.Parent.FindControl("lblService");
        lblService.Text = Session["@pVCAMDESC"].ToString();

        Label lblUser = (Label)this.Parent.FindControl("lblUser");
        lblUser.Text = Session["@pVCUSNAME"].ToString();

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

    protected void ibtnPrint_Click(object sender, EventArgs e)
    {
        this.Page.LoadComplete += new EventHandler(redirect);
    }

    protected DataTable vendorCombo()
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oSpjnlSqlCommand = new SqlCommand("spVendorCombo", oSqlConnection);

        oSpjnlSqlCommand.CommandType = CommandType.StoredProcedure;
        oSpjnlSqlCommand.Connection.Open();

        oSpjnlSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;

        SqlDataAdapter oSqlDataAdapter = new SqlDataAdapter(oSpjnlSqlCommand);

        DataTable oDataTable = new DataTable();
        oSqlDataAdapter.Fill(oDataTable);

        oSpjnlSqlCommand.Connection.Close();
        oSpjnlSqlCommand.Connection.Dispose();

        return oDataTable;
    }


    protected DataTable departmentCombo()
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oSqlCommand = new SqlCommand("spDepttCombo", oSqlConnection);

        oSqlCommand.CommandType = CommandType.StoredProcedure;
        oSqlCommand.Connection.Open();

        oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
        oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;

        SqlDataAdapter oSqlDataAdapter = new SqlDataAdapter(oSqlCommand);

        DataTable oDataTable = new DataTable();
        oSqlDataAdapter.Fill(oDataTable);

        oSqlCommand.Connection.Close();
        oSqlCommand.Connection.Dispose();

        return oDataTable;
    }

    protected ErrCode AuthenticateUser(int user, int amcode, Objects objt, Operations oprn)
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oSqlCommand = new SqlCommand("spUsersAuthenticate", oSqlConnection);

        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {
            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = user;
            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = amcode;
            oSqlCommand.Parameters.Add("@pINOBCODE", SqlDbType.Int).Value = objt;
            oSqlCommand.Parameters.Add("@pINOPCODE", SqlDbType.Int).Value = oprn;
            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            oSqlCommand.Connection.Open();

            oSqlCommand.ExecuteReader();

            oSqlCommand.Connection.Close();
            oSqlCommand.Connection.Dispose();

            if (Convert.ToInt32(oSqlCommand.Parameters["@pRetVal"].Value) == Convert.ToInt32(ErrCode.INSUFFICINT_PRIVILGES))
            {
                strDivMessage = "Insufficient user privileges!";
                Common.setMessage(divMsg, strDivMessage, true);
                return ErrCode.INSUFFICINT_PRIVILGES;
            }
        }
        catch (Exception ex)
        {
            Common.setMessage(divMsg, ex.Message, true);
        }

        finally
        {
            oSqlConnection.Close();
            oSqlConnection.Dispose();
            oSqlCommand.Dispose();
        }


        return ErrCode.SUCCESS;

    }

}