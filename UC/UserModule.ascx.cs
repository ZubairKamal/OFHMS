using System;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Configuration;
using OFHMS.Classes;
using System.Web.UI.WebControls;
using MyEnums;
using System.Collections.Generic;
using System.Text;

public partial class UC_UserModule : System.Web.UI.UserControl
{

    #region Page Variables
    // Variables for RadComoBox Selected Value
    protected string strStatus;
    protected string strService;
    protected bool isError = false;
    protected bool isInsertClicked = false;


    // Div Message String & Others
    protected string strUserName;
    protected string strDivMessage;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        divMsg.Visible = false;

        //if (this.ViewState["IsPostBack"] == null)
        //{
        //    this.ViewState["IsPostBack"] = true;
        //    Session["@pINAMCODE"] = 10;
        //    Session["@pINUSCODE"] = 10;
        //}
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
            if (AuthenticateUser(Convert.ToInt32(Session["@pINUSCODE"]), Convert.ToInt32(Session["@pINAMCODE"]), Objects.ACCHD, Operations.VIEW) == ErrCode.INSUFFICINT_PRIVILGES)
            {
                return;
            }

            bindGrid();


        }

        Label lblService = (Label)this.Parent.FindControl("lblService");
        lblService.Text = Session["@pVCAMDESC"].ToString();

        Label lblUser = (Label)this.Parent.FindControl("lblUser");
        lblUser.Text = Session["@pVCUSNAME"].ToString();

        //oRadGrid.InsertCommand += new GridCommandEventHandler(oRadGrid_InsertCommand);



    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        string radalertscript = "<script language='javascript'>function f(){radalert('Welcome to RadWindow for <strong>ASP.NET AJAX</strong>!', 330, 210); Sys.Application.remove_load(f);}; Sys.Application.add_load(f);</script>";
        Page.ClientScript.RegisterStartupScript(this.GetType(), "radalert", radalertscript);
    }  


    private static void ShowCheckedItems(RadListBox listBox, Literal label)
    {
        StringBuilder sb = new StringBuilder();
        IList<RadListBoxItem> collection = listBox.CheckedItems;
        foreach (RadListBoxItem item in collection)
        {
            sb.Append(item.Value + "<br />");
        }

        label.Text = sb.ToString();

    }


    protected void bindGrid()
    {
        try
        {

            oRadGrid.Rebind();
        }

        catch (Exception ex)
        {
            Common.setMessage(divMsg, ex.Message, true);
        }

    }

    protected DataSet Grid()
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oSqlCommand = new SqlCommand("spUsersGrid", oSqlConnection);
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
            oDataSet.Dispose();
        }

        return oDataSet;
    }

    protected void oRadGrid_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
    {
        /// <summary>
        /// Checks User's Privileges
        /// </summary>
        if (AuthenticateUser(Convert.ToInt32(Session["@pINUSCODE"]), Convert.ToInt32(Session["@pINAMCODE"]), Objects.ACCHD, Operations.VIEW) == ErrCode.INSUFFICINT_PRIVILGES)
        {
            return;
        }

        try
        {
            oRadGrid.DataSource = Grid();

        }
        catch (Exception ex)
        {
            Common.setMessage(divMsg, ex.Message, true);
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
            strStatus = ((GridDataItem)e.Item)["YSCODE"].Text;
            strService = ((GridDataItem)e.Item)["AMCODE"].Text;
        }

        #region Combos initialization

        // Initialize RadComboBox alongwith selected value
        if ((e.Item is GridEditFormItem) && (e.Item.IsInEditMode))
        {
            GridEditFormItem oGridEditFormItem = (GridEditFormItem)e.Item;

            RadComboBox cboEdtVCAMDESC = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCAMDESC");
            cboEdtVCAMDESC.DataSource = serviceTypeCombo();
            cboEdtVCAMDESC.DataValueField = "INAMCODE";
            cboEdtVCAMDESC.DataTextField = "VCAMDESC";
            // in case update mode
            if (isInsertClicked == false) { cboEdtVCAMDESC.SelectedValue = strService; }
            cboEdtVCAMDESC.DataBind();
            //// in case insert mode
            //if (isInsertClicked == true) { cboEdtVCAMDESC.Items.Insert(0, new RadComboBoxItem("None", "0")); }

            RadComboBox cboEdtINYSCODE = (RadComboBox)oGridEditFormItem.FindControl("cboEdtINYSCODE");
            cboEdtINYSCODE.DataSource = statusCombo();
            cboEdtINYSCODE.DataValueField = "INYSCODE";
            cboEdtINYSCODE.DataTextField = "VCYSDESC";
            cboEdtINYSCODE.SelectedValue = strStatus;
            cboEdtINYSCODE.DataBind();

        #endregion
        }
    }

    protected void oRadGrid_InsertCommand(object source, GridCommandEventArgs e)
    {
        //ramUC.Alert("Insert triggerred");
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oSqlCommand = new SqlCommand("spUsersAdd", oSqlConnection);
        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {

            oSqlCommand.Parameters.Add("@pINUSLOGN", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);

            TextBox txtEdtVCUSIDNT = (TextBox)e.Item.FindControl("txtEdtVCUSIDNT");
            oSqlCommand.Parameters.Add("@pVCUSIDNT", SqlDbType.VarChar).Value = txtEdtVCUSIDNT.Text;

            TextBox txtEdtVCUSNAME = (TextBox)e.Item.FindControl("txtEdtVCUSNAME");
            oSqlCommand.Parameters.Add("@pVCUSNAME", SqlDbType.VarChar).Value = txtEdtVCUSNAME.Text;

            TextBox txtEdtVCUSPSWD = (TextBox)e.Item.FindControl("txtEdtVCUSPSWD");
            oSqlCommand.Parameters.Add("@pVCUSPSWD", SqlDbType.VarChar).Value = txtEdtVCUSPSWD.Text;

            //TextBox txtEdtINUTCODE = (TextBox)e.Item.FindControl("txtEdtINUTCODE");
            oSqlCommand.Parameters.Add("@pINUTCODE", SqlDbType.Int).Value = 0;

            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]); ;

            //TextBox txtEdtINDPCODE = (TextBox)e.Item.FindControl("txtEdtINDPCODE");
            oSqlCommand.Parameters.Add("@pINDPCODE", SqlDbType.Int).Value = 0;

            //TextBox txtEdtINOBCODE = (TextBox)e.Item.FindControl("txtEdtINOBCODE");
            oSqlCommand.Parameters.Add("@pINOBCODE", SqlDbType.Int).Value = 0;

            RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
            oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = cboEdtINYSCODE.SelectedValue;

            TextBox txtEdtINUSVRSN = (TextBox)e.Item.FindControl("txtEdtINUSVRSN");
            oSqlCommand.Parameters.Add("@pINUSVRSN", SqlDbType.Int).Value = 0;

            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Direction = ParameterDirection.Output;
            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;


            oSqlCommand.Connection.Open();
            oSqlCommand.ExecuteNonQuery();

            oSqlCommand.Connection.Close();
            oSqlCommand.Connection.Dispose();

            oRadGrid.CurrentPageIndex = Convert.ToInt32(Session["CurrentPageIndex"]);
            oRadGrid.Rebind();

            strDivMessage = "User Code (" + oSqlCommand.Parameters["@pINUSCODE"].Value.ToString() + ") along with Name ("
                                + txtEdtVCUSNAME.Text + ") has been added successfully!";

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
        SqlCommand oSqlCommand = new SqlCommand("spUsersEdit", oSqlConnection);
        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {
            oSqlCommand.Parameters.Add("@pINUSLOGN", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);

            TextBox txtEdtINUSCODE = (TextBox)e.Item.FindControl("txtEdtINUSCODE");
            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = txtEdtINUSCODE.Text;

            TextBox txtEdtVCUSIDNT = (TextBox)e.Item.FindControl("txtEdtVCUSIDNT");
            oSqlCommand.Parameters.Add("@pVCUSIDNT", SqlDbType.VarChar).Value = txtEdtVCUSIDNT.Text;

            TextBox txtEdtVCUSNAME = (TextBox)e.Item.FindControl("txtEdtVCUSNAME");
            oSqlCommand.Parameters.Add("@pVCUSNAME", SqlDbType.VarChar).Value = txtEdtVCUSNAME.Text;

            TextBox txtEdtVCUSPSWD = (TextBox)e.Item.FindControl("txtEdtVCUSPSWD");
            oSqlCommand.Parameters.Add("@pVCUSPSWD", SqlDbType.VarChar).Value = txtEdtVCUSPSWD.Text;

            //TextBox txtEdtINUTCODE = (TextBox)e.Item.FindControl("txtEdtINUTCODE");
            oSqlCommand.Parameters.Add("@pINUTCODE", SqlDbType.Int).Value = 0;

            RadComboBox cboEdtVCAMDESC = (RadComboBox)e.Item.FindControl("cboEdtVCAMDESC");
            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = cboEdtVCAMDESC.SelectedValue;

            oSqlCommand.Parameters.Add("@pINAMLOGN", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);

            //TextBox txtEdtINDPCODE = (TextBox)e.Item.FindControl("txtEdtINDPCODE");
            oSqlCommand.Parameters.Add("@pINDPCODE", SqlDbType.Int).Value = 0;

            //TextBox txtEdtINOBCODE = (TextBox)e.Item.FindControl("txtEdtINOBCODE");
            oSqlCommand.Parameters.Add("@pINOBCODE", SqlDbType.Int).Value = 0;

            RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
            oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = cboEdtINYSCODE.SelectedValue;

            TextBox txtEdtINUSVRSN = (TextBox)e.Item.FindControl("txtEdtINUSVRSN");
            oSqlCommand.Parameters.Add("@pINUSVRSN", SqlDbType.Int).Value = txtEdtINUSVRSN.Text;

            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;



            oSqlCommand.Connection.Open();
            oSqlCommand.ExecuteNonQuery();

            strDivMessage = "User Code (" + oSqlCommand.Parameters["@pINUSCODE"].Value.ToString() + ") along with Name (" + txtEdtVCUSNAME.Text + ") has been updated successfully!";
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
        SqlCommand oSqlCommand = new SqlCommand("spUsersDelete", oSqlConnection);
        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {

            oSqlCommand.Parameters.Add("@pINUSLOGN", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);
            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = e.Item.OwnerTableView.DataKeyValues[e.Item.ItemIndex]["INUSCODE"];
            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
            oSqlCommand.Parameters.Add("@pINUSVRSN", SqlDbType.Int).Value = e.Item.OwnerTableView.DataKeyValues[e.Item.ItemIndex]["INUSVRSN"];
            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;


            oSqlCommand.Connection.Open();
            oSqlCommand.ExecuteNonQuery();

            strDivMessage = "User Code (" + oSqlCommand.Parameters["@pINUSCODE"].Value.ToString() + ") along with Name (" + strUserName + ") has been deleted successfully!";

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
            strUserName = ((GridDataItem)e.Item)["Name"].Text;
        }

        //if (e.CommandName == RadGrid.EditCommandName)
        //{
        //    //ramUC.Alert(e.Item.Controls.ToString());
        //    //RequiredFieldValidator orfvtxtEdtMNTRAMNT = (RequiredFieldValidator)e.Item.FindControl("rfvtxtEdtMNTRAMNT");
        //    TextBox txtEdtMNTRAMNT = (TextBox)e.Item.OwnerTableView.FindControl("txtEdtMNTRAMNT"); //FindControl("txtEdtMNTRAMNT");
        //    //txtEdtMNTRAMNT.Enabled = false;

        //}

        //if (e.CommandName == RadGrid.InitInsertCommandName || e.CommandName == RadGrid.UpdateCommandName)
        //{
        //    Session["CurrectPageIndex"] = oRadGrid.CurrentPageIndex;
        //}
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

    protected DataTable serviceTypeCombo()
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oLoginSqlCommand = new SqlCommand("spAcmstCombo", oSqlConnection);

        oLoginSqlCommand.CommandType = CommandType.StoredProcedure;
        oLoginSqlCommand.Connection.Open();

        oLoginSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;

        SqlDataAdapter oSqlDataAdapter = new SqlDataAdapter(oLoginSqlCommand);
        DataTable oDataTable = new DataTable();
        oSqlDataAdapter.Fill(oDataTable);

        oLoginSqlCommand.Connection.Close();
        oLoginSqlCommand.Connection.Dispose();

        return oDataTable;

    }

}


