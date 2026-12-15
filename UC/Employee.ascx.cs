using System;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Configuration;
using OFHMS.Classes;
using System.Web.UI.WebControls;
using MyEnums;


public partial class UC_Employee : System.Web.UI.UserControl
{

    #region Page Variables
    // Variables for RadComoBox Selected Value
    protected string strStatus;
    protected string strDepartmentCode;
    protected string strJoiningDate;
    protected bool isError = false;
    protected bool isInsertClicked = false;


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
            if (AuthenticateUser(Convert.ToInt32(Session["@pINUSCODE"]), Convert.ToInt32(Session["@pINAMCODE"]), Objects.EMPLY, Operations.VIEW) == ErrCode.INSUFFICINT_PRIVILGES)
            {
                return;
            }

            bindGrid();


        }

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
        SqlCommand oSqlCommand = new SqlCommand("spEmplyGrid", oSqlConnection);
        SqlDataAdapter oSqlDataAdapter = new SqlDataAdapter();
        DataSet oDataSet = new DataSet();

        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {
            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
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

    protected void oRadGrid_ItemDataBound(object sender, GridItemEventArgs e)
    {

        // Get RadGrid GridBoundColumn for setting values in edited fields
        if (e.Item is GridDataItem)
        {
            strDepartmentCode = ((GridDataItem)e.Item)["INDPCODE"].Text;
            strJoiningDate = ((GridDataItem)e.Item)["DTEMJOIN"].Text;
            strStatus = ((GridDataItem)e.Item)["Status"].Text;

        }

        // Initialize RadComboBox alongwith selected value
        if ((e.Item is GridEditFormItem) && (e.Item.IsInEditMode))
        {
            GridEditFormItem oGridEditFormItem = (GridEditFormItem)e.Item;

            RadComboBox cboEdtVCDPDESC = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCDPDESC");
            cboEdtVCDPDESC.DataSource = departmentCombo();
            cboEdtVCDPDESC.DataValueField = "INDPCODE";
            cboEdtVCDPDESC.DataTextField = "VCDPDESC";
            // in case update mode
            if (isInsertClicked == false) { cboEdtVCDPDESC.SelectedValue = strDepartmentCode; }
            cboEdtVCDPDESC.DataBind();
            // in case insert mode
            if (isInsertClicked == true) { cboEdtVCDPDESC.Items.Insert(0, new RadComboBoxItem("None", "0")); }


            RadComboBox cboEdtINYSCODE = (RadComboBox)oGridEditFormItem.FindControl("cboEdtINYSCODE");
            cboEdtINYSCODE.DataSource = statusCombo();
            cboEdtINYSCODE.DataValueField = "INYSCODE";
            cboEdtINYSCODE.DataTextField = "VCYSDESC";
            cboEdtINYSCODE.SelectedValue = strStatus;
            cboEdtINYSCODE.DataBind();


            #region validations before updating a record
            if (isInsertClicked == false)
            {
                //cboEdtVCCCDESC.Enabled = false;
                //cboEdtVCVTDESC.Enabled = false;
                //cboEdtVCDPDESC.Enabled = false;
                //cboEdtVCACNAME.Enabled = false;
                //TextBox txtEdtMNTRAMNT = (TextBox)e.Item.FindControl("txtEdtMNTRAMNT");
                //txtEdtMNTRAMNT.Enabled = false;
                //cboEdtINYSCODE.Enabled = false;
                RadDatePicker rdpEdtDTEMJOIN = (RadDatePicker)oGridEditFormItem.FindControl("rdpEdtDTEMJOIN");
                rdpEdtDTEMJOIN.DbSelectedDate = strJoiningDate;

            }
            #endregion

            #region validations before inserting a record
            if (isInsertClicked == true)
            {
                //TextBox txtEdtMNTRAMNT = (TextBox)e.Item.FindControl("txtEdtMNTRAMNT");
                //if (txtEdtMNTRAMNT.Text == "0" || txtEdtMNTRAMNT.Text == "")
                //{
                //    txtEdtMNTRAMNT.Text = "";
                //    RequiredFieldValidator orfvtxtEdtMNTRAMNT = (RequiredFieldValidator)e.Item.FindControl("rfvtxtEdtMNTRAMNT");
                //    orfvtxtEdtMNTRAMNT.ErrorMessage = "The Amount must be greater then zero";
                //}
                cboEdtINYSCODE.SelectedValue = "Entered";
                cboEdtINYSCODE.Enabled = false;

                RadDatePicker rdpEdtDTEMJOIN = (RadDatePicker)oGridEditFormItem.FindControl("rdpEdtDTEMJOIN");
                rdpEdtDTEMJOIN.DbSelectedDate = System.DateTime.Now;

            }
            #endregion

        }
    }

    protected void oRadGrid_InsertCommand(object source, GridCommandEventArgs e)
    {
        //ramUC.Alert("Insert triggerred");
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oSqlCommand = new SqlCommand("spEmplyAdd", oSqlConnection);
        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {

            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);
            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]); ;

            TextBox txtEdtVCEMACRN = (TextBox)e.Item.FindControl("txtEdtVCEMACRN");
            oSqlCommand.Parameters.Add("@pVCEMACRN", SqlDbType.VarChar).Value = txtEdtVCEMACRN.Text;

            TextBox txtEdtVCEMNAME = (TextBox)e.Item.FindControl("txtEdtVCEMNAME");
            oSqlCommand.Parameters.Add("@pVCEMNAME", SqlDbType.VarChar).Value = txtEdtVCEMNAME.Text;

            TextBox txtEdtVCEMFNAM = (TextBox)e.Item.FindControl("txtEdtVCEMFNAM");
            oSqlCommand.Parameters.Add("@pVCEMFNAM", SqlDbType.VarChar).Value = txtEdtVCEMFNAM.Text;

            RadComboBox cboEdtVCDPDESC = (RadComboBox)e.Item.FindControl("cboEdtVCDPDESC");
            oSqlCommand.Parameters.Add("@pINDPCODE", SqlDbType.Int).Value = cboEdtVCDPDESC.SelectedValue;

            TextBox txtEdtMNEMSALR = (TextBox)e.Item.FindControl("txtEdtMNEMSALR");
            oSqlCommand.Parameters.Add("@pMNEMSALR", SqlDbType.VarChar).Value = txtEdtMNEMSALR.Text;

            RadDatePicker rdpEdtDTEMJOIN = (RadDatePicker)e.Item.FindControl("rdpEdtDTEMJOIN");
            oSqlCommand.Parameters.Add("@pDTEMJOIN", SqlDbType.DateTime).Value = rdpEdtDTEMJOIN.DbSelectedDate;

            TextBox txtEdtDTEMSIIN = (TextBox)e.Item.FindControl("txtEdtDTEMSIIN");
            oSqlCommand.Parameters.Add("@pDTEMSIIN", SqlDbType.VarChar).Value = txtEdtDTEMSIIN.Text;

            TextBox txtEdtDTEMSIOF = (TextBox)e.Item.FindControl("txtEdtDTEMSIOF");
            oSqlCommand.Parameters.Add("@pDTEMSIOF", SqlDbType.VarChar).Value = txtEdtDTEMSIOF.Text;

            TextBox txtEdtINEMVRSN = (TextBox)e.Item.FindControl("txtEdtINEMVRSN");
            oSqlCommand.Parameters.Add("@pINEMVRSN", SqlDbType.Int).Value = 0;//txtEdtINDPVRSN.Text;

            RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
            oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = cboEdtINYSCODE.SelectedValue;

            oSqlCommand.Parameters.Add("@pINEMCODE", SqlDbType.Int).Direction = ParameterDirection.Output;
            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;

            oSqlCommand.Connection.Open();
            oSqlCommand.ExecuteNonQuery();

            oRadGrid.CurrentPageIndex = Convert.ToInt32(Session["CurrentPageIndex"]);
            oRadGrid.Rebind();

            strDivMessage = "Employee Code (" + oSqlCommand.Parameters["@pINEMCODE"].Value.ToString() + ") along with Name (" + txtEdtVCEMNAME.Text + ") has been added successfully!";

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
        SqlCommand oSqlCommand = new SqlCommand("spEmplyEdit", oSqlConnection);
        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {
            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);
            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]); ;

            TextBox txtEdtINEMCODE = (TextBox)e.Item.FindControl("txtEdtINEMCODE");
            oSqlCommand.Parameters.Add("@pINEMCODE", SqlDbType.Int).Value = txtEdtINEMCODE.Text;


            TextBox txtEdtVCEMACRN = (TextBox)e.Item.FindControl("txtEdtVCEMACRN");
            oSqlCommand.Parameters.Add("@pVCEMACRN", SqlDbType.VarChar).Value = txtEdtVCEMACRN.Text;

            TextBox txtEdtVCEMNAME = (TextBox)e.Item.FindControl("txtEdtVCEMNAME");
            oSqlCommand.Parameters.Add("@pVCEMNAME", SqlDbType.VarChar).Value = txtEdtVCEMNAME.Text;

            TextBox txtEdtVCEMFNAM = (TextBox)e.Item.FindControl("txtEdtVCEMFNAM");
            oSqlCommand.Parameters.Add("@pVCEMFNAM", SqlDbType.VarChar).Value = txtEdtVCEMFNAM.Text;

            RadComboBox cboEdtVCDPDESC = (RadComboBox)e.Item.FindControl("cboEdtVCDPDESC");
            oSqlCommand.Parameters.Add("@pINDPCODE", SqlDbType.Int).Value = cboEdtVCDPDESC.SelectedValue;

            TextBox txtEdtMNEMSALR = (TextBox)e.Item.FindControl("txtEdtMNEMSALR");
            oSqlCommand.Parameters.Add("@pMNEMSALR", SqlDbType.VarChar).Value = txtEdtMNEMSALR.Text;

            RadDatePicker rdpEdtDTEMJOIN = (RadDatePicker)e.Item.FindControl("rdpEdtDTEMJOIN");
            oSqlCommand.Parameters.Add("@pDTEMJOIN", SqlDbType.DateTime).Value = rdpEdtDTEMJOIN.DbSelectedDate;

            TextBox txtEdtDTEMSIIN = (TextBox)e.Item.FindControl("txtEdtDTEMSIIN");
            oSqlCommand.Parameters.Add("@pDTEMSIIN", SqlDbType.VarChar).Value = txtEdtDTEMSIIN.Text;

            TextBox txtEdtDTEMSIOF = (TextBox)e.Item.FindControl("txtEdtDTEMSIOF");
            oSqlCommand.Parameters.Add("@pDTEMSIOF", SqlDbType.VarChar).Value = txtEdtDTEMSIOF.Text;

            TextBox txtEdtINEMVRSN = (TextBox)e.Item.FindControl("txtEdtINEMVRSN");
            oSqlCommand.Parameters.Add("@pINEMVRSN", SqlDbType.Int).Value = txtEdtINEMVRSN.Text;

            RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
            oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = cboEdtINYSCODE.SelectedValue;

            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;


            oSqlCommand.Connection.Open();
            oSqlCommand.ExecuteNonQuery();

            strDivMessage = "Employee Code (" + oSqlCommand.Parameters["@pINEMCODE"].Value.ToString() + ") along with Name (" + txtEdtVCEMNAME.Text + ") has been updated successfully!";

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
        SqlCommand oSqlCommand = new SqlCommand("spDepttDelete", oSqlConnection);
        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {

            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);
            oSqlCommand.Parameters.Add("@pINDPCODE", SqlDbType.Int).Value = e.Item.OwnerTableView.DataKeyValues[e.Item.ItemIndex]["INDPCODE"];
            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
            oSqlCommand.Parameters.Add("@pINDPVRSN", SqlDbType.Int).Value = e.Item.OwnerTableView.DataKeyValues[e.Item.ItemIndex]["INDPVRSN"];
            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;


            oSqlCommand.Connection.Open();
            oSqlCommand.ExecuteNonQuery();

            strDivMessage = "Department Code (" + oSqlCommand.Parameters["@pINDPCODE"].Value.ToString() + ") along with Name (" + strDepartmentName + ") has been deleted successfully!";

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
            strDepartmentName = ((GridDataItem)e.Item)["Department"].Text;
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

    protected DataTable departmentCombo()
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oTransSqlCommand = new SqlCommand("spDepttCombo", oSqlConnection);

        oTransSqlCommand.CommandType = CommandType.StoredProcedure;
        oTransSqlCommand.Connection.Open();

        oTransSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
        oTransSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;

        SqlDataAdapter oSqlDataAdapter = new SqlDataAdapter(oTransSqlCommand);

        DataTable oDataTable = new DataTable();
        oSqlDataAdapter.Fill(oDataTable);

        oTransSqlCommand.Connection.Close();
        oTransSqlCommand.Connection.Dispose();

        return oDataTable;
    }
    protected DataTable statusCombo()
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oAcchdSqlCommand = new SqlCommand("spYsttsCombo", oSqlConnection);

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