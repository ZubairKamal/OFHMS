using System;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Configuration;
using OFHMS.Classes;
using System.Web.UI.WebControls;
using MyEnums;

public partial class UC_Inventory : System.Web.UI.UserControl
{
    #region Page Variables
    // Variables for RadComoBox Selected Value
    protected string strSuppliesCode;
    protected string strAccountCode;
    protected string strVoucherTypeCode;
    protected string strCostCenterCode;
    protected string strDepartmentCode;
    protected string strStatus;
    protected bool isError = false;
    protected bool isInsertClicked = false;
    int intOrderCode = 0;



    // Div Message String & Others
    //protected string strDivMessage;
    protected string strAccountName;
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
            if (AuthenticateUser(Convert.ToInt32(Session["@pINUSCODE"]), Convert.ToInt32(Session["@pINAMCODE"]), Objects.ACCHD, Operations.VIEW) == ErrCode.INSUFFICINT_PRIVILGES)
            {
                return;
            }

            rdpFrom.SelectedDate = System.DateTime.Now.AddDays(-1);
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
        SqlCommand oSqlCommand = new SqlCommand("spInvorGrid", oSqlConnection);
        SqlDataAdapter oSqlDataAdapter = new SqlDataAdapter();
        DataSet oDataSet = new DataSet();

        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {

            oSqlCommand.Parameters.Add("@pFROM", SqlDbType.VarChar).Value = rdpFrom.SelectedDate.ToString();
            oSqlCommand.Parameters.Add("@pTO", SqlDbType.VarChar).Value = rdpTo.SelectedDate.ToString();
            oSqlCommand.Parameters.Add("@pSEARCH", SqlDbType.VarChar).Value = "";
            //oTransSqlCommand.Parameters.Add("@pINTRCODE", SqlDbType.Int).Direction = ParameterDirection.Output;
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

    protected DataSet detailGrid(int itemCode)
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oSqlCommand = new SqlCommand("spInvtyGrid", oSqlConnection);
        SqlDataAdapter oSqlDataAdapter = new SqlDataAdapter();
        DataSet oDataSet = new DataSet();

        oSqlCommand.CommandType = CommandType.StoredProcedure;

        rdpFrom.SelectedDate = System.DateTime.Now.AddDays(-500);
        rdpTo.SelectedDate = System.DateTime.Now.AddDays(100);

        try
        {

            oSqlCommand.Parameters.Add("@pINODCODE", SqlDbType.Int).Value = itemCode;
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

    protected void oRadGrid_DetailTableDataBind(object source, GridDetailTableDataBindEventArgs e)
    {
        GridDataItem parentItem = e.DetailTableView.ParentItem as GridDataItem;
        if (parentItem.Edit)
        {
            return;
        }

        //GridDataItem dataItem = (GridDataItem)e.DetailTableView.ParentItem;
        int ParentID = Convert.ToInt32(parentItem.GetDataKeyValue("INODCODE"));

        if (e.DetailTableView.Name == "OrderDetail") // to be changed when gridtable name is changed
        {
            e.DetailTableView.DataSource = detailGrid(ParentID);
        }
    }

    protected void oRadGrid_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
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

        // Get RadGrid GridBoundColumn for setting values in edited fields (initial values to comobo before update)
        if (e.Item is GridDataItem && e.Item.OwnerTableView.Name == "Order") //set order level combos
        {
            strVoucherTypeCode = ((GridDataItem)e.Item)["VoucherTypeCode"].Text;
            strDepartmentCode = ((GridDataItem)e.Item)["DepartmentCode"].Text;
            strStatus = ((GridDataItem)e.Item)["Status"].Text;
        }

        // Initialize RadComboBox alongwith selected value //myInt = (<condition> ? <true value> : <false value>)
        //if ((e.Item is GridEditFormItem) && (e.Item.IsInEditMode))

        if (e.Item is GridEditFormInsertItem && e.Item.IsInEditMode && e.Item.OwnerTableView.Name == "OrderDetail") //access insert form of DetailTable
        {
            RadComboBox cboEdtVCSPDESC = (RadComboBox)e.Item.FindControl("cboEdtVCSPDESC");
            cboEdtVCSPDESC.DataSource = itemCombo(); // for new combo method name, selected value variable name to be changed
            cboEdtVCSPDESC.DataValueField = "INSPCODE";
            cboEdtVCSPDESC.DataTextField = "VCSPDESC";

            // in case update mode
            if (isInsertClicked == false) { cboEdtVCSPDESC.SelectedValue = strVoucherTypeCode; }
            //cboEdtVCVTDESC.SelectedValue = (isInsertClicked == false) ? strVoucherTypeCode : "0";
            cboEdtVCSPDESC.DataBind();
            // in case insert mode
            if (isInsertClicked == true) { cboEdtVCSPDESC.Items.Insert(0, new RadComboBoxItem("None", "0")); }

        }

        else if (e.Item is GridEditFormItem && e.Item.IsInEditMode && e.Item.OwnerTableView.Name == "Order")
        {
            GridEditFormItem oGridEditFormItem = (GridEditFormItem)e.Item;

            #region Combos initialization
            RadComboBox cboEdtVCVTDESC = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCVTDESC");
            cboEdtVCVTDESC.DataSource = itemTypeCombo(); // for new combo method name, selected value variable name to be changed
            cboEdtVCVTDESC.DataValueField = "INVTCODE";
            cboEdtVCVTDESC.DataTextField = "VCVTDESC";
            
            // in case update mode
            if (isInsertClicked == false) { cboEdtVCVTDESC.SelectedValue = strVoucherTypeCode; }
            //cboEdtVCVTDESC.SelectedValue = (isInsertClicked == false) ? strVoucherTypeCode : "0";
            cboEdtVCVTDESC.DataBind();
            // in case insert mode
            if (isInsertClicked == true) { cboEdtVCVTDESC.Items.Insert(0, new RadComboBoxItem("None", "0")); }


            //RadComboBox cboEdtVCCCDESC = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCCCDESC");
            //cboEdtVCCCDESC.DataSource = costCenterCombo();
            //cboEdtVCCCDESC.DataValueField = "INCCCODE";
            //cboEdtVCCCDESC.DataTextField = "VCCCDESC";
            //cboEdtVCCCDESC.SelectedValue = (isInsertClicked == false) ? strCostCenterCode : "0";
            //cboEdtVCCCDESC.DataBind();

            RadComboBox cboEdtVCDPDESC = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCDPDESC");
            cboEdtVCDPDESC.DataSource = departmentCombo();
            cboEdtVCDPDESC.DataValueField = "INDPCODE";
            cboEdtVCDPDESC.DataTextField = "VCDPDESC";
            
            // in case update mode
            if (isInsertClicked == false) { cboEdtVCDPDESC.SelectedValue = strDepartmentCode; }
            
            cboEdtVCDPDESC.DataBind();
            // in case insert mode
            if (isInsertClicked == true) { cboEdtVCDPDESC.Items.Insert(0, new RadComboBoxItem("None", "0")); }
            

            //RadComboBox cboEdtVCACNAME = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCACNAME");
            //cboEdtVCACNAME.DataSource = accountCombo();
            //cboEdtVCACNAME.DataValueField = "INACCODE";
            //cboEdtVCACNAME.DataTextField = "VCACNAME";
            //cboEdtVCACNAME.SelectedValue = (isInsertClicked == false) ? strAccountCode : "0";
            //cboEdtVCACNAME.DataBind();

            RadComboBox cboEdtINYSCODE = (RadComboBox)oGridEditFormItem.FindControl("cboEdtINYSCODE");
            cboEdtINYSCODE.DataSource = statusCombo();
            cboEdtINYSCODE.DataValueField = "INYSCODE";
            cboEdtINYSCODE.DataTextField = "VCYSDESC";
            cboEdtINYSCODE.SelectedValue = strStatus;
            cboEdtINYSCODE.DataBind();
            #endregion

            #region validations before updating a record
            if (isInsertClicked == false)
            {
                cboEdtVCVTDESC.Enabled = false;
            }
            #endregion

            //#region validations before inserting a record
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
            //#endregion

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
        SqlCommand oSqlCommand = new SqlCommand("spInvorAdd", oSqlConnection);
        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {

            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);

            RadComboBox cboEdtVCVTDESC = (RadComboBox)e.Item.FindControl("cboEdtVCVTDESC");
            oSqlCommand.Parameters.Add("@pINVTCODE", SqlDbType.Int).Value = cboEdtVCVTDESC.SelectedValue;

            Label lblDTODDATE = (Label)e.Item.FindControl("lblDTODDATE");
            oSqlCommand.Parameters.Add("@pDTODDATE", SqlDbType.DateTime).Value = System.DateTime.Now; // lblDTODDATE.Text;

            TextBox txtEdtVCODINVC = (TextBox)e.Item.FindControl("txtEdtVCODINVC");
            oSqlCommand.Parameters.Add("@pVCODINVC", SqlDbType.VarChar).Value = txtEdtVCODINVC.Text;

            //TextBox txtEdtDTODINVC = (TextBox)e.Item.FindControl("txtEdtDTODINVC");
            oSqlCommand.Parameters.Add("@pDTODINVC", SqlDbType.VarChar).Value = System.DateTime.Now;   //txtEdtDTODINVC.Text;

            RadComboBox cboEdtVCDPDESC = (RadComboBox)e.Item.FindControl("cboEdtVCDPDESC");
            oSqlCommand.Parameters.Add("@pINDPCODE", SqlDbType.Int).Value = cboEdtVCDPDESC.SelectedValue;

            TextBox txtEdtVCODTITL = (TextBox)e.Item.FindControl("txtEdtVCODTITL");
            oSqlCommand.Parameters.Add("@pVCODTITL", SqlDbType.VarChar).Value = txtEdtVCODTITL.Text;

            TextBox txtEdtVCODDESC = (TextBox)e.Item.FindControl("txtEdtVCODDESC");
            oSqlCommand.Parameters.Add("@pVCODDESC", SqlDbType.VarChar).Value = txtEdtVCODDESC.Text;

            //TextBox txtEdtMNTRAMNT = (TextBox)e.Item.FindControl("txtEdtMNTRAMNT");
            //oSqlCommand.Parameters.Add("@pMNTRAMNT", SqlDbType.VarChar).Value = txtEdtMNTRAMNT.Text;

            //oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);

            RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
            oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = 10; // cboEdtINYSCODE.SelectedValue;

            Label lblINODVRSN = (Label)e.Item.FindControl("lblINODVRSN");
            oSqlCommand.Parameters.Add("@pINODVRSN", SqlDbType.Int).Value = 0; // lblINODVRSN.Text;

            oSqlCommand.Parameters.Add("@pINODCODE", SqlDbType.Int).Direction = ParameterDirection.Output;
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

            strDivMessage = "Order Code (" + oSqlCommand.Parameters["@pINODCODE"].Value.ToString() + ") along with Reference (" + oSqlCommand.Parameters["@pINODCODE"].Value.ToString() + ") has been added successfully!";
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
        SqlCommand oSqlCommand = new SqlCommand("spInvorEdit", oSqlConnection);
        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {

            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);

            oSqlCommand.Parameters.Add("@pINODCODE", SqlDbType.Int).Value = e.Item.OwnerTableView.DataKeyValues[e.Item.ItemIndex]["INODCODE"];

            RadComboBox cboEdtVCVTDESC = (RadComboBox)e.Item.FindControl("cboEdtVCVTDESC");
            oSqlCommand.Parameters.Add("@pINVTCODE", SqlDbType.Int).Value = cboEdtVCVTDESC.SelectedValue;

            Label lblDTODDATE = (Label)e.Item.FindControl("lblDTODDATE");
            oSqlCommand.Parameters.Add("@pDTODDATE", SqlDbType.DateTime).Value = lblDTODDATE.Text;

            TextBox txtEdtVCODINVC = (TextBox)e.Item.FindControl("txtEdtVCODINVC");
            oSqlCommand.Parameters.Add("@pVCODINVC", SqlDbType.VarChar).Value = txtEdtVCODINVC.Text;

            TextBox txtEdtDTODINVC = (TextBox)e.Item.FindControl("txtEdtDTODINVC");
            oSqlCommand.Parameters.Add("@pDTODINVC", SqlDbType.VarChar).Value = lblDTODDATE.Text;//txtEdtDTODINVC.Text;

            RadComboBox cboEdtVCDPDESC = (RadComboBox)e.Item.FindControl("cboEdtVCDPDESC");
            oSqlCommand.Parameters.Add("@pINDPCODE", SqlDbType.Int).Value = cboEdtVCDPDESC.SelectedValue;

            TextBox txtEdtVCODTITL = (TextBox)e.Item.FindControl("txtEdtVCODTITL");
            oSqlCommand.Parameters.Add("@pVCODTITL", SqlDbType.VarChar).Value = txtEdtVCODTITL.Text;

            TextBox txtEdtVCODDESC = (TextBox)e.Item.FindControl("txtEdtVCODDESC");
            oSqlCommand.Parameters.Add("@pVCODDESC", SqlDbType.VarChar).Value = txtEdtVCODDESC.Text;

            //TextBox txtEdtMNTRAMNT = (TextBox)e.Item.FindControl("txtEdtMNTRAMNT");
            //oSqlCommand.Parameters.Add("@pMNTRAMNT", SqlDbType.VarChar).Value = txtEdtMNTRAMNT.Text;

            //oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);

            RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
            oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = cboEdtINYSCODE.SelectedValue;

            Label lblINODVRSN = (Label)e.Item.FindControl("lblINODVRSN");
            oSqlCommand.Parameters.Add("@pINODVRSN", SqlDbType.Int).Value = lblINODVRSN.Text;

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

            strDivMessage = "Order Code (" + oSqlCommand.Parameters["@pINODCODE"].Value.ToString() + ") along with Reference (" + oSqlCommand.Parameters["@pINODCODE"].Value.ToString() + ") has been updated successfully!";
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
        SqlCommand oSqlCommand = new SqlCommand("spInvorDelete", oSqlConnection);
        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {

            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);
            oSqlCommand.Parameters.Add("@pINODCODE", SqlDbType.Int).Value = e.Item.OwnerTableView.DataKeyValues[e.Item.ItemIndex]["INODCODE"];
            //oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
            oSqlCommand.Parameters.Add("@pINODVRSN", SqlDbType.Int).Value = e.Item.OwnerTableView.DataKeyValues[e.Item.ItemIndex]["INODVRSN"];
            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;


            oSqlCommand.Connection.Open();
            oSqlCommand.ExecuteNonQuery();

            strDivMessage = "Order Code (" + oSqlCommand.Parameters["@pINODCODE"].Value.ToString() + ") has been deleted successfully!";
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
                    ID = Convert.ToInt32(item.GetDataKeyValue("INODCODE"));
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

    protected DataTable itemTypeCombo()
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oInvtySqlCommand = new SqlCommand("spVctypInvtyCombo", oSqlConnection);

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

    protected DataTable itemCombo()
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oInvtySqlCommand = new SqlCommand("spSupplCombo", oSqlConnection);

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
                RadComboBox cboEdtVCSPDESC = (RadComboBox)e.Item.FindControl("cboEdtVCSPDESC");
                cboEdtVCSPDESC.Focus();//
            }
            /////////////////////////////////////////////////
            //set focus to first ediatble field in order form
            /////////////////////////////////////////////////
            if (e.Item.OwnerTableView.Name == "Order")
            {
                RadComboBox cboEdtVCVTDESC = (RadComboBox)e.Item.FindControl("cboEdtVCVTDESC");
                cboEdtVCVTDESC.Focus();//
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

        ////triggers when detail expand button is cliked, inventory sub items are displayed here
        //if (e.CommandName == RadGrid.InitInsertCommandName && e.Item.OwnerTableView.Name == "OrderDetail")
        //{
        //    //intOrderCode = Convert.ToInt32(e.Item.OwnerTableView.DataKeyValues[e.Item.ItemIndex]["INODCODE"]); // DataKeyNamesAccessing
        //}

        //////////////////////////////////////////////////////////////////////////////////////
        //triggers when detail expand button is cliked, inventory sub items are displayed here
        //////////////////////////////////////////////////////////////////////////////////////
        if (e.CommandName == RadGrid.DeleteCommandName && e.Item.OwnerTableView.Name == "OrderDetail")
        {
            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oSqlCommand = new SqlCommand("spInvtyDelete", oSqlConnection);
            oSqlCommand.CommandType = CommandType.StoredProcedure;

            try
            {

                oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);
                
                Label lblINIVCODE = (Label)e.Item.FindControl("lblINIVCODE");
                oSqlCommand.Parameters.Add("@pINIVCODE", SqlDbType.Int).Value = lblINIVCODE.Text;
                //oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);

                Label lblINIVVRSN = (Label)e.Item.FindControl("lblINIVVRSN");
                oSqlCommand.Parameters.Add("@pINIVVRSN", SqlDbType.Int).Value = lblINIVVRSN.Text;

                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;


                oSqlCommand.Connection.Open();
                oSqlCommand.ExecuteNonQuery();

                strDivMessage = "Item Code (" + lblINIVCODE.Text + ") has been deleted successfully!";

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

                intOrderCode = Convert.ToInt32(parentItem.OwnerTableView.DataKeyValues[parentItem.ItemIndex]["INODCODE"]);
            }

            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oSqlCommand = new SqlCommand("spInvtyAdd", oSqlConnection);
            oSqlCommand.CommandType = CommandType.StoredProcedure;

            try
            {

                oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);
                oSqlCommand.Parameters.Add("@pINODCODE", SqlDbType.Int).Value = intOrderCode;
                RadComboBox cboEdtVCSPDESC = (RadComboBox)e.Item.FindControl("cboEdtVCSPDESC");
                oSqlCommand.Parameters.Add("@pINSPCODE", SqlDbType.Int).Value = cboEdtVCSPDESC.SelectedValue;

                TextBox txtEdtINIVQNTY = (TextBox)e.Item.FindControl("txtEdtINIVQNTY");
                oSqlCommand.Parameters.Add("@pINIVQNTY", SqlDbType.Int).Value = txtEdtINIVQNTY.Text;

                TextBox txtEdtMNIVRATE = (TextBox)e.Item.FindControl("txtEdtMNIVRATE");
                oSqlCommand.Parameters.Add("@pMNIVRATE", SqlDbType.Money).Value = txtEdtMNIVRATE.Text;

                Label cboEdtINYSCODE = (Label)e.Item.FindControl("lblStatus");
                oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = 10; // cboEdtINYSCODE.SelectedValue;

                Label lblINODVRSN = (Label)e.Item.FindControl("lblVersion");
                oSqlCommand.Parameters.Add("@pINIVVRSN", SqlDbType.Int).Value = 0; // lblINODVRSN.Text;

                oSqlCommand.Parameters.Add("@pINIVCODE", SqlDbType.Int).Direction = ParameterDirection.Output;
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
     
                strDivMessage = "Item Code (" + oSqlCommand.Parameters["@pINIVCODE"].Value.ToString() + ") along with Reference (" + oSqlCommand.Parameters["@pINIVCODE"].Value.ToString() + ") has been added successfully!";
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


