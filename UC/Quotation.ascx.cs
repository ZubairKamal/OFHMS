using System;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Configuration;
using OFHMS.Classes;
using System.Web.UI.WebControls;
using MyEnums;

public partial class UC_Quotation : System.Web.UI.UserControl
{
    #region Page Variables
    // Variables for RadComoBox Selected Value
    //protected string strVoucherTypeCode;
    protected string strStatus;
    protected string strCustmCode;
    protected bool isError = false;
    protected bool isInsertClicked = false;
    int intQuotationCode = 0;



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
            if (AuthenticateUser(Convert.ToInt32(Session["@pINUSCODE"]), Convert.ToInt32(Session["@pINAMCODE"]), Objects.QUOTN, Operations.VIEW) == ErrCode.INSUFFICINT_PRIVILGES)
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
        SqlCommand oSqlCommand = new SqlCommand("spQuotnGrid", oSqlConnection);
        SqlDataAdapter oSqlDataAdapter = new SqlDataAdapter();
        DataSet oDataSet = new DataSet();

        oSqlCommand.CommandType = CommandType.StoredProcedure;


        try
        {

            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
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
        SqlCommand oSqlCommand = new SqlCommand("spQitemGrid", oSqlConnection);
        SqlDataAdapter oSqlDataAdapter = new SqlDataAdapter();
        DataSet oDataSet = new DataSet();

        oSqlCommand.CommandType = CommandType.StoredProcedure;

        rdpFrom.SelectedDate = System.DateTime.Now.AddDays(-500);
        rdpTo.SelectedDate = System.DateTime.Now.AddDays(100);

        try
        {
            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
            oSqlCommand.Parameters.Add("@pINQTCODE", SqlDbType.Int).Value = itemCode;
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
        int ParentID = Convert.ToInt32(parentItem.GetDataKeyValue("INQTCODE"));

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
        if (AuthenticateUser(Convert.ToInt32(Session["@pINUSCODE"]), Convert.ToInt32(Session["@pINAMCODE"]), Objects.QUOTN, Operations.VIEW) == ErrCode.INSUFFICINT_PRIVILGES)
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
            strCustmCode = ((GridDataItem)e.Item)["CustmCode"].Text;
        }

        // Initialize RadComboBox alongwith selected value //myInt = (<condition> ? <true value> : <false value>)
        //if ((e.Item is GridEditFormItem) && (e.Item.IsInEditMode))

        if (e.Item is GridEditFormInsertItem && e.Item.IsInEditMode && e.Item.OwnerTableView.Name == "OrderDetail") //access insert form of DetailTable
        {
            RadComboBox cboEdtVCITNAME = (RadComboBox)e.Item.FindControl("cboEdtVCITNAME");
            cboEdtVCITNAME.DataSource = itemCombo(); // for new combo method name, selected value variable name to be changed
            cboEdtVCITNAME.DataValueField = "INITCODE";
            cboEdtVCITNAME.DataTextField = "VCITNAME";

            //// in case update mode
            //if (isInsertClicked == false) { cboEdtVCITNAME.SelectedValue = strVoucherTypeCode; }
            ////cboEdtVCVTDESC.SelectedValue = (isInsertClicked == false) ? strVoucherTypeCode : "0";

            cboEdtVCITNAME.DataBind();  // if this method isn't invoked then the data in the combo won't be initialized

            // in case insert mode
            if (isInsertClicked == true) { cboEdtVCITNAME.Items.Insert(0, new RadComboBoxItem("None", "0")); }

        }

        else if (e.Item is GridEditFormItem && e.Item.IsInEditMode && e.Item.OwnerTableView.Name == "Order")
        {
            GridEditFormItem oGridEditFormItem = (GridEditFormItem)e.Item;

            #region Combos initialization

            RadComboBox cboEdtVCCSNAME = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCCSNAME");
            cboEdtVCCSNAME.DataSource = custmCombo();
            cboEdtVCCSNAME.DataValueField = "INCSCODE";
            cboEdtVCCSNAME.DataTextField = "VCCSNAME";
            // in case update mode
            if (isInsertClicked == false) { cboEdtVCCSNAME.SelectedValue = strCustmCode; }
            cboEdtVCCSNAME.DataBind();
            // in case insert mode
            if (isInsertClicked == true) { cboEdtVCCSNAME.Items.Insert(0, new RadComboBoxItem("None", "0")); }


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
        SqlCommand oSqlCommand = new SqlCommand("spQuotnAdd", oSqlConnection);
        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {

            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);

            RadComboBox cboEdtVCCSNAME = (RadComboBox)e.Item.FindControl("cboEdtVCCSNAME");
            oSqlCommand.Parameters.Add("@pINCSCODE", SqlDbType.Int).Value = cboEdtVCCSNAME.SelectedValue;

            oSqlCommand.Parameters.Add("@pDTQTOREF", SqlDbType.VarChar).Value = System.DateTime.Now;

            TextBox txtEdtVCQTOREF = (TextBox)e.Item.FindControl("txtEdtVCQTOREF");
            oSqlCommand.Parameters.Add("@pVCQTOREF", SqlDbType.VarChar).Value = txtEdtVCQTOREF.Text;

            TextBox txtEdtVCQTYREF = (TextBox)e.Item.FindControl("txtEdtVCQTYREF");
            oSqlCommand.Parameters.Add("@pVCQTYREF", SqlDbType.VarChar).Value = txtEdtVCQTYREF.Text;

            RadDatePicker rdpEdtDTQTYREF = (RadDatePicker)e.Item.FindControl("rdpEdtDTQTYREF");
            oSqlCommand.Parameters.Add("@pDTQTYREF", SqlDbType.VarChar).Value = rdpEdtDTQTYREF.SelectedDate;

            //TextBox txtEdtMNQTAMNT = (TextBox)e.Item.FindControl("txtEdtMNQTAMNT");
            oSqlCommand.Parameters.Add("@pMNQTAMNT", SqlDbType.VarChar).Value = 0;

            TextBox txtEdtTICSTERM = (TextBox)e.Item.FindControl("txtEdtTICSTERM");
            oSqlCommand.Parameters.Add("@pTICSTERM", SqlDbType.VarChar).Value = txtEdtTICSTERM.Text;

            RadComboBox cboEdtVCAMDESC = (RadComboBox)e.Item.FindControl("cboEdtVCAMDESC");
            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = 10; // cboEdtVCAMDESC.SelectedValue;

            RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
            oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = cboEdtINYSCODE.SelectedValue;

            oSqlCommand.Parameters.Add("@pINQTVRSN", SqlDbType.Int).Value = 0; // lblINSJVRSN.Text;
            oSqlCommand.Parameters.Add("@pINQTCODE", SqlDbType.Int).Direction = ParameterDirection.Output;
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

            strDivMessage = "Quotation Code (" + oSqlCommand.Parameters["@pINQTCODE"].Value.ToString() + ") has been added successfully!";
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
        SqlCommand oSqlCommand = new SqlCommand("spQuotnEdit", oSqlConnection);
        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {

            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);

            Label lblINQTCODE = (Label)e.Item.FindControl("lblINQTCODE");
            oSqlCommand.Parameters.Add("@pINQTCODE", SqlDbType.Int).Value = lblINQTCODE.Text;

            RadComboBox cboEdtVCCSNAME = (RadComboBox)e.Item.FindControl("cboEdtVCCSNAME");
            oSqlCommand.Parameters.Add("@pINCSCODE", SqlDbType.Int).Value = cboEdtVCCSNAME.SelectedValue;

            Label lblDTQTOREF = (Label)e.Item.FindControl("lblDTQTOREF");
            oSqlCommand.Parameters.Add("@pDTQTOREF", SqlDbType.VarChar).Value = lblDTQTOREF.Text;

            TextBox txtEdtVCQTOREF = (TextBox)e.Item.FindControl("txtEdtVCQTOREF");
            oSqlCommand.Parameters.Add("@pVCQTOREF", SqlDbType.VarChar).Value = txtEdtVCQTOREF.Text;

            TextBox txtEdtVCQTYREF = (TextBox)e.Item.FindControl("txtEdtVCQTYREF");
            oSqlCommand.Parameters.Add("@pVCQTYREF", SqlDbType.VarChar).Value = txtEdtVCQTYREF.Text;

            RadDatePicker rdpEdtDTQTYREF = (RadDatePicker)e.Item.FindControl("rdpEdtDTQTYREF");
            oSqlCommand.Parameters.Add("@pDTQTYREF", SqlDbType.VarChar).Value = rdpEdtDTQTYREF.SelectedDate;

            Label lblMNQTAMNT = (Label)e.Item.FindControl("lblMNQTAMNT");
            oSqlCommand.Parameters.Add("@pMNQTAMNT", SqlDbType.VarChar).Value = lblMNQTAMNT.Text;

            TextBox txtEdtTICSTERM = (TextBox)e.Item.FindControl("txtEdtTICSTERM");
            oSqlCommand.Parameters.Add("@pTICSTERM", SqlDbType.VarChar).Value = txtEdtTICSTERM.Text.Replace(" Days", "");

            RadComboBox cboEdtVCAMDESC = (RadComboBox)e.Item.FindControl("cboEdtVCAMDESC");
            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = 10; // cboEdtVCAMDESC.SelectedValue;

            RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
            oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = cboEdtINYSCODE.SelectedValue;

            Label lblINQTVRSN = (Label)e.Item.FindControl("lblINQTVRSN");
            oSqlCommand.Parameters.Add("@pINQTVRSN", SqlDbType.Int).Value = lblINQTVRSN.Text;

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

            strDivMessage = "Quotation Code (" + oSqlCommand.Parameters["@pINQTCODE"].Value.ToString() + ") has been updated successfully!";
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
        SqlCommand oSqlCommand = new SqlCommand("spQuotnDelete", oSqlConnection);
        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {

            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);
            oSqlCommand.Parameters.Add("@pINQTCODE", SqlDbType.Int).Value = e.Item.OwnerTableView.DataKeyValues[e.Item.ItemIndex]["INQTCODE"];
            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);

            oSqlCommand.Parameters.Add("@pINQTVRSN", SqlDbType.Int).Value = e.Item.OwnerTableView.DataKeyValues[e.Item.ItemIndex]["INQTVRSN"];
            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;


            oSqlCommand.Connection.Open();
            oSqlCommand.ExecuteNonQuery();

            strDivMessage = "Quotation Code (" + oSqlCommand.Parameters["@pINQTCODE"].Value.ToString() + ") along with Name (" + strAccountName + ") has been deleted successfully!";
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

    protected DataTable itemCombo()
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oInvtySqlCommand = new SqlCommand("spItemsCombo", oSqlConnection);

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
                RadComboBox cboEdtVCITNAME = (RadComboBox)e.Item.FindControl("cboEdtVCITNAME");
                cboEdtVCITNAME.Focus();//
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
            //intQuotationCode = Convert.ToInt32(e.Item.OwnerTableView.DataKeyValues[e.Item.ItemIndex]["INQTCODE"]); // DataKeyNamesAccessing
        }

        //////////////////////////////////////////////////////////////////////////////////////
        //triggers when detail expand button is cliked, inventory sub items are displayed here
        //////////////////////////////////////////////////////////////////////////////////////
        if (e.CommandName == RadGrid.DeleteCommandName && e.Item.OwnerTableView.Name == "OrderDetail")
        {
            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oSqlCommand = new SqlCommand("spQitemDelete", oSqlConnection);
            oSqlCommand.CommandType = CommandType.StoredProcedure;

            try
            {

                oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);

                Label lblINQICODE = (Label)e.Item.FindControl("lblINQICODE");
                oSqlCommand.Parameters.Add("@pINQICODE", SqlDbType.Int).Value = lblINQICODE.Text;
                //oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);

                Label lblINQIVRSN = (Label)e.Item.FindControl("lblINQIVRSN");
                oSqlCommand.Parameters.Add("@pINQIVRSN", SqlDbType.Int).Value = lblINQIVRSN.Text;

                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;


                oSqlCommand.Connection.Open();
                oSqlCommand.ExecuteNonQuery();

                strDivMessage = "Item Code (" + lblINQICODE.Text + ") has been deleted successfully!";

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

                intQuotationCode = Convert.ToInt32(parentItem.OwnerTableView.DataKeyValues[parentItem.ItemIndex]["INQTCODE"]);
            }

            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oSqlCommand = new SqlCommand("spQitemAdd", oSqlConnection);
            oSqlCommand.CommandType = CommandType.StoredProcedure;

            try
            {

                oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);
                oSqlCommand.Parameters.Add("@pINQTCODE", SqlDbType.Int).Value = intQuotationCode;
                
                RadComboBox cboEdtVCITNAME = (RadComboBox)e.Item.FindControl("cboEdtVCITNAME");
                oSqlCommand.Parameters.Add("@pINITCODE", SqlDbType.Int).Value = cboEdtVCITNAME.SelectedValue;

                TextBox txtEdtINQIQNTY = (TextBox)e.Item.FindControl("txtEdtINQIQNTY");
                oSqlCommand.Parameters.Add("@pINQIQNTY", SqlDbType.Int).Value = txtEdtINQIQNTY.Text;

                TextBox txtEdtMNQIRATE = (TextBox)e.Item.FindControl("txtEdtMNQIRATE");
                oSqlCommand.Parameters.Add("@pMNQIRATE", SqlDbType.Money).Value = txtEdtMNQIRATE.Text;

                TextBox txtEdtVCQIDESC = (TextBox)e.Item.FindControl("txtEdtVCQIDESC");
                oSqlCommand.Parameters.Add("@pVCQIDESC", SqlDbType.VarChar).Value = txtEdtVCQIDESC.Text;

                oSqlCommand.Parameters.Add("@pINQICODE", SqlDbType.Int).Direction = ParameterDirection.Output;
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

                strDivMessage = "Quotation Item Code (" + oSqlCommand.Parameters["@pINQICODE"].Value.ToString() + ") along with Reference (" + oSqlCommand.Parameters["@pINITCODE"].Value.ToString() + ") has been added successfully!";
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

    protected DataTable custmCombo()
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oSpjnlSqlCommand = new SqlCommand("spCustmCombo", oSqlConnection);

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


