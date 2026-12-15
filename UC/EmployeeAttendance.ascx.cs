using System;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Configuration;
using OFHMS.Classes;
using System.Web.UI.WebControls;
using MyEnums;


public partial class UC_EmployeeAttendance : System.Web.UI.UserControl
{

    #region Page Variables
    // Variables for RadComoBox Selected Value
    protected string strType;
    protected bool isError = false;
    protected bool isInsertClicked = false;
    protected string strEnteredDate;



    // Div Message String & Others
    protected string strDepartmentName;
    protected string strDivMessage;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        divMsg.Visible = false;

        if (Session["@pINUSCODE"] == null)
        {
            Response.Redirect("~/Login.aspx");
            return;
        }

        if (!IsPostBack)
        {

            /// <summary>
            /// Checks User's Privileges
            /// </summary>
            if (AuthenticateUser(Convert.ToInt32(Session["@pINUSCODE"]), Convert.ToInt32(Session["@pINAMCODE"]), Objects.EMPAT, Operations.VIEW) == ErrCode.INSUFFICINT_PRIVILGES)
            {
                return;
            }


        }

        DateTime date = DateTime.Now;
        var firstDayOfMonth = new DateTime(date.Year, date.Month, 1).AddMonths(-1);
        var lastDayOfMonth = firstDayOfMonth.AddMonths(2).AddDays(-1);
        rdpFrom.SelectedDate = firstDayOfMonth; //Convert.ToDateTime("7/1/2019"); // System.DateTime.Now.AddDays(-2); 
        rdpTo.SelectedDate = lastDayOfMonth; //System.DateTime.Now.AddDays(1);

        RadComboBox cboEdtVCEMNAME = (RadComboBox)oPanel.FindControl("cboEdtVCEMNAME");
        cboEdtVCEMNAME.DataSource = employeeCombo();
        cboEdtVCEMNAME.DataValueField = "INEMCODE";
        cboEdtVCEMNAME.DataTextField = "VCEMNAME";
        cboEdtVCEMNAME.DataBind();
        cboEdtVCEMNAME.Items.Insert(0, new RadComboBoxItem("None", "0"));

        bindGrid();

        Label lblService = (Label)this.Parent.FindControl("lblService");
        lblService.Text = Session["@pVCAMDESC"].ToString();

        Label lblUser = (Label)this.Parent.FindControl("lblUser");
        lblUser.Text = Session["@pVCUSNAME"].ToString();


    }

    protected void bindGrid()
    {
        oRadGrid.Rebind();
    }

    protected DataSet Grid()
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oSqlCommand = new SqlCommand("spAttndGrid", oSqlConnection);
        SqlDataAdapter oSqlDataAdapter = new SqlDataAdapter();
        DataSet oDataSet = new DataSet();

        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {
            RadComboBox cboEdtVCEMNAME = (RadComboBox)oPanel.FindControl("cboEdtVCEMNAME");
            oSqlCommand.Parameters.Add("@pINEMCODE", SqlDbType.VarChar).Value = cboEdtVCEMNAME.SelectedValue;

            oSqlCommand.Parameters.Add("@pFROM", SqlDbType.VarChar).Value = rdpFrom.SelectedDate.ToString();
            oSqlCommand.Parameters.Add("@pTO", SqlDbType.VarChar).Value = rdpTo.SelectedDate.ToString();
            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            oSqlCommand.Connection.Open();

            oSqlDataAdapter.SelectCommand = oSqlCommand;
            oSqlDataAdapter.Fill(oDataSet);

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
            oSqlDataAdapter.Dispose();
        }

        return oDataSet;
    }

    protected void oRadGrid_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        DataSet oDataSet = new DataSet();

        try
        {
            oDataSet = Grid();
            oRadGrid.DataSource = oDataSet;

        }
        catch (Exception ex)
        {
            Common.setMessage(divMsg, ex.Message, true);
        }
        finally
        {
            oDataSet = null;
        }
    }

    protected void oRadGrid_PreRender(object sender, EventArgs e)
    {
        RadAjaxLoadingPanel ralp = (RadAjaxLoadingPanel)this.Parent.FindControl("ralpDefault");
        RadAjaxPanel rap = (RadAjaxPanel)this.Parent.FindControl("rapContent");
        ramUC.AjaxSettings.Clear();
        ramUC.AjaxSettings.AddAjaxSetting(oRadGrid, oRadGrid, ralp);
        ramUC.AjaxSettings.AddAjaxSetting(oRadGrid, divMsg, null);
    }

    protected void oRadGrid_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridEditFormItem && e.Item.IsInEditMode)
        {
            ///////////////////////////////////
            //set focus to first ediatble field
            ///////////////////////////////////

            RadDatePicker rdpEdtDTATDATE = (RadDatePicker)e.Item.FindControl("rdpEdtDTATDATE");
            rdpEdtDTATDATE.Focus();

        }

    }
    protected void oRadGrid_ItemDataBound(object sender, GridItemEventArgs e)
    {

        // Get RadGrid GridBoundColumn for setting values in edited fields
        if (e.Item is GridDataItem)
        {
            strType = ((GridDataItem)e.Item)["TIATTNAM"].Text;

        }

        // Initialize RadComboBox alongwith selected value
        if ((e.Item is GridEditFormItem) && (e.Item.IsInEditMode))
        {
            GridEditFormItem oGridEditFormItem = (GridEditFormItem)e.Item;

            RadComboBox cboEdtVCATTYPE = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCATTYPE");
            cboEdtVCATTYPE.DataSource = attypeCombo();
            cboEdtVCATTYPE.DataValueField = "INATCODE";
            cboEdtVCATTYPE.DataTextField = "VCATTYPE";
            cboEdtVCATTYPE.DataBind();

            // in case update mode
            if (isInsertClicked == false) { cboEdtVCATTYPE.SelectedValue = strType; }

            // in case insert mode
            if (isInsertClicked == true) { cboEdtVCATTYPE.Items.Insert(0, new RadComboBoxItem("None", "0")); }

            RadDatePicker rdpEdtDTATDATE = (RadDatePicker)e.Item.FindControl("rdpEdtDTATDATE");
            // in case insert mode
            if (isInsertClicked == true) { rdpEdtDTATDATE.DbSelectedDate = System.DateTime.Now; }
            else
                // in case update mode
                rdpEdtDTATDATE.DbSelectedDate = strEnteredDate;

        }
    }

    protected void oRadGrid_InsertCommand(object source, GridCommandEventArgs e)
    {
        //ramUC.Alert("Insert triggerred");
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oSqlCommand = new SqlCommand("spAttndAdd", oSqlConnection);
        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {

            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);
            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]); ;

            RadComboBox cboEdtVCEMNAME = (RadComboBox)oPanel.FindControl("cboEdtVCEMNAME");
            oSqlCommand.Parameters.Add("@pINEMCODE", SqlDbType.Int).Value = cboEdtVCEMNAME.SelectedValue;

            RadDatePicker rdpEdtDTATDATE = (RadDatePicker)e.Item.FindControl("rdpEdtDTATDATE");
            oSqlCommand.Parameters.Add("@pDTATDATE", SqlDbType.DateTime).Value = rdpEdtDTATDATE.DbSelectedDate;

            TextBox txtEdtDTATSIIN = (TextBox)e.Item.FindControl("txtEdtDTATSIIN");
            oSqlCommand.Parameters.Add("@pDTATSIIN", SqlDbType.DateTime).Value = Convert.ToDateTime(txtEdtDTATSIIN.Text);

            TextBox txtEdtDTATSIOF = (TextBox)e.Item.FindControl("txtEdtDTATSIOF");
            oSqlCommand.Parameters.Add("@pDTATSIOF", SqlDbType.DateTime).Value = Convert.ToDateTime(txtEdtDTATSIOF.Text);

            RadComboBox cboEdtVCATTYPE = (RadComboBox)e.Item.FindControl("cboEdtVCATTYPE");
            oSqlCommand.Parameters.Add("@pTIATTYPE", SqlDbType.Int).Value = cboEdtVCATTYPE.SelectedValue;

            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;

            oSqlCommand.Connection.Open();
            oSqlCommand.ExecuteNonQuery();

            oRadGrid.CurrentPageIndex = Convert.ToInt32(Session["CurrentPageIndex"]);
            oRadGrid.Rebind();

            strDivMessage = "Employee (" + cboEdtVCEMNAME.Text + ") Attendance along with Date (" + rdpEdtDTATDATE.DbSelectedDate + ") has been added successfully!";

        }

        catch (Exception ex)
        {
            Common.setMessage(divMsg, ex.Message, true);
        }

        finally
        {
            Common.setMessage(divMsg, strDivMessage, false);
        }

    }

    protected void oRadGrid_UpdateCommand(object source, GridCommandEventArgs e)
    {
        //ramUC.Alert("Update triggerred");
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oSqlCommand = new SqlCommand("spDepttEdit", oSqlConnection);
        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {
            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);

            TextBox txtEdtINDPCODE = (TextBox)e.Item.FindControl("txtEdtINDPCODE");
            oSqlCommand.Parameters.Add("@pINDPCODE", SqlDbType.Int).Value = txtEdtINDPCODE.Text;

            TextBox txtEdtVCDPACRN = (TextBox)e.Item.FindControl("txtEdtVCDPACRN");
            oSqlCommand.Parameters.Add("@pVCDPACRN", SqlDbType.VarChar, 3).Value = txtEdtVCDPACRN.Text;

            TextBox txtEdtVCDPDESC = (TextBox)e.Item.FindControl("txtEdtVCDPDESC");
            oSqlCommand.Parameters.Add("@pVCDPDESC", SqlDbType.VarChar).Value = txtEdtVCDPDESC.Text;

            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]); ;

            TextBox txtEdtINDPVRSN = (TextBox)e.Item.FindControl("txtEdtINDPVRSN");
            oSqlCommand.Parameters.Add("@pINDPVRSN", SqlDbType.Int).Value = txtEdtINDPVRSN.Text;

            RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
            oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = cboEdtINYSCODE.SelectedValue;

            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;

            oSqlCommand.Connection.Open();
            oSqlCommand.ExecuteNonQuery();

            strDivMessage = "Department Code (" + txtEdtINDPCODE.Text + ") along with Name (" + txtEdtVCDPDESC.Text + ") has been updated successfully!";

            bindGrid();

        }

        catch (Exception ex)
        {
            Common.setMessage(divMsg, ex.Message, true);
        }

        finally
        {
            Common.setMessage(divMsg, strDivMessage, false);
            oSqlCommand.Connection.Close();
            oSqlCommand.Connection.Dispose();
        }

    }

    protected void oRadGrid_DeleteCommand(object source, GridCommandEventArgs e)
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oSqlCommand = new SqlCommand("spAttndDelete", oSqlConnection);
        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {

            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);
            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
            oSqlCommand.Parameters.Add("@pINEMCODE", SqlDbType.Int).Value = e.Item.OwnerTableView.DataKeyValues[e.Item.ItemIndex]["INEMCODE"];
            oSqlCommand.Parameters.Add("@pDTATDATE", SqlDbType.DateTime).Value = e.Item.OwnerTableView.DataKeyValues[e.Item.ItemIndex]["DTATDATE"];
            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;


            oSqlCommand.Connection.Open();
            oSqlCommand.ExecuteNonQuery();

            RadDatePicker rdpEdtDTATDATE = (RadDatePicker)e.Item.FindControl("rdpEdtDTATDATE");
            strDivMessage = "Employee (" + cboEdtVCEMNAME.Text + ") Attendance along with Date (" + rdpEdtDTATDATE.DbSelectedDate + ") has been deleted successfully!";

            oRadGrid.CurrentPageIndex = Convert.ToInt32(Session["CurrentPageIndex"]);
            oRadGrid.Rebind();
        }

        catch (Exception ex)
        {
            strDivMessage = ex.Message;
            isError = true;
            Common.setMessage(divMsg, strDivMessage, isError);
        }

        finally
        {
            Common.setMessage(divMsg, strDivMessage, isError);
            oSqlCommand.Connection.Close();
            oSqlCommand.Connection.Dispose();

        }
    }

    // triggers when any event clicked within Radgrid
    protected void oRadGrid_ItemCommand(object source, GridCommandEventArgs e)
    {
        Session["CurrectPageIndex"] = oRadGrid.CurrentPageIndex;

        if (e.CommandName == RadGrid.InitInsertCommandName)
        {
            isInsertClicked = true;
        }

        else if (e.CommandName == RadGrid.DeleteCommandName)
        {
            //strDepartmentName = ((GridDataItem)e.Item)["Department"].Text;
        }

    }

    protected void oRadGrid_CancelCommand(object source, GridCommandEventArgs e)
    {
        oRadGrid.CurrentPageIndex = Convert.ToInt32(Session["CurrentPageIndex"]);
    }

    protected void btnFilter_Click(object sender, EventArgs e)
    {
        divMsg.Visible = false;

        oRadGrid.AllowFilteringByColumn = !oRadGrid.AllowFilteringByColumn;

        oRadGrid.Rebind();

    }

    protected DataTable attypeCombo()
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oAcchdSqlCommand = new SqlCommand("spAttndCombo", oSqlConnection);

        oAcchdSqlCommand.CommandType = CommandType.StoredProcedure;
        oAcchdSqlCommand.Connection.Open();

        oAcchdSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;

        SqlDataAdapter oSqlDataAdapter = new SqlDataAdapter(oAcchdSqlCommand);

        DataTable oDataTable = new DataTable();
        oSqlDataAdapter.Fill(oDataTable);

        oAcchdSqlCommand.Connection.Close();
        oAcchdSqlCommand.Connection.Dispose();

        return oDataTable;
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
        SqlCommand oSpjnlSqlCommand = new SqlCommand("spEmplyCombo", oSqlConnection);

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