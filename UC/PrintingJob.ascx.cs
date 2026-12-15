using System;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Configuration;
using OFHMS.Classes;
using System.Web.UI.WebControls;
using MyEnums;


public partial class UC_PrintingJob : System.Web.UI.UserControl
{

    #region Page Variables
    // Variables for RadComoBox Selected Value
    protected string strStatus;
    protected string strVendorCode;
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
            if (AuthenticateUser(Convert.ToInt32(Session["@pINUSCODE"]), Convert.ToInt32(Session["@pINAMCODE"]), Objects.DEPTT, Operations.VIEW) == ErrCode.INSUFFICINT_PRIVILGES)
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
        SqlCommand oSqlCommand = new SqlCommand("spPrjobGrid", oSqlConnection);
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
            strStatus = ((GridDataItem)e.Item)["Status"].Text;
            strVendorCode = ((GridDataItem)e.Item)["INVNCODE"].Text;

        }

        // Initialize RadComboBox alongwith selected value
        if ((e.Item is GridEditFormItem) && (e.Item.IsInEditMode))
        {
            GridEditFormItem oGridEditFormItem = (GridEditFormItem)e.Item;

            #region Combos initialization
            RadComboBox cboEdtINYSCODE = (RadComboBox)oGridEditFormItem.FindControl("cboEdtINYSCODE");
            cboEdtINYSCODE.DataSource = statusCombo();
            cboEdtINYSCODE.DataValueField = "INYSCODE";
            cboEdtINYSCODE.DataTextField = "VCYSDESC";
            cboEdtINYSCODE.SelectedValue = strStatus;
            cboEdtINYSCODE.DataBind();

            RadComboBox cboEdtVCVNNAME = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCVNNAME");
            cboEdtVCVNNAME.DataSource = vendorCombo();
            cboEdtVCVNNAME.DataValueField = "INVNCODE";
            cboEdtVCVNNAME.DataTextField = "VCVNNAME";
            cboEdtINYSCODE.SelectedValue = strVendorCode;
            // in case update mode
            if (isInsertClicked == false) { cboEdtVCVNNAME.SelectedValue = strVendorCode; }
            cboEdtVCVNNAME.DataBind();

            // in case insert mode
            if (isInsertClicked == true) { cboEdtVCVNNAME.Items.Insert(0, new RadComboBoxItem("None", "0")); }
            #endregion

            cboEdtVCVNNAME.Focus();

        }
    }

    protected void oRadGrid_InsertCommand(object source, GridCommandEventArgs e)
    {
        //ramUC.Alert("Insert triggerred");
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oSqlCommand = new SqlCommand("spPrjobAdd", oSqlConnection);
        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {

            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);

            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]); ;

            TextBox txtEdtVCPJDESC = (TextBox)e.Item.FindControl("txtEdtVCPJDESC");
            oSqlCommand.Parameters.Add("@pVCPJDESC", SqlDbType.VarChar).Value = txtEdtVCPJDESC.Text;

            TextBox txtEdtVCPJTYPE = (TextBox)e.Item.FindControl("txtEdtVCPJTYPE");
            oSqlCommand.Parameters.Add("@pVCPJTYPE", SqlDbType.VarChar).Value = txtEdtVCPJTYPE.Text;

            RadComboBox cboEdtVCVNNAME = (RadComboBox)e.Item.FindControl("cboEdtVCVNNAME");
            oSqlCommand.Parameters.Add("@pINVNCODE", SqlDbType.Int).Value = cboEdtVCVNNAME.SelectedValue;

            TextBox txtEdtVCPJCOMP = (TextBox)e.Item.FindControl("txtEdtVCPJCOMP");
            oSqlCommand.Parameters.Add("@pVCPJCOMP", SqlDbType.VarChar).Value = txtEdtVCPJCOMP.Text;

            TextBox txtEdtVCPJBORD = (TextBox)e.Item.FindControl("txtEdtVCPJBORD");
            oSqlCommand.Parameters.Add("@pVCPJBORD", SqlDbType.VarChar).Value = txtEdtVCPJBORD.Text;

            TextBox txtEdtVCPJPSIZ = (TextBox)e.Item.FindControl("txtEdtVCPJPSIZ");
            oSqlCommand.Parameters.Add("@pVCPJPSIZ", SqlDbType.VarChar).Value = txtEdtVCPJPSIZ.Text;

            TextBox txtEdtVCPJCSIZ = (TextBox)e.Item.FindControl("txtEdtVCPJCSIZ");
            oSqlCommand.Parameters.Add("@pVCPJCSIZ", SqlDbType.VarChar).Value = txtEdtVCPJCSIZ.Text;

            TextBox txtEdtINPJPRUP = (TextBox)e.Item.FindControl("txtEdtINPJPRUP");
            oSqlCommand.Parameters.Add("@pINPJPRUP", SqlDbType.VarChar).Value = txtEdtINPJPRUP.Text;

            TextBox txtEdtVCPJSSIZ = (TextBox)e.Item.FindControl("txtEdtVCPJSSIZ");
            oSqlCommand.Parameters.Add("@pVCPJSSIZ", SqlDbType.VarChar).Value = txtEdtVCPJSSIZ.Text;

            TextBox txtEdtINPJCOLR = (TextBox)e.Item.FindControl("txtEdtINPJCOLR");
            oSqlCommand.Parameters.Add("@pINPJCOLR", SqlDbType.VarChar).Value = txtEdtINPJCOLR.Text;

            TextBox txtEdtINPJSIDE = (TextBox)e.Item.FindControl("txtEdtINPJSIDE");
            oSqlCommand.Parameters.Add("@pINPJSIDE", SqlDbType.VarChar).Value = txtEdtINPJSIDE.Text;

            TextBox txtEdtMNPJRATE = (TextBox)e.Item.FindControl("txtEdtMNPJRATE");
            oSqlCommand.Parameters.Add("@pMNPJRATE", SqlDbType.VarChar).Value = txtEdtMNPJRATE.Text;


            RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
            oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = cboEdtINYSCODE.SelectedValue;

            TextBox txtEdtINPJVRSN = (TextBox)e.Item.FindControl("txtEdtINPJVRSN");
            oSqlCommand.Parameters.Add("@pINPJVRSN", SqlDbType.Int).Value = 0;//txtEdtINDPVRSN.Text;

            oSqlCommand.Parameters.Add("@pINPJCODE", SqlDbType.Int).Direction = ParameterDirection.Output;
            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;

            oSqlCommand.Connection.Open();
            oSqlCommand.ExecuteNonQuery();

            oRadGrid.CurrentPageIndex = Convert.ToInt32(Session["CurrentPageIndex"]);
            oRadGrid.Rebind();

            strDivMessage = "Printing Job Code (" + oSqlCommand.Parameters["@pINPJCODE"].Value.ToString() + ") along with Name (" + txtEdtVCPJDESC.Text + ") has been added successfully!";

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
        SqlCommand oSqlCommand = new SqlCommand("spPrjobEdit", oSqlConnection);
        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {
            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);

            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]); ;

            TextBox txtEdtINPJCODE = (TextBox)e.Item.FindControl("txtEdtINPJCODE");
            oSqlCommand.Parameters.Add("@pINPJCODE", SqlDbType.Int).Value = txtEdtINPJCODE.Text;

            TextBox txtEdtVCPJDESC = (TextBox)e.Item.FindControl("txtEdtVCPJDESC");
            oSqlCommand.Parameters.Add("@pVCPJDESC", SqlDbType.VarChar).Value = txtEdtVCPJDESC.Text;

            TextBox txtEdtVCPJTYPE = (TextBox)e.Item.FindControl("txtEdtVCPJTYPE");
            oSqlCommand.Parameters.Add("@pVCPJTYPE", SqlDbType.VarChar).Value = txtEdtVCPJTYPE.Text;

            RadComboBox cboEdtVCVNNAME = (RadComboBox)e.Item.FindControl("cboEdtVCVNNAME");
            oSqlCommand.Parameters.Add("@pINVNCODE", SqlDbType.Int).Value = cboEdtVCVNNAME.SelectedValue;

            TextBox txtEdtVCPJCOMP = (TextBox)e.Item.FindControl("txtEdtVCPJCOMP");
            oSqlCommand.Parameters.Add("@pVCPJCOMP", SqlDbType.VarChar).Value = txtEdtVCPJCOMP.Text;

            TextBox txtEdtVCPJBORD = (TextBox)e.Item.FindControl("txtEdtVCPJBORD");
            oSqlCommand.Parameters.Add("@pVCPJBORD", SqlDbType.VarChar).Value = txtEdtVCPJBORD.Text;

            TextBox txtEdtVCPJPSIZ = (TextBox)e.Item.FindControl("txtEdtVCPJPSIZ");
            oSqlCommand.Parameters.Add("@pVCPJPSIZ", SqlDbType.VarChar).Value = txtEdtVCPJPSIZ.Text;

            TextBox txtEdtVCPJCSIZ = (TextBox)e.Item.FindControl("txtEdtVCPJCSIZ");
            oSqlCommand.Parameters.Add("@pVCPJCSIZ", SqlDbType.VarChar).Value = txtEdtVCPJCSIZ.Text;

            TextBox txtEdtINPJPRUP = (TextBox)e.Item.FindControl("txtEdtINPJPRUP");
            oSqlCommand.Parameters.Add("@pINPJPRUP", SqlDbType.VarChar).Value = txtEdtINPJPRUP.Text;

            TextBox txtEdtVCPJSSIZ = (TextBox)e.Item.FindControl("txtEdtVCPJSSIZ");
            oSqlCommand.Parameters.Add("@pVCPJSSIZ", SqlDbType.VarChar).Value = txtEdtVCPJSSIZ.Text;

            TextBox txtEdtINPJCOLR = (TextBox)e.Item.FindControl("txtEdtINPJCOLR");
            oSqlCommand.Parameters.Add("@pINPJCOLR", SqlDbType.VarChar).Value = txtEdtINPJCOLR.Text;

            TextBox txtEdtINPJSIDE = (TextBox)e.Item.FindControl("txtEdtINPJSIDE");
            oSqlCommand.Parameters.Add("@pINPJSIDE", SqlDbType.VarChar).Value = txtEdtINPJSIDE.Text;

            TextBox txtEdtMNPJRATE = (TextBox)e.Item.FindControl("txtEdtMNPJRATE");
            oSqlCommand.Parameters.Add("@pMNPJRATE", SqlDbType.VarChar).Value = txtEdtMNPJRATE.Text;


            RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
            oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = cboEdtINYSCODE.SelectedValue;

            TextBox txtEdtINPJVRSN = (TextBox)e.Item.FindControl("txtEdtINPJVRSN");
            oSqlCommand.Parameters.Add("@pINPJVRSN", SqlDbType.Int).Value = txtEdtINPJVRSN.Text;

            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;

            oSqlCommand.Connection.Open();
            oSqlCommand.ExecuteNonQuery();

            strDivMessage = "Printing Job Code (" + txtEdtINPJCODE.Text + ") along with Name (" + txtEdtVCPJDESC.Text + ") has been updated successfully!";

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

    protected DataTable vendorCombo()
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oSpjnlSqlCommand = new SqlCommand("spVendorRecCombo", oSqlConnection);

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