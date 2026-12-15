using System;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Configuration;
using OFHMS.Classes;
using System.Web.UI.WebControls;
using MyEnums;

public partial class UC_Users : System.Web.UI.UserControl
{
    #region Page Variables
    // Variables for RadComoBox Selected Value
    protected string strStatus;
    protected string strService; // For Update Record
    protected bool isError = false;
    protected bool isInsertClicked = false;
    int intUserCode = 0;
    int intAccountMasterCode = 0;



    // Div Message String & Others
    protected string strDivMessage;
    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        this.Page.LoadComplete += new EventHandler(redirect);

        divMsg.Visible = false;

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
            if (AuthenticateUser(Convert.ToInt32(Session["@pINUSCODE"]), Convert.ToInt32(Session["@pINAMCODE"]), 
                Objects.USERS, Operations.VIEW) == ErrCode.INSUFFICINT_PRIVILGES)
            {
                return;
            }

            rdpFrom.SelectedDate = System.DateTime.Now.AddDays(-91);
            rdpTo.SelectedDate = System.DateTime.Now.AddDays(1);

            bindGrid();

            this.ViewState["IsPostBack"] = true;


        }

        Label lblService = (Label)this.Parent.FindControl("lblService");
        lblService.Text = Session["@pVCAMDESC"].ToString();

        Label lblUser = (Label)this.Parent.FindControl("lblUser");
        lblUser.Text = Session["@pVCUSNAME"].ToString();

        //oRadGrid.InsertCommand += new GridCommandEventHandler(oRadGrid_InsertCommand);



    }

    protected void bindGrid()
    {
        oRadGrid.Rebind();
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

    protected DataSet detailGrid(int usCode)
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oSqlCommand = new SqlCommand("spUsprvGrid", oSqlConnection);
        SqlDataAdapter oSqlDataAdapter = new SqlDataAdapter();
        DataSet oDataSet = new DataSet();

        oSqlCommand.CommandType = CommandType.StoredProcedure;

        rdpFrom.SelectedDate = System.DateTime.Now.AddDays(-500);
        rdpTo.SelectedDate = System.DateTime.Now.AddDays(100);

        try
        {
            //oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = usCode;
            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            oSqlCommand.Connection.Open();

            oSqlDataAdapter.SelectCommand = oSqlCommand;
            oSqlDataAdapter.Fill(oDataSet);

        }

        catch (Exception ex)
        {
            Common.setMessage(divMsg, ex.Message, true);
            throw ex;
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

    protected void oRadGrid_DetailTableDataBind(object source, GridDetailTableDataBindEventArgs e)
    {
        GridDataItem parentItem = e.DetailTableView.ParentItem as GridDataItem;
        if (parentItem.Edit)
        {
            return;
        }

        //GridDataItem dataItem = (GridDataItem)e.DetailTableView.ParentItem;
        int ParentID = Convert.ToInt32(parentItem.GetDataKeyValue("INUSCODE"));

        if (e.DetailTableView.Name == "OrderDetail") // to be changed when gridtable name is changed
        {
            try
            {
                e.DetailTableView.DataSource = detailGrid(ParentID);
            }
            catch (Exception ex)
            {
                Common.setMessage(divMsg, ex.Message, true);
            }

        }
    }

    protected void oRadGrid_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
    {
        /// <summary>
        /// Checks User's Privileges
        /// </summary>
        if (AuthenticateUser(Convert.ToInt32(Session["@pINUSCODE"]), Convert.ToInt32(Session["@pINAMCODE"]), Objects.USERS, Operations.VIEW) == ErrCode.INSUFFICINT_PRIVILGES)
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

        // Get RadGrid GridBoundColumn for setting values in edited fields (initial values to comobo before update)
        if (e.Item is GridDataItem && e.Item.OwnerTableView.Name == "Order") //set order level combos
        {
            strService = ((GridDataItem)e.Item)["AMCODE"].Text;
        }

        // Initialize RadComboBox alongwith selected value //myInt = (<condition> ? <true value> : <false value>)
        //if ((e.Item is GridEditFormItem) && (e.Item.IsInEditMode))

        if (e.Item is GridEditFormInsertItem && e.Item.IsInEditMode && e.Item.OwnerTableView.Name == "OrderDetail") //access insert form of DetailTable
        {
            RadComboBox cboEdtVCOBDESC = (RadComboBox)e.Item.FindControl("cboEdtVCOBDESC");
            cboEdtVCOBDESC.DataSource = objectCombo(); // for new combo method name, selected value variable name to be changed
            cboEdtVCOBDESC.DataValueField = "INOBCODE";
            cboEdtVCOBDESC.DataTextField = "VCOBDESC";

            //// in case update mode
            //if (isInsertClicked == false) { cboEdtVCITNAME.SelectedValue = strVoucherTypeCode; }
            ////cboEdtVCVTDESC.SelectedValue = (isInsertClicked == false) ? strVoucherTypeCode : "0";

            cboEdtVCOBDESC.DataBind();  // if this method isn't invoked then the data in the combo won't be initialized

            //// in case insert mode
            //if (isInsertClicked == true) { cboEdtVCOBDESC.Items.Insert(0, new RadComboBoxItem("None", "0")); }

            RadComboBox cboEdtVCOPDESC = (RadComboBox)e.Item.FindControl("cboEdtVCOPDESC");
            cboEdtVCOPDESC.DataSource = privilegeCombo(); // for new combo method name, selected value variable name to be changed
            cboEdtVCOPDESC.DataValueField = "VCOPCODE";
            cboEdtVCOPDESC.DataTextField = "VCOPDESC";

            cboEdtVCOPDESC.DataBind();  // if this method isn't invoked then the data in the combo won't be initialized
        }

        else if (e.Item is GridEditFormItem && e.Item.IsInEditMode && e.Item.OwnerTableView.Name == "Order")
        {
            GridEditFormItem oGridEditFormItem = (GridEditFormItem)e.Item;

            #region Combos initialization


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

            #region validations before updating a record
            //if (isInsertClicked == false)
            //{
            //    cboEdtVCVTDESC.Enabled = false;
            //}
            #endregion

            #region validations before inserting a record
            //if (isInsertClicked == true)
            //{
            //    TextBox txtEdtMNTRAMNT = (TextBox)e.Item.FindControl("txtEdtMNTRAMNT");
            //    if (txtEdtMNTRAMNT.Text == "0" || txtEdtMNTRAMNT.Text == "")
            //    {
            //        txtEdtMNTRAMNT.Text = "";
            //        RequiredFieldValidator orfvtxtEdtMNTRAMNT = (RequiredFieldValidator)e.Item.FindControl("rfvtxtEdtMNTRAMNT");
            //        orfvtxtEdtMNTRAMNT.ErrorMessage = "The Amount must be greater then zero";
            //    }
            //}
            #endregion

        }
    }

    protected void oRadGrid_InsertCommand(object source, GridCommandEventArgs e)
    {
        // if insert button is clicked from Order Detail Form then terminate
        if (e.Item.OwnerTableView.Name == "OrderDetail")
        {
            return;
        }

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

            RadComboBox cboEdtVCAMDESC = (RadComboBox)e.Item.FindControl("cboEdtVCAMDESC");
            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = cboEdtVCAMDESC.SelectedValue;

            TextBox txtEdtVCUSPSWD = (TextBox)e.Item.FindControl("txtEdtVCUSPSWD");
            oSqlCommand.Parameters.Add("@pVCUSPSWD", SqlDbType.VarChar).Value = txtEdtVCUSPSWD.Text;

            RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
            oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = cboEdtINYSCODE.SelectedValue;

            oSqlCommand.Parameters.Add("@pINUSVRSN", SqlDbType.Int).Value = 0; // lblINSJVRSN.Text;
            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Direction = ParameterDirection.Output;
            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;


            oSqlCommand.Connection.Open();
            oSqlCommand.ExecuteNonQuery();

            oSqlCommand.Connection.Close();
            oSqlCommand.Connection.Dispose();

            oRadGrid.CurrentPageIndex = Convert.ToInt32(Session["CurrentPageIndex"]);

            oRadGrid.Rebind();


            if (Convert.ToInt32(oSqlCommand.Parameters["@pRetVal"].Value) == Convert.ToInt32(ErrCode.CONCURRENCY))
            {
                strDivMessage = "Another user has modified this record!";
                Common.setMessage(divMsg, strDivMessage, true);
                return;
            }
            /// FOLLOWING CODE TO BE DELETED

            else if (Convert.ToInt32(oSqlCommand.Parameters["@pRetVal"].Value) == Convert.ToInt32(ErrCode.INSUFFICIENT_FUND))
            {
                strDivMessage = "Insufficient Fund!";
                Common.setMessage(divMsg, strDivMessage, true);
                return;
            }
            else if (Convert.ToInt32(oSqlCommand.Parameters["@pRetVal"].Value) == Convert.ToInt32(ErrCode.USER_LOG_FAILURE))
            {
                strDivMessage = "User Log Failure!";
                Common.setMessage(divMsg, strDivMessage, true);
                return;
            }

            strDivMessage = "User Code (" + oSqlCommand.Parameters["@pINUSCODE"].Value.ToString() + ") has been added successfully!";
            Common.setMessage(divMsg, strDivMessage, false);
        }

        catch (Exception ex)
        {
            Common.setMessage(divMsg, ex.Message, true);
        }

        finally
        {
            oSqlConnection = null;
            oSqlCommand = null;
        }

    }

    protected void oRadGrid_UpdateCommand(object source, GridCommandEventArgs e)
    {
        // if update button is clicked from Order Detail Form then terminate
        if (e.Item.OwnerTableView.Name == "OrderDetail")
        {
            return;
        }

        //ramUC.Alert("Insert triggerred");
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

            RadComboBox cboEdtVCAMDESC = (RadComboBox)e.Item.FindControl("cboEdtVCAMDESC");
            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = cboEdtVCAMDESC.SelectedValue;

            oSqlCommand.Parameters.Add("@pINAMLOGN", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);

            TextBox txtEdtVCUSPSWD = (TextBox)e.Item.FindControl("txtEdtVCUSPSWD");
            oSqlCommand.Parameters.Add("@pVCUSPSWD", SqlDbType.VarChar).Value = txtEdtVCUSPSWD.Text;

            RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
            oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = cboEdtINYSCODE.SelectedValue;

            TextBox txtEdtINUSVRSN = (TextBox)e.Item.FindControl("txtEdtINUSVRSN");
            oSqlCommand.Parameters.Add("@pINUSVRSN", SqlDbType.Int).Value = txtEdtINUSVRSN.Text;

            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;


            oSqlCommand.Connection.Open();
            oSqlCommand.ExecuteNonQuery();

            oSqlCommand.Connection.Close();
            oSqlCommand.Connection.Dispose();

            oRadGrid.CurrentPageIndex = Convert.ToInt32(Session["CurrentPageIndex"]);

            oRadGrid.Rebind();


            if (Convert.ToInt32(oSqlCommand.Parameters["@pRetVal"].Value) == Convert.ToInt32(ErrCode.CONCURRENCY))
            {
                strDivMessage = "Another user has modified this record!";
                Common.setMessage(divMsg, strDivMessage, true);
                return;
            }
            /// FOLLOWING CODE TO BE DELETED

            else if (Convert.ToInt32(oSqlCommand.Parameters["@pRetVal"].Value) == Convert.ToInt32(ErrCode.INSUFFICIENT_FUND))
            {
                strDivMessage = "Insufficient Fund!";
                Common.setMessage(divMsg, strDivMessage, true);
                return;
            }
            else if (Convert.ToInt32(oSqlCommand.Parameters["@pRetVal"].Value) == Convert.ToInt32(ErrCode.USER_LOG_FAILURE))
            {
                strDivMessage = "User Log Failure!";
                Common.setMessage(divMsg, strDivMessage, true);
                return;
            }

            strDivMessage = "User Code (" + oSqlCommand.Parameters["@pINUSCODE"].Value.ToString() + ") has been updated successfully!";
            Common.setMessage(divMsg, strDivMessage, false);
        }

        catch (Exception ex)
        {
            Common.setMessage(divMsg, ex.Message, true);
        }

        finally
        {
            oSqlConnection = null;
            oSqlCommand = null;
        }

    }

    protected void oRadGrid_DeleteCommand(object source, GridCommandEventArgs e)
    {
        // if delete button is clicked from Order Detail Form then terminate
        if (e.Item.OwnerTableView.Name == "OrderDetail")
        {
            return;
        }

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

            strDivMessage = "User Code (" + oSqlCommand.Parameters["@pINUSCODE"].Value.ToString() + ") has been deleted successfully!";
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

    //protected void oRadGrid_ItemCommand(object source, GridCommandEventArgs e)
    //{
    //    GridDataItem oGridDataItem = (GridDataItem)e.Item;

    //    //ramUC.Alert("Print triggerred");
    //    string strINTRCODE = oGridDataItem["Code"].Text;
    //    string strVCVTDESC = oGridDataItem["VoucherTypeDesc"].Text;
    //    string strVCTRNMBR = oGridDataItem["ReferenceNo"].Text;
    //    string strBITRVNMB = oGridDataItem["VoucherNo"].Text;
    //    string strDTTRDATE = oGridDataItem["Date"].Text;
    //    string strVCACNAME = oGridDataItem["Account"].Text;
    //    string strVCDPDESC = oGridDataItem["Department"].Text;
    //    string strVCTRTITL = oGridDataItem["PaidReceived"].Text;
    //    string strVCTRDESC = oGridDataItem["Description"].Text;
    //    string strMNTRAMNT = oGridDataItem["Amount"].Text;
    //    string strVCCCDESC = oGridDataItem["CostCenter"].Text;
    //    string strVCTRMNTH = oGridDataItem["Month"].Text;

    //    string str = "";
    //    str = "PrintVoucher.aspx?lblBITRVNMB="
    //                        + strBITRVNMB
    //                        + "&lblVCVTDESC=" + strVCVTDESC
    //                        + "&lblVCTRNMBR=" + strVCTRNMBR
    //                        + "&lblDTTRDATE=" + strDTTRDATE
    //                        + "&lblVCACNAME=" + strVCACNAME
    //                        + "&lblVCDPDESC=" + strVCDPDESC
    //        //+ "&lblVCTRDESC=" + lblVCTRDESC.Text
    //                        + "&lblMNTRAMNT=" + strMNTRAMNT
    //                        + "&lblVCTRTITL=" + strVCTRTITL;

    //    Session["lblVCTRDESC"] = strVCTRDESC;

    //    str = str.Replace("'", "");

    //    string strMod = "window.open('" + str + "','Graph','height=500,width=700,top=250, left=150');";
    //    try
    //    {
    //        //RadWindow oRadWindow = new RadWindow();
    //        oRadWindow.ID = "printWindow";
    //        oRadWindow.NavigateUrl = "http://www.google.com";
    //        oRadWindow.VisibleOnPageLoad = true;
    //        oRadWindowManager.Windows.Add(oRadWindow);

    //        //Page.ClientScript.RegisterStartupScript(this.Page.GetType(), "", strMod, true);
    //        //Response.Redirect(str);
    //    }
    //    catch (Exception ex)
    //    {
    //    }

    //    //oTransDetailsView.Fields["lblINTRCODE"].ToString();
    //}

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

    protected void ibtnRefresh_Click(object sender, EventArgs e)
    {
        bindGrid();
    }

    protected void ibtnPrint_Click(object sender, EventArgs e)
    {
        try
        {
            int ID = 0;

            foreach (GridDataItem item in oRadGrid.MasterTableView.Items)
            {
                if (item.Selected == true)
                {
                    ID = Convert.ToInt32(item.GetDataKeyValue("INOQTODE"));
                    break;
                }
            }

            if (ID == 0)
            {
                Common.setMessage(divMsg, "Please select a record to print.", true);
            }
            else
            {
                ((_Default)this.Page.Page).ReportRecordID = ID;
                RedirectTo = Constants.UCNAME_INVOR;
            }
        }
        catch (Exception ex)
        {
            Common.setMessage(divMsg, ex.Message, true);
        }

    }

    protected void btnFilter_Click(object sender, EventArgs e)
    {
        divMsg.Visible = false;

        oRadGrid.AllowFilteringByColumn = !oRadGrid.AllowFilteringByColumn;

        oRadGrid.Rebind();

    }

    protected DataTable objectCombo()
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oInvtySqlCommand = new SqlCommand("spYobjtCombo", oSqlConnection);

        oInvtySqlCommand.CommandType = CommandType.StoredProcedure;
        oInvtySqlCommand.Connection.Open();

        oInvtySqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;

        SqlDataAdapter oSqlDataAdapter = new SqlDataAdapter(oInvtySqlCommand);

        DataTable oDataTable = new DataTable();
        oSqlDataAdapter.Fill(oDataTable);

        oInvtySqlCommand.Connection.Close();
        oInvtySqlCommand.Connection.Dispose();

        return oDataTable;
    }

    protected DataTable privilegeCombo()
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oInvtySqlCommand = new SqlCommand("spYoprnCombo", oSqlConnection);

        oInvtySqlCommand.CommandType = CommandType.StoredProcedure;
        oInvtySqlCommand.Connection.Open();

        oInvtySqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;

        SqlDataAdapter oSqlDataAdapter = new SqlDataAdapter(oInvtySqlCommand);

        DataTable oDataTable = new DataTable();
        oSqlDataAdapter.Fill(oDataTable);

        oInvtySqlCommand.Connection.Close();
        oInvtySqlCommand.Connection.Dispose();

        return oDataTable;
    }

    protected DataTable statusCombo()
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oTransSqlCommand = new SqlCommand("spYsttsCombo", oSqlConnection);

        oTransSqlCommand.CommandType = CommandType.StoredProcedure;
        oTransSqlCommand.Connection.Open();

        oTransSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;

        SqlDataAdapter oSqlDataAdapter = new SqlDataAdapter(oTransSqlCommand);

        DataTable oDataTable = new DataTable();
        oSqlDataAdapter.Fill(oDataTable);


        oTransSqlCommand.Connection.Close();
        oTransSqlCommand.Connection.Dispose();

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

    protected void oRadGrid_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridEditFormItem && e.Item.IsInEditMode)
        {
            ///////////////////////////////////
            //set focus to first ediatble field
            ///////////////////////////////////
            if (e.Item.OwnerTableView.Name == "OrderDetail")
            {
                RadComboBox cboEdtVCOBDESC = (RadComboBox)e.Item.FindControl("cboEdtVCOBDESC");
                cboEdtVCOBDESC.Focus();//
            }
            /////////////////////////////////////////////////
            //set focus to first ediatble field in order form
            /////////////////////////////////////////////////
            if (e.Item.OwnerTableView.Name == "Order")
            {
                //RadComboBox cboEdtVCVTDESC = (RadComboBox)e.Item.FindControl("cboEdtVCVTDESC");
                //cboEdtVCVTDESC.Focus();//
            }
        }
    }

    // triggers when any event clicked within Radgrid
    protected void oRadGrid_ItemCommand(object source, GridCommandEventArgs e)
    {

        if (e.CommandName == RadGrid.InitInsertCommandName)
        {
            isInsertClicked = true;
        }

        //if (e.CommandName == RadGrid.EditCommandName)
        //{
        //    //ramUC.Alert(e.Item.Controls.ToString());
        //    //RequiredFieldValidator orfvtxtEdtMNTRAMNT = (RequiredFieldValidator)e.Item.FindControl("rfvtxtEdtMNTRAMNT");
        //    TextBox txtEdtMNTRAMNT = (TextBox)e.Item.OwnerTableView.FindControl("txtEdtMNTRAMNT"); //FindControl("txtEdtMNTRAMNT");
        //    //txtEdtMNTRAMNT.Enabled = false;

        //}

        if (e.CommandName == RadGrid.InitInsertCommandName || e.CommandName == RadGrid.UpdateCommandName)
        {
            Session["CurrectPageIndex"] = oRadGrid.CurrentPageIndex;
        }

        //triggers when detail expand button is cliked, inventory sub items are displayed here
        if (e.CommandName == RadGrid.InitInsertCommandName && e.Item.OwnerTableView.Name == "OrderDetail")
        {
            //intUserCode = Convert.ToInt32(e.Item.OwnerTableView.DataKeyValues[e.Item.ItemIndex]["INUSCODE"]); // DataKeyNamesAccessing
            //intAccountMasterCode = Convert.ToInt32(e.Item.OwnerTableView.DataKeyValues[e.Item.ItemIndex]["INAMCODE"]); // DataKeyNamesAccessing
        }

        //////////////////////////////////////////////////////////////////////////////////////
        //triggers when detail expand button is cliked, inventory sub items are displayed here
        //////////////////////////////////////////////////////////////////////////////////////
        if (e.CommandName == RadGrid.DeleteCommandName && e.Item.OwnerTableView.Name == "OrderDetail")
        {
            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oSqlCommand = new SqlCommand("spUsprvDelete", oSqlConnection);
            oSqlCommand.CommandType = CommandType.StoredProcedure;

            try
            {

                oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);

                Label lblINUPCODE = (Label)e.Item.FindControl("lblINUPCODE");
                oSqlCommand.Parameters.Add("@pINUPCODE", SqlDbType.Int).Value = lblINUPCODE.Text;
                //oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);

                Label lblINUPVRSN = (Label)e.Item.FindControl("lblINUPVRSN");
                oSqlCommand.Parameters.Add("@pINUPVRSN", SqlDbType.Int).Value = lblINUPVRSN.Text;

                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;


                oSqlCommand.Connection.Open();
                oSqlCommand.ExecuteNonQuery();

                strDivMessage = "Item Code (" + lblINUPCODE.Text + ") has been deleted successfully!";

                //triggers Radgrid DetailTableDataBind event to refresh detail table
                oRadGrid.DetailTableDataBind += new GridDetailTableDataBindEventHandler(oRadGrid_DetailTableDataBind);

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



        ///////////////////////////////////////////////////////////////////////////////
        //triggers when detail add button is cliked, inventory sub items are added here
        ///////////////////////////////////////////////////////////////////////////////
        if (e.CommandName == RadGrid.PerformInsertCommandName && e.Item.OwnerTableView.Name == "OrderDetail")
        {
            // if any of the validators fails then return
            if (!Page.IsValid) return;

            GridDataItem parentItem = (GridDataItem)(e.Item.OwnerTableView.ParentItem);

            if (parentItem != null)
            {

                intUserCode = Convert.ToInt32(parentItem.OwnerTableView.DataKeyValues[parentItem.ItemIndex]["INUSCODE"]);
                intAccountMasterCode = Convert.ToInt32(parentItem.OwnerTableView.DataKeyValues[parentItem.ItemIndex]["INAMCODE"]);
            }

            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oSqlCommand = new SqlCommand("spUsprvAdd", oSqlConnection);
            oSqlCommand.CommandType = CommandType.StoredProcedure;

            try
            {

                oSqlCommand.Parameters.Add("@pINUSLOGN", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);
                oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = intUserCode;
                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = intAccountMasterCode;

                RadComboBox cboEdtVCOBDESC = (RadComboBox)e.Item.FindControl("cboEdtVCOBDESC");
                oSqlCommand.Parameters.Add("@pINOBCODE", SqlDbType.Int).Value = cboEdtVCOBDESC.SelectedValue;

                RadComboBox cboEdtVCOPDESC = (RadComboBox)e.Item.FindControl("cboEdtVCOPDESC");
                oSqlCommand.Parameters.Add("@pVCOPCODE", SqlDbType.VarChar).Value = cboEdtVCOPDESC.SelectedValue;

                oSqlCommand.Parameters.Add("@pINUPVRSN", SqlDbType.Int).Value = 0;

                oSqlCommand.Parameters.Add("@pINUPCODE", SqlDbType.Int).Direction = ParameterDirection.Output;
                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;



                oSqlCommand.Connection.Open();
                oSqlCommand.ExecuteNonQuery();

                oSqlCommand.Connection.Close();
                oSqlCommand.Connection.Dispose();

                oRadGrid.CurrentPageIndex = Convert.ToInt32(Session["CurrentPageIndex"]);



                if (Convert.ToInt32(oSqlCommand.Parameters["@pRetVal"].Value) == Convert.ToInt32(ErrCode.CONCURRENCY))
                {
                    strDivMessage = "Another user has modified this record!";
                    Common.setMessage(divMsg, strDivMessage, true);
                    return;
                }

                strDivMessage = "User Privilege Code (" + oSqlCommand.Parameters["@pINUPCODE"].Value.ToString() + ") has been added successfully!";
                Common.setMessage(divMsg, strDivMessage, false);

                //triggers Radgrid DetailTableDataBind event to refresh detail table
                oRadGrid.DetailTableDataBind += new GridDetailTableDataBindEventHandler(oRadGrid_DetailTableDataBind);

            }

            catch (Exception ex)
            {
                Common.setMessage(divMsg, ex.Message, true);
            }

            finally
            {
                oSqlConnection = null;
                oSqlCommand = null;
            }

        }
    }

    protected void oRadGrid_CancelCommand(object source, GridCommandEventArgs e)
    {
        oRadGrid.CurrentPageIndex = Convert.ToInt32(Session["CurrentPageIndex"]);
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

    //protected void oRadGrid_ItemCreated(object sender, GridItemEventArgs e)
    //{
    //    if (e.Item is GridEditableItem && e.Item.IsInEditMode)
    //    {
    //        GridEditableItem oGridEditableItem = e.Item as GridEditableItem;
    //        GridTextBoxColumnEditor ogteInvoice = (GridTextBoxColumnEditor)oGridEditableItem.EditManager.GetColumnEditor("Invoice");
    //        TableCell oTableCell = (TableCell)ogteInvoice.TextBoxControl.Parent;

    //        RequiredFieldValidator rfvInvoice = new RequiredFieldValidator();
    //        ogteInvoice.TextBoxControl.ID = "rfvInvoice";
    //        rfvInvoice.ControlToValidate = ogteInvoice.TextBoxControl.ID;
    //        rfvInvoice.ErrorMessage = "Invoice is required";
    //        oTableCell.Controls.Add(rfvInvoice);
    //    }
    //}
}


