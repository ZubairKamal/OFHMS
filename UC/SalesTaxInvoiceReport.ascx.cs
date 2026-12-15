using System;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Configuration;
using OFHMS.Classes;
using System.Web.UI.WebControls;
using MyEnums;
using Microsoft.Reporting.WebForms;

public partial class UC_SalesTaxInvoiceReport : System.Web.UI.UserControl
{
    #region Page Variables
    // Variables for RadComoBox Selected Value
    protected string MyReportID = "";
    protected string MySalesTaxInvoice = "";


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

        //divMsg.Visible = false;

        if (this.ViewState["IsPostBack"] == null)
        {
            MyReportID = "SalesTaxInvoice";

            /// <summary>
            /// Checks User's Privileges
            /// </summary>
            if (AuthenticateUser(Convert.ToInt32(Session["@pINUSCODE"]), Convert.ToInt32(Session["@pINAMCODE"]), Objects.STRPT, Operations.VIEW) == ErrCode.INSUFFICINT_PRIVILGES)
            {
                return;
            }

            this.ViewState["IsPostBack"] = true;

            RadComboBox cboInvoice = (RadComboBox) FindControl("cboInvoice");
            cboInvoice.DataSource = salesTaxCombo(); // for new combo method name, selected value variable name to be changed
            cboInvoice.DataValueField = "INICCODE";
            cboInvoice.DataTextField = "VCICNMBR";

            //// in case update mode
            //if (isInsertClicked == false) { cboInvoice.SelectedValue = strVoucherTypeCode; }
            ////cboEdtVCVTDESC.SelectedValue = (isInsertClicked == false) ? strVoucherTypeCode : "0";

            cboInvoice.DataBind();  // if this method isn't invoked then the data in the combo won't be initialized
            cboInvoice.SelectedIndex = 0;
            MySalesTaxInvoice = cboInvoice.SelectedValue;

        }

        this.Page.LoadComplete += new EventHandler(redirect);

        //rdpFrom.SelectedDate = System.DateTime.Now.AddDays(-1);
        //rdpTo.SelectedDate = System.DateTime.Now.AddDays(1);

        //Label lblService = (Label)this.Parent.FindControl("lblService");
        //lblService.Text = Session["@pVCAMDESC"].ToString();

        //Label lblUser = (Label)this.Parent.FindControl("lblUser");
        //lblUser.Text = Session["@pVCUSNAME"].ToString();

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
        MySalesTaxInvoice = cboInvoice.SelectedValue;
    }

    protected void cboInvoice_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
    {
        MyReportID = "SalesTaxInvoice";
        MySalesTaxInvoice = cboInvoice.SelectedValue;

    }

    protected DataTable salesTaxCombo()
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oSqlCommand = new SqlCommand("spInvceCombo", oSqlConnection);

        oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = 10; // cboEdtVCAMDESC.SelectedValue;
        oSqlCommand.CommandType = CommandType.StoredProcedure;
        oSqlCommand.Connection.Open();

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