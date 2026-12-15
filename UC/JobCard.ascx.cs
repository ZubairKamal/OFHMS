using System;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Configuration;
using OFHMS.Classes;
using System.Web.UI.WebControls;
using MyEnums;


public partial class UC_JobCard : System.Web.UI.UserControl
{

    #region Page Variables
    // Variables for RadComoBox Selected Value
    protected string strStatus;
    protected string strProductCode;
    protected string strMachineCode;
    protected string strVendorCode;
    protected string strInvoiceCode;
    protected string strEnteredDate;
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
            if (AuthenticateUser(Convert.ToInt32(Session["@pINUSCODE"]), Convert.ToInt32(Session["@pINAMCODE"]), Objects.JCARD, Operations.VIEW) == ErrCode.INSUFFICINT_PRIVILGES)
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
        SqlCommand oSqlCommand = new SqlCommand("spJcardGrid", oSqlConnection);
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

    protected void oRadGrid_ItemCreated(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridEditFormItem && e.Item.IsInEditMode)
        {
            ///////////////////////////////////
            //set focus to first ediatble field
            ///////////////////////////////////

            RadComboBox cboEdtVCPCDESC = (RadComboBox)e.Item.FindControl("cboEdtVCPCDESC");
            cboEdtVCPCDESC.Focus();


        }
    }
    protected void oRadGrid_ItemDataBound(object sender, GridItemEventArgs e)
    {

        // Get Data from RadGrid GridBoundColumn to display values before update
        if (e.Item is GridDataItem)
        {

            strProductCode = ((GridDataItem)e.Item)["ProductCode"].Text;
            strMachineCode = ((GridDataItem)e.Item)["McCode"].Text;
            strVendorCode = ((GridDataItem)e.Item)["VnCode"].Text;
            strInvoiceCode = ((GridDataItem)e.Item)["InvoiceCode"].Text;
            strEnteredDate = ((GridDataItem)e.Item)["Date"].Text;
            strStatus = ((GridDataItem)e.Item)["Status"].Text;

        }

        // Initialize RadComboBox alongwith selected value
        if ((e.Item is GridEditFormItem) && (e.Item.IsInEditMode))
        {
            GridEditFormItem oGridEditFormItem = (GridEditFormItem)e.Item;

            #region Combos initialization
            RadComboBox cboEdtVCPCDESC = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCPCDESC");
            cboEdtVCPCDESC.DataSource = productCombo(); // for new combo method name, selected value variable name to be changed
            cboEdtVCPCDESC.DataValueField = "INPCCODE";
            cboEdtVCPCDESC.DataTextField = "VCPCDESC";
            // in case update mode
            if (isInsertClicked == false) { cboEdtVCPCDESC.SelectedValue = strProductCode; }
            //cboEdtVCVTDESC.SelectedValue = (isInsertClicked == false) ? strVoucherTypeCode : "0";
            cboEdtVCPCDESC.DataBind();
 
            // in case insert mode
            if (isInsertClicked == true) { cboEdtVCPCDESC.Items.Insert(0, new RadComboBoxItem("None", "0")); }

            RadComboBox cboEdtVCMCNAME = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCMCNAME");
            cboEdtVCMCNAME.DataSource = machineCombo(); // for new combo method name, selected value variable name to be changed
            cboEdtVCMCNAME.DataValueField = "INMCCODE";
            cboEdtVCMCNAME.DataTextField = "VCMCNAME";
            // in case update mode
            if (isInsertClicked == false) { cboEdtVCMCNAME.SelectedValue = strMachineCode; }
            cboEdtVCMCNAME.DataBind();

            //// in case insert mode
            //if (isInsertClicked == true) { cboEdtVCMCNAME.Items.Insert(0, new RadComboBoxItem("None", "0")); }

            RadComboBox cboEdtVCVNNAME = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCVNNAME");
            cboEdtVCVNNAME.DataSource = vendorCombo();
            cboEdtVCVNNAME.DataValueField = "INVNCODE";
            cboEdtVCVNNAME.DataTextField = "VCVNNAME";
            // in case update mode
            if (isInsertClicked == false) { cboEdtVCVNNAME.SelectedValue = strVendorCode; }
            cboEdtVCVNNAME.DataBind();
 
            // in case insert mode
            if (isInsertClicked == true) { cboEdtVCVNNAME.Items.Insert(0, new RadComboBoxItem("None", "0")); }


            RadComboBox cboEdtVCICNMBR = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCICNMBR");
            cboEdtVCICNMBR.DataSource = invoiceCombo(); // for new combo method name, selected value variable name to be changed
            cboEdtVCICNMBR.DataValueField = "INICCODE";
            cboEdtVCICNMBR.DataTextField = "VCICNMBR";
            // in case update mode
            if (isInsertClicked == false) { cboEdtVCICNMBR.SelectedValue = strInvoiceCode; }
            cboEdtVCICNMBR.DataBind();

            // in case insert mode
            if (isInsertClicked == true) { cboEdtVCICNMBR.Items.Insert(0, new RadComboBoxItem("None", "0")); }


            RadComboBox cboEdtINYSCODE = (RadComboBox)oGridEditFormItem.FindControl("cboEdtINYSCODE");
            cboEdtINYSCODE.DataSource = statusCombo();
            cboEdtINYSCODE.DataValueField = "INYSCODE";
            cboEdtINYSCODE.DataTextField = "VCYSDESC";
            cboEdtINYSCODE.SelectedValue = strStatus;
            cboEdtINYSCODE.DataBind();


            RadDatePicker rdpEdtDTJCDATE = (RadDatePicker)e.Item.FindControl("rdpEdtDTJCDATE");
            // in case insert mode
            if (isInsertClicked == true) { rdpEdtDTJCDATE.DbSelectedDate = System.DateTime.Now; }
            else
            // in case update mode
            rdpEdtDTJCDATE.DbSelectedDate = strEnteredDate;

            #endregion

            #region validations before updating a record
            if (isInsertClicked == false)
            {
                //cboEdtVCCCDESC.Enabled = false;
                //cboEdtVCVTDESC.Enabled = false;
                //cboEdtVCDPDESC.Enabled = false;
                //cboEdtVCACNAME.Enabled = false;
                //TextBox txtEdtMNTRAMNT = (TextBox)e.Item.FindControl("txtEdtMNTRAMNT");
                //txtEdtMNTRAMNT.Enabled = false;
                cboEdtINYSCODE.Enabled = true;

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
                cboEdtVCMCNAME.SelectedValue = "SORDZ - HEIDELBERG - 25 x 36";
                cboEdtVCMCNAME.Enabled = false;
                cboEdtINYSCODE.SelectedValue = "Entered";
                cboEdtINYSCODE.Enabled = false;
            }
            #endregion


        }
    }

    protected void oRadGrid_InsertCommand(object source, GridCommandEventArgs e)
    {
        //ramUC.Alert("Insert triggerred");
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oSqlCommand = new SqlCommand("spJcardAdd", oSqlConnection);
        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {

            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);

            RadComboBox cboEdtVCMCNAME = (RadComboBox)e.Item.FindControl("cboEdtVCMCNAME");
            oSqlCommand.Parameters.Add("@pINMCCODE", SqlDbType.Int).Value = cboEdtVCMCNAME.SelectedValue;

            RadComboBox cboEdtVCVNNAME = (RadComboBox)e.Item.FindControl("cboEdtVCVNNAME");
            oSqlCommand.Parameters.Add("@pINVNCODE", SqlDbType.Int).Value = cboEdtVCVNNAME.SelectedValue;

            RadComboBox cboEdtVCICNMBR = (RadComboBox)e.Item.FindControl("cboEdtVCICNMBR");
            oSqlCommand.Parameters.Add("@pINICCODE", SqlDbType.Int).Value = cboEdtVCICNMBR.SelectedValue;

            TextBox txtEdtVCJCCOMP = (TextBox)e.Item.FindControl("txtEdtVCJCCOMP");
            oSqlCommand.Parameters.Add("@pVCJCCOMP", SqlDbType.VarChar).Value = txtEdtVCJCCOMP.Text;

            RadComboBox cboEdtVCPCDESC = (RadComboBox)e.Item.FindControl("cboEdtVCPCDESC");
            oSqlCommand.Parameters.Add("@pINPCCODE", SqlDbType.Int).Value = cboEdtVCPCDESC.SelectedValue;

            TextBox txtEdtVCJCPSIZ = (TextBox)e.Item.FindControl("txtEdtVCJCPSIZ");
            oSqlCommand.Parameters.Add("@pVCJCPSIZ", SqlDbType.VarChar).Value = txtEdtVCJCPSIZ.Text;

            TextBox txtEdtMNJCPQTY = (TextBox)e.Item.FindControl("txtEdtMNJCPQTY");
            oSqlCommand.Parameters.Add("@pMNJCPQTY", SqlDbType.VarChar).Value = txtEdtMNJCPQTY.Text;

            TextBox txtEdtVCJCSSIZ = (TextBox)e.Item.FindControl("txtEdtVCJCSSIZ");
            oSqlCommand.Parameters.Add("@pVCJCSSIZ", SqlDbType.VarChar).Value = txtEdtVCJCSSIZ.Text;

            TextBox txtEdtMNJCSQTY = (TextBox)e.Item.FindControl("txtEdtMNJCSQTY");
            oSqlCommand.Parameters.Add("@pMNJCSQTY", SqlDbType.VarChar).Value = txtEdtMNJCSQTY.Text;

            TextBox txtEdtMNJCSBQT = (TextBox)e.Item.FindControl("txtEdtMNJCSBQT");
            oSqlCommand.Parameters.Add("@pMNJCSBQT", SqlDbType.VarChar).Value = txtEdtMNJCSBQT.Text;

            TextBox txtEdtINJCCOLR = (TextBox)e.Item.FindControl("txtEdtINJCCOLR");
            oSqlCommand.Parameters.Add("@pINJCCOLR", SqlDbType.VarChar).Value = txtEdtINJCCOLR.Text;

            TextBox txtEdtINJCSIDE = (TextBox)e.Item.FindControl("txtEdtINJCSIDE");
            oSqlCommand.Parameters.Add("@pINJCSIDE", SqlDbType.VarChar).Value = txtEdtINJCSIDE.Text;

            TextBox txtEdtMNJCIMPR = (TextBox)e.Item.FindControl("txtEdtMNJCIMPR");
            oSqlCommand.Parameters.Add("@pMNJCIMPR", SqlDbType.VarChar).Value = txtEdtMNJCIMPR.Text;

            TextBox txtEdtMNJCRATE = (TextBox)e.Item.FindControl("txtEdtMNJCRATE");
            oSqlCommand.Parameters.Add("@pMNJCRATE", SqlDbType.VarChar).Value = txtEdtMNJCRATE.Text;

            RadDatePicker rdpEdtDTJCDATE = (RadDatePicker)e.Item.FindControl("rdpEdtDTJCDATE");
            oSqlCommand.Parameters.Add("@pDTJCDATE", SqlDbType.DateTime).Value = rdpEdtDTJCDATE.DbSelectedDate;

            TextBox txtEdtDTJCSDAT = (TextBox)e.Item.FindControl("txtEdtDTJCSDAT");
            oSqlCommand.Parameters.Add("@pDTJCSDAT", SqlDbType.VarChar).Value = txtEdtDTJCSDAT.Text;

            TextBox txtEdtDTJCEDAT = (TextBox)e.Item.FindControl("txtEdtDTJCEDAT");
            oSqlCommand.Parameters.Add("@pDTJCEDAT", SqlDbType.VarChar).Value = txtEdtDTJCEDAT.Text;

            TextBox txtEdtINJCMKR1 = (TextBox)e.Item.FindControl("txtEdtINJCMKR1");
            oSqlCommand.Parameters.Add("@pINJCMKR1", SqlDbType.VarChar).Value = txtEdtINJCMKR1.Text;

            TextBox txtEdtINJCMKR2 = (TextBox)e.Item.FindControl("txtEdtINJCMKR2");
            oSqlCommand.Parameters.Add("@pINJCMKR2", SqlDbType.VarChar).Value = txtEdtINJCMKR2.Text;

            //RadDatePicker rdpEdtDTJCSDAT = (RadDatePicker)e.Item.FindControl("rdpEdtDTJCSDAT");
            //oSqlCommand.Parameters.Add("@pDTJCSDAT", SqlDbType.DateTime).Value = rdpEdtDTJCSDAT.DbSelectedDate;

            //RadDatePicker rdpEdtDTJCEDAT = (RadDatePicker)e.Item.FindControl("rdpEdtDTJCEDAT");
            //oSqlCommand.Parameters.Add("@pDTJCEDAT", SqlDbType.DateTime).Value = rdpEdtDTJCEDAT.DbSelectedDate;

            TextBox txtEdtVCJCCSIZ = (TextBox)e.Item.FindControl("txtEdtVCJCCSIZ");
            oSqlCommand.Parameters.Add("@pVCJCCSIZ", SqlDbType.VarChar).Value = txtEdtVCJCCSIZ.Text;

            TextBox txtEdtMNJCCAMT = (TextBox)e.Item.FindControl("txtEdtMNJCCAMT");
            oSqlCommand.Parameters.Add("@pMNJCCAMT", SqlDbType.VarChar).Value = txtEdtMNJCCAMT.Text;

            TextBox txtEdtMNJCPAMT = (TextBox)e.Item.FindControl("txtEdtMNJCPAMT");
            oSqlCommand.Parameters.Add("@pMNJCPAMT", SqlDbType.VarChar).Value = txtEdtMNJCPAMT.Text;

            TextBox txtEdtMNJCDAMT = (TextBox)e.Item.FindControl("txtEdtMNJCDAMT");
            oSqlCommand.Parameters.Add("@pMNJCDAMT", SqlDbType.VarChar).Value = txtEdtMNJCDAMT.Text;

            TextBox txtEdtMNJCSAMT = (TextBox)e.Item.FindControl("txtEdtMNJCSAMT");
            oSqlCommand.Parameters.Add("@pMNJCSAMT", SqlDbType.VarChar).Value = txtEdtMNJCSAMT.Text;

            TextBox txtEdtMNJCUAMT = (TextBox)e.Item.FindControl("txtEdtMNJCUAMT");
            oSqlCommand.Parameters.Add("@pMNJCUAMT", SqlDbType.VarChar).Value = txtEdtMNJCUAMT.Text;

            TextBox txtEdtMNJCLAMT = (TextBox)e.Item.FindControl("txtEdtMNJCLAMT");
            oSqlCommand.Parameters.Add("@pMNJCLAMT", SqlDbType.VarChar).Value = txtEdtMNJCLAMT.Text;

            TextBox txtEdtMNJCTAMT = (TextBox)e.Item.FindControl("txtEdtMNJCTAMT");
            oSqlCommand.Parameters.Add("@pMNJCTAMT", SqlDbType.VarChar).Value = txtEdtMNJCTAMT.Text;

            //TextBox txtEdtMNJCAMNT = (TextBox)e.Item.FindControl("txtEdtMNJCAMNT");
            //oSqlCommand.Parameters.Add("@pMNJCAMNT", SqlDbType.VarChar).Value = txtEdtMNJCAMNT.Text;

            TextBox txtEdtVCJCREMK = (TextBox)e.Item.FindControl("txtEdtVCJCREMK");
            oSqlCommand.Parameters.Add("@pVCJCREMK", SqlDbType.VarChar).Value = txtEdtVCJCREMK.Text;

            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]); ;

            TextBox txtEdtINJCVRSN = (TextBox)e.Item.FindControl("txtEdtINJCVRSN");
            oSqlCommand.Parameters.Add("@pINJCVRSN", SqlDbType.Int).Value = 0;//txtEdtINDPVRSN.Text;

            RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
            oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = cboEdtINYSCODE.SelectedValue;

            oSqlCommand.Parameters.Add("@pINJCCODE", SqlDbType.Int).Direction = ParameterDirection.Output;
            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;

            oSqlCommand.Connection.Open();
            oSqlCommand.ExecuteNonQuery();

            oRadGrid.CurrentPageIndex = Convert.ToInt32(Session["CurrentPageIndex"]);
            oRadGrid.Rebind();

            strDivMessage = "Job Code (" + oSqlCommand.Parameters["@pINJCCODE"].Value.ToString() + ") along with Name (" + cboEdtVCPCDESC.Text + ") has been added successfully!";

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
        SqlCommand oSqlCommand = new SqlCommand("spJcardEdit", oSqlConnection);
        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {
            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);

            TextBox txtEdtINJCCODE = (TextBox)e.Item.FindControl("txtEdtINJCCODE");
            oSqlCommand.Parameters.Add("@pINJCCODE", SqlDbType.Int).Value = txtEdtINJCCODE.Text;

            RadComboBox cboEdtVCMCNAME = (RadComboBox)e.Item.FindControl("cboEdtVCMCNAME");
            oSqlCommand.Parameters.Add("@pINMCCODE", SqlDbType.Int).Value = cboEdtVCMCNAME.SelectedValue;

            RadComboBox cboEdtVCVNNAME = (RadComboBox)e.Item.FindControl("cboEdtVCVNNAME");
            oSqlCommand.Parameters.Add("@pINVNCODE", SqlDbType.Int).Value = cboEdtVCVNNAME.SelectedValue;

            RadComboBox cboEdtVCICNMBR = (RadComboBox)e.Item.FindControl("cboEdtVCICNMBR");
            oSqlCommand.Parameters.Add("@pINICCODE", SqlDbType.Int).Value = cboEdtVCICNMBR.SelectedValue;

            TextBox txtEdtVCJCCOMP = (TextBox)e.Item.FindControl("txtEdtVCJCCOMP");
            oSqlCommand.Parameters.Add("@pVCJCCOMP", SqlDbType.VarChar).Value = txtEdtVCJCCOMP.Text;

            RadComboBox cboEdtVCPCDESC = (RadComboBox)e.Item.FindControl("cboEdtVCPCDESC");
            oSqlCommand.Parameters.Add("@pINPCCODE", SqlDbType.Int).Value = cboEdtVCPCDESC.SelectedValue;

            TextBox txtEdtVCJCPSIZ = (TextBox)e.Item.FindControl("txtEdtVCJCPSIZ");
            oSqlCommand.Parameters.Add("@pVCJCPSIZ", SqlDbType.VarChar).Value = txtEdtVCJCPSIZ.Text;

            TextBox txtEdtMNJCPQTY = (TextBox)e.Item.FindControl("txtEdtMNJCPQTY");
            oSqlCommand.Parameters.Add("@pMNJCPQTY", SqlDbType.VarChar).Value = txtEdtMNJCPQTY.Text;

            TextBox txtEdtVCJCSSIZ = (TextBox)e.Item.FindControl("txtEdtVCJCSSIZ");
            oSqlCommand.Parameters.Add("@pVCJCSSIZ", SqlDbType.VarChar).Value = txtEdtVCJCSSIZ.Text;

            TextBox txtEdtMNJCSQTY = (TextBox)e.Item.FindControl("txtEdtMNJCSQTY");
            oSqlCommand.Parameters.Add("@pMNJCSQTY", SqlDbType.VarChar).Value = Convert.ToDouble(txtEdtMNJCSQTY.Text);

            TextBox txtEdtMNJCSBQT = (TextBox)e.Item.FindControl("txtEdtMNJCSBQT");
            oSqlCommand.Parameters.Add("@pMNJCSBQT", SqlDbType.VarChar).Value = txtEdtMNJCSBQT.Text;

            TextBox txtEdtINJCCOLR = (TextBox)e.Item.FindControl("txtEdtINJCCOLR");
            oSqlCommand.Parameters.Add("@pINJCCOLR", SqlDbType.VarChar).Value = txtEdtINJCCOLR.Text;

            TextBox txtEdtINJCSIDE = (TextBox)e.Item.FindControl("txtEdtINJCSIDE");
            oSqlCommand.Parameters.Add("@pINJCSIDE", SqlDbType.VarChar).Value = txtEdtINJCSIDE.Text;

            TextBox txtEdtMNJCIMPR = (TextBox)e.Item.FindControl("txtEdtMNJCIMPR");
            oSqlCommand.Parameters.Add("@pMNJCIMPR", SqlDbType.VarChar).Value = txtEdtMNJCIMPR.Text;

            TextBox txtEdtMNJCRATE = (TextBox)e.Item.FindControl("txtEdtMNJCRATE");
            oSqlCommand.Parameters.Add("@pMNJCRATE", SqlDbType.VarChar).Value = txtEdtMNJCRATE.Text;

            RadDatePicker rdpEdtDTJCDATE = (RadDatePicker)e.Item.FindControl("rdpEdtDTJCDATE");
            oSqlCommand.Parameters.Add("@pDTJCDATE", SqlDbType.DateTime).Value = rdpEdtDTJCDATE.DbSelectedDate;

            TextBox txtEdtDTJCSDAT = (TextBox)e.Item.FindControl("txtEdtDTJCSDAT");
            oSqlCommand.Parameters.Add("@pDTJCSDAT", SqlDbType.VarChar).Value = txtEdtDTJCSDAT.Text;

            TextBox txtEdtDTJCEDAT = (TextBox)e.Item.FindControl("txtEdtDTJCEDAT");
            oSqlCommand.Parameters.Add("@pDTJCEDAT", SqlDbType.VarChar).Value = txtEdtDTJCEDAT.Text;

            TextBox txtEdtINJCMKR1 = (TextBox)e.Item.FindControl("txtEdtINJCMKR1");
            oSqlCommand.Parameters.Add("@pINJCMKR1", SqlDbType.VarChar).Value = txtEdtINJCMKR1.Text;

            TextBox txtEdtINJCMKR2 = (TextBox)e.Item.FindControl("txtEdtINJCMKR2");
            oSqlCommand.Parameters.Add("@pINJCMKR2", SqlDbType.VarChar).Value = txtEdtINJCMKR2.Text;

            //RadDatePicker rdpEdtDTJCSDAT = (RadDatePicker)e.Item.FindControl("rdpEdtDTJCSDAT");
            //oSqlCommand.Parameters.Add("@pDTJCSDAT", SqlDbType.DateTime).Value = rdpEdtDTJCSDAT.DbSelectedDate;

            //RadDatePicker rdpEdtDTJCEDAT = (RadDatePicker)e.Item.FindControl("rdpEdtDTJCEDAT");
            //oSqlCommand.Parameters.Add("@pDTJCEDAT", SqlDbType.DateTime).Value = rdpEdtDTJCEDAT.DbSelectedDate;

            TextBox txtEdtVCJCCSIZ = (TextBox)e.Item.FindControl("txtEdtVCJCCSIZ");
            oSqlCommand.Parameters.Add("@pVCJCCSIZ", SqlDbType.VarChar).Value = txtEdtVCJCCSIZ.Text;

            TextBox txtEdtMNJCCAMT = (TextBox)e.Item.FindControl("txtEdtMNJCCAMT");
            oSqlCommand.Parameters.Add("@pMNJCCAMT", SqlDbType.VarChar).Value = txtEdtMNJCCAMT.Text;

            TextBox txtEdtMNJCPAMT = (TextBox)e.Item.FindControl("txtEdtMNJCPAMT");
            oSqlCommand.Parameters.Add("@pMNJCPAMT", SqlDbType.VarChar).Value = txtEdtMNJCPAMT.Text;

            TextBox txtEdtMNJCDAMT = (TextBox)e.Item.FindControl("txtEdtMNJCDAMT");
            oSqlCommand.Parameters.Add("@pMNJCDAMT", SqlDbType.VarChar).Value = txtEdtMNJCDAMT.Text;

            TextBox txtEdtMNJCSAMT = (TextBox)e.Item.FindControl("txtEdtMNJCSAMT");
            oSqlCommand.Parameters.Add("@pMNJCSAMT", SqlDbType.VarChar).Value = txtEdtMNJCSAMT.Text;

            TextBox txtEdtMNJCUAMT = (TextBox)e.Item.FindControl("txtEdtMNJCUAMT");
            oSqlCommand.Parameters.Add("@pMNJCUAMT", SqlDbType.VarChar).Value = txtEdtMNJCUAMT.Text;

            TextBox txtEdtMNJCLAMT = (TextBox)e.Item.FindControl("txtEdtMNJCLAMT");
            oSqlCommand.Parameters.Add("@pMNJCLAMT", SqlDbType.VarChar).Value = txtEdtMNJCLAMT.Text;

            TextBox txtEdtMNJCTAMT = (TextBox)e.Item.FindControl("txtEdtMNJCTAMT");
            oSqlCommand.Parameters.Add("@pMNJCTAMT", SqlDbType.VarChar).Value = txtEdtMNJCTAMT.Text;

            //TextBox txtEdtMNJCAMNT = (TextBox)e.Item.FindControl("txtEdtMNJCAMNT");
            //oSqlCommand.Parameters.Add("@pMNJCAMNT", SqlDbType.VarChar).Value = txtEdtMNJCAMNT.Text;

            TextBox txtEdtVCJCREMK = (TextBox)e.Item.FindControl("txtEdtVCJCREMK");
            oSqlCommand.Parameters.Add("@pVCJCREMK", SqlDbType.VarChar).Value = txtEdtVCJCREMK.Text;

            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]); ;

            TextBox txtEdtINJCVRSN = (TextBox)e.Item.FindControl("txtEdtINJCVRSN");
            oSqlCommand.Parameters.Add("@pINJCVRSN", SqlDbType.Int).Value = txtEdtINJCVRSN.Text;

            RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
            oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = cboEdtINYSCODE.SelectedValue;

            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;


            oSqlCommand.Connection.Open();
            oSqlCommand.ExecuteNonQuery();

            strDivMessage = "Job Code (" + oSqlCommand.Parameters["@pINJCCODE"].Value.ToString() + ") along with Name (" + cboEdtVCPCDESC.Text + ") has been updated successfully!";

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

    protected DataTable productCombo()
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oAcchdSqlCommand = new SqlCommand("spPrjobCombo", oSqlConnection);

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


    protected DataTable machineCombo()
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oSqlCommand = new SqlCommand("spMachnCombo", oSqlConnection);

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

    protected DataTable invoiceCombo()
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oSqlCommand = new SqlCommand("spInvceJobCombo", oSqlConnection);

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