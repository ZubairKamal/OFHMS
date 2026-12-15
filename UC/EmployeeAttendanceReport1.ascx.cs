using System;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Configuration;
using OFHMS.Classes;
using System.Web.UI.WebControls;
using MyEnums;
using Microsoft.Reporting.WebForms;

public partial class UC_EmployeeAttendanceReport : System.Web.UI.UserControl
{
    protected string MyReportID = "EmployeeAttendanceReport";
    protected string MyDepartmentID = "";
    protected string MyAccountID = "";

    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["@pINUSCODE"] == null)
        {
            Response.Redirect("~/Login.aspx");
            return;
        }

        if (IsPostBack)
        {
            RadComboBox cboEdtVCEMNAME = (RadComboBox)oPanel.FindControl("cboEdtVCEMNAME");
            cboEdtVCEMNAME.DataSource = employeeCombo();
            cboEdtVCEMNAME.DataValueField = "INEMCODE";
            cboEdtVCEMNAME.DataTextField = "VCEMNAME";
            cboEdtVCEMNAME.DataBind();
            cboEdtVCEMNAME.Items.Insert(0, new RadComboBoxItem("None", "0"));
        }

        this.Page.LoadComplete += new EventHandler(redirect);

        rdpFrom.SelectedDate = System.DateTime.Now.AddDays(-1);
        rdpTo.SelectedDate = System.DateTime.Now.AddDays(1);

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

    protected DataTable employeeCombo()
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oSpjnlSqlCommand = new SqlCommand("spEmployeeCombo", oSqlConnection);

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


}