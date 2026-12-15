using System;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Configuration;
using OFHMS.Classes;
using System.Web.UI.WebControls;
using MyEnums;

public partial class UC_SpecialJournal : System.Web.UI.UserControl
{
        #region Page Variables
            // Variables for RadComoBox Selected Value
            protected string strAccountCode;
            protected string strVoucherTypeCode;
            protected string strCostCenterCode;
            protected string strDepartmentCode;
            protected string strVendorCode;
            protected string strServiceCode;
            protected string strStatus;
            protected bool isError = false;
            protected bool isInsertClicked = false;


            // Div Message String & Others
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
                if (AuthenticateUser(Convert.ToInt32(Session["@pINUSCODE"]), Convert.ToInt32(Session["@pINAMCODE"]), Objects.SPJNL, Operations.VIEW) == ErrCode.INSUFFICINT_PRIVILGES)
                {
                    return;
                }

                rdpFrom.SelectedDate = System.DateTime.Now.AddDays(-180);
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
            SqlCommand oSqlCommand = new SqlCommand("spSpjnlGrid", oSqlConnection);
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

        protected void oRadGrid_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditFormItem && e.Item.IsInEditMode)
            {
                ///////////////////////////////////
                //set focus to first ediatble field
                ///////////////////////////////////

                RadDatePicker rdpEdtDTSJENTD = (RadDatePicker)e.Item.FindControl("rdpEdtDTSJENTD");
                rdpEdtDTSJENTD.Focus();

                //if (isInsertClicked == true)
                //{
                //    RadDatePicker rdpEdtDTSJENTD = (RadDatePicker)e.Item.FindControl("rdpEdtDTSJENTD");
                //    rdpEdtDTSJENTD.Focus();
                //}
                //else
                //{
                //    RadComboBox cboEdtVCVTDESC = (RadComboBox)e.Item.FindControl("cboEdtVCVTDESC");
                //    cboEdtVCVTDESC.Focus();
                //}
            }
        }

        protected void oRadGrid_ItemDataBound(object sender, GridItemEventArgs e)
        {

            // Get RadGrid GridBoundColumn for setting values in edited fields (initial values to comobo before update)
            if (e.Item is GridDataItem)
            {
                strVoucherTypeCode = ((GridDataItem)e.Item)["VoucherTypeCode"].Text;
                strCostCenterCode = ((GridDataItem)e.Item)["CostCenterCode"].Text;
                strDepartmentCode = ((GridDataItem)e.Item)["DepartmentCode"].Text;
                strAccountCode = ((GridDataItem)e.Item)["AccountCode"].Text;
                strVendorCode = ((GridDataItem)e.Item)["VendorCode"].Text;
                strServiceCode = ((GridDataItem)e.Item)["ServiceCode"].Text;
                strStatus = ((GridDataItem)e.Item)["Status"].Text;
            }

            // Initialize RadComboBox alongwith selected value //myInt = (<condition> ? <true value> : <false value>)
            if ((e.Item is GridEditFormItem) && (e.Item.IsInEditMode))
            {
                GridEditFormItem oGridEditFormItem = (GridEditFormItem)e.Item;

                #region Combos initialization
                RadComboBox cboEdtVCVTDESC = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCVTDESC");
                cboEdtVCVTDESC.DataSource = voucherTypeCombo(); // for new combo method name, selected value variable name to be changed
                cboEdtVCVTDESC.DataValueField = "INVTCODE";
                cboEdtVCVTDESC.DataTextField = "VCVTDESC";
                // in case update mode
                if (isInsertClicked == false) 
                {
                    if (cboEdtVCVTDESC.SelectedValue == "") 
                        cboEdtVCVTDESC.Items.Insert(0, new RadComboBoxItem("None", "0"));

                    cboEdtVCVTDESC.DataBind();
                    cboEdtVCVTDESC.SelectedValue = strVoucherTypeCode;
                }
                
                //cboEdtVCVTDESC.SelectedValue = (isInsertClicked == false) ? strVoucherTypeCode : "0";
                
                // in case insert mode
                if (isInsertClicked == true) 
                { 
                    cboEdtVCVTDESC.DataBind();
                    cboEdtVCVTDESC.Items.Insert(0, new RadComboBoxItem("None", "0"));
                }

                RadComboBox cboEdtVCCCDESC = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCCCDESC");
                cboEdtVCCCDESC.DataSource = costCenterCombo();
                cboEdtVCCCDESC.DataValueField = "INCCCODE";
                cboEdtVCCCDESC.DataTextField = "VCCCDESC";

                // in case update mode
                if (isInsertClicked == false)
                {
                    cboEdtVCCCDESC.SelectedValue = strCostCenterCode;
                }

                cboEdtVCCCDESC.DataBind();

                RadComboBox cboEdtVCDPDESC = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCDPDESC");
                cboEdtVCDPDESC.DataSource = departmentCombo();
                cboEdtVCDPDESC.DataValueField = "INDPCODE";
                cboEdtVCDPDESC.DataTextField = "VCDPDESC";
                // in case update mode
                if (isInsertClicked == false) { cboEdtVCDPDESC.SelectedValue = strDepartmentCode; }
                cboEdtVCDPDESC.DataBind();
                // in case insert mode
                if (isInsertClicked == true) { cboEdtVCDPDESC.Items.Insert(0, new RadComboBoxItem("None", "0")); }

                RadComboBox cboEdtVCACNAME = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCACNAME");
                cboEdtVCACNAME.DataSource = accountCombo();
                cboEdtVCACNAME.DataValueField = "INACCODE";
                cboEdtVCACNAME.DataTextField = "VCACNAME";
                // in case update mode
                if (isInsertClicked == false) { cboEdtVCACNAME.SelectedValue = strAccountCode; }
                cboEdtVCACNAME.DataBind();
                // in case insert mode
                if (isInsertClicked == true) { cboEdtVCACNAME.Items.Insert(0, new RadComboBoxItem("None", "0")); }

                RadComboBox cboEdtVCVNNAME = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCVNNAME");
                cboEdtVCVNNAME.DataSource = vendorCombo();
                cboEdtVCVNNAME.DataValueField = "INVNCODE";
                cboEdtVCVNNAME.DataTextField = "VCVNNAME";
                // in case update mode
                if (isInsertClicked == false) { cboEdtVCVNNAME.SelectedValue = strVendorCode; }
                cboEdtVCVNNAME.DataBind();
                // in case insert mode
                if (isInsertClicked == true) { cboEdtVCVNNAME.Items.Insert(0, new RadComboBoxItem("None", "0")); }

                RadComboBox cboEdtVCAMDESC = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCAMDESC");
                cboEdtVCAMDESC.DataSource = serviceCombo();
                cboEdtVCAMDESC.DataValueField = "INAMCODE";
                cboEdtVCAMDESC.DataTextField = "VCAMDESC";
                // in case update mode
                if (isInsertClicked == false) { cboEdtVCAMDESC.SelectedValue = strServiceCode; }
                cboEdtVCAMDESC.DataBind();
                // in case insert mode
                if (isInsertClicked == true) { cboEdtVCAMDESC.Items.Insert(0, new RadComboBoxItem("None", "0")); }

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

                    TextBox txtEdtMNSJAMNT = (TextBox)e.Item.FindControl("txtEdtMNSJAMNT");
                    txtEdtMNSJAMNT.Enabled = false;

                    cboEdtVCVTDESC.Enabled = false;

                    cboEdtVCCCDESC.Enabled = false;

                    cboEdtVCAMDESC.Enabled = true;

                    cboEdtINYSCODE.Enabled = true;

                    CompareValidator ocvcboEdtVCVTDESC = (CompareValidator)e.Item.FindControl("cvcboEdtVCVTDESC");
                    ocvcboEdtVCVTDESC.ValueToCompare = "None";

                    //CompareValidator ocvcboEdtVCCCDESC = (CompareValidator)e.Item.FindControl("cvcboEdtVCCCDESC");
                    //ocvcboEdtVCCCDESC.ValueToCompare = "None";

                    CompareValidator ocvcboEdtVCAMDESC = (CompareValidator)e.Item.FindControl("cvcboEdtVCAMDESC");
                    ocvcboEdtVCAMDESC.ValueToCompare = "None";

                    RadDatePicker rdpEdtDTSJENTD = (RadDatePicker)e.Item.FindControl("rdpEdtDTSJENTD");
                    Label lblDTSJENTD = (Label)e.Item.FindControl("lblDTSJENTD");

                    if(lblDTSJENTD.Text != "")
                        rdpEdtDTSJENTD.SelectedDate = Convert.ToDateTime(lblDTSJENTD.Text);

                }
            #endregion

            #region validations before inserting a record

                //cboEdtVCVTDESC.Focus();

                if (isInsertClicked == true)
                {
                    RadDatePicker rdpEdtDTSJENTD = (RadDatePicker)e.Item.FindControl("rdpEdtDTSJENTD");
                    if (rdpEdtDTSJENTD.SelectedDate == null)
                    {
                        rdpEdtDTSJENTD.SelectedDate = System.DateTime.Now;
                    }

                    RadDatePicker rdpEdtDTSJDUED = (RadDatePicker)e.Item.FindControl("rdpEdtDTSJDUED");
                    if (rdpEdtDTSJDUED.SelectedDate == null)
                    {
                        rdpEdtDTSJDUED.SelectedDate = System.DateTime.Now.AddDays(30);
                    }

                    TextBox txtEdtMNSJAMNT = (TextBox)e.Item.FindControl("txtEdtMNSJAMNT");
                    if (txtEdtMNSJAMNT.Text == "0" || txtEdtMNSJAMNT.Text == "")
                    {
                        txtEdtMNSJAMNT.Text = "";
                        RequiredFieldValidator orfvtxtEdtMNSJAMNT = (RequiredFieldValidator)e.Item.FindControl("rfvtxtEdtMNSJAMNT");
                        orfvtxtEdtMNSJAMNT.ErrorMessage = "The Amount must be greater then zero";
                    }

                }

                #endregion

        }
    }

        protected void oRadGrid_InsertCommand(object source, GridCommandEventArgs e)
        {
            //ramUC.Alert("Insert triggerred");
            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oSqlCommand = new SqlCommand("spSpjnlAdd", oSqlConnection);
            oSqlCommand.CommandType = CommandType.StoredProcedure;
            
            try
            {

                oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);

                RadDatePicker rdpEdtDTSJENTD = (RadDatePicker)e.Item.FindControl("rdpEdtDTSJENTD");
                oSqlCommand.Parameters.Add("@pDTSJENTD", SqlDbType.DateTime).Value = rdpEdtDTSJENTD.SelectedDate;

                //oSqlCommand.Parameters.Add("@pDTSJENTD", SqlDbType.VarChar).Value = System.DateTime.Now;

                RadComboBox cboEdtVCVNNAME = (RadComboBox)e.Item.FindControl("cboEdtVCVNNAME");
                oSqlCommand.Parameters.Add("@pINVNCODE", SqlDbType.Int).Value = cboEdtVCVNNAME.SelectedValue;

                TextBox txtEdtMNSJAMNT = (TextBox)e.Item.FindControl("txtEdtMNSJAMNT");
                oSqlCommand.Parameters.Add("@pMNSJAMNT", SqlDbType.Money).Value = txtEdtMNSJAMNT.Text;

                RadDatePicker rdpEdtDTSJDUED = (RadDatePicker)e.Item.FindControl("rdpEdtDTSJDUED");
                oSqlCommand.Parameters.Add("@pDTSJDUED", SqlDbType.DateTime).Value = rdpEdtDTSJDUED.SelectedDate;

                //TextBox txtEdtMNSJPAID = (TextBox)e.Item.FindControl("txtEdtMNSJPAID");
                //oSqlCommand.Parameters.Add("@pMNSJPAID", SqlDbType.Money).Value = txtEdtMNSJPAID.Text;

                //TextBox txtEdtDTSJPDAT = (TextBox)e.Item.FindControl("txtEdtDTSJPDAT");
                //oSqlCommand.Parameters.Add("@pDTSJPDAT", SqlDbType.VarChar).Value = txtEdtDTSJPDAT.Text;

                TextBox txtEdtVCSJINVC = (TextBox)e.Item.FindControl("txtEdtVCSJINVC");
                oSqlCommand.Parameters.Add("@pVCSJINVC", SqlDbType.VarChar).Value = txtEdtVCSJINVC.Text;

                RadComboBox cboEdtVCDPDESC = (RadComboBox)e.Item.FindControl("cboEdtVCDPDESC");
                oSqlCommand.Parameters.Add("@pINDPCODE", SqlDbType.Int).Value = cboEdtVCDPDESC.SelectedValue;

                RadComboBox cboEdtVCACNAME = (RadComboBox)e.Item.FindControl("cboEdtVCACNAME");
                oSqlCommand.Parameters.Add("@pINACCODE", SqlDbType.Int).Value = cboEdtVCACNAME.SelectedValue;

                TextBox txtEdtVCSJDESC = (TextBox)e.Item.FindControl("txtEdtVCSJDESC");
                oSqlCommand.Parameters.Add("@pVCSJDESC", SqlDbType.VarChar).Value = txtEdtVCSJDESC.Text;

                RadComboBox cboEdtVCVTDESC = (RadComboBox)e.Item.FindControl("cboEdtVCVTDESC");
                oSqlCommand.Parameters.Add("@pINVTCODE", SqlDbType.Int).Value = cboEdtVCVTDESC.SelectedValue;

                RadComboBox cboEdtVCCCDESC = (RadComboBox)e.Item.FindControl("cboEdtVCCCDESC");
                oSqlCommand.Parameters.Add("@pINCCCODE", SqlDbType.Int).Value = cboEdtVCCCDESC.SelectedValue;

                RadComboBox cboEdtVCAMDESC = (RadComboBox)e.Item.FindControl("cboEdtVCAMDESC");
                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = 10; // cboEdtVCAMDESC.SelectedValue;

                RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
                oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = cboEdtINYSCODE.SelectedValue;

                oSqlCommand.Parameters.Add("@pINSJVRSN", SqlDbType.Int).Value = 0; // lblINSJVRSN.Text;
                oSqlCommand.Parameters.Add("@pINSJCODE", SqlDbType.Int).Direction = ParameterDirection.Output;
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
                else if (Convert.ToInt32(oSqlCommand.Parameters["@pRetVal"].Value) == Convert.ToInt32(ErrCode.INSUFFICIENT_FUND))
                {
                    strDivMessage = "Insufficient Fund!";
                    Common.setMessage(divMsg, strDivMessage, true);
                    return;
                }
                else if (Convert.ToInt32(oSqlCommand.Parameters["@pRetVal"].Value) == Convert.ToInt32(ErrCode.LIAB_PAYMENT_SHOULD_BE_LESS_THAN_BALANCE))
                {
                    strDivMessage = "At the time of Payment Liability, the paid amount should be less the Vendor Balance Amount";
                    Common.setMessage(divMsg, strDivMessage, true);
                    return;
                }
                else if (Convert.ToInt32(oSqlCommand.Parameters["@pRetVal"].Value) == Convert.ToInt32(ErrCode.INAPPROPRIATE_LIAB_CREATION_PARAM))
                {
                    strDivMessage = "To create Liability, VT : Debit, CC : None, Account : Any Expense Account";
                    Common.setMessage(divMsg, strDivMessage, true);
                    return;
                }
                else if (Convert.ToInt32(oSqlCommand.Parameters["@pRetVal"].Value) == Convert.ToInt32(ErrCode.INAPPROPRIATE_LIAB_PAYMENT_PARAM))
                {
                    strDivMessage = "To pay Liability, VT : Credit, CC : Other than None, Account : Cash or Bank";
                    Common.setMessage(divMsg, strDivMessage, true);
                    return;
                }
                else if (Convert.ToInt32(oSqlCommand.Parameters["@pRetVal"].Value) == Convert.ToInt32(ErrCode.USER_LOG_FAILURE))
                {
                    strDivMessage = "User Log Failure!";
                    Common.setMessage(divMsg, strDivMessage, true);
                    return;
                }

                strDivMessage = "Liability Code (" + oSqlCommand.Parameters["@pINSJCODE"].Value.ToString() + ") has been added successfully!";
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
            //ramUC.Alert("Update triggerred");
            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oSqlCommand = new SqlCommand("spSpjnlEdit", oSqlConnection);
            oSqlCommand.CommandType = CommandType.StoredProcedure;

            try
            {
                oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);

                Label lblINSJCODE = (Label)e.Item.FindControl("lblINSJCODE");
                oSqlCommand.Parameters.Add("@pINSJCODE", SqlDbType.Int).Value = lblINSJCODE.Text;

                //Label lblDTSJENTD = (Label)e.Item.FindControl("lblDTSJENTD");
                //oSqlCommand.Parameters.Add("@pDTSJENTD", SqlDbType.VarChar).Value = lblDTSJENTD.Text;

                RadDatePicker rdpEdtDTSJENTD = (RadDatePicker)e.Item.FindControl("rdpEdtDTSJENTD");
                oSqlCommand.Parameters.Add("@pDTSJENTD", SqlDbType.VarChar).Value = rdpEdtDTSJENTD.SelectedDate;

                RadComboBox cboEdtVCVNNAME = (RadComboBox)e.Item.FindControl("cboEdtVCVNNAME");
                oSqlCommand.Parameters.Add("@pINVNCODE", SqlDbType.Int).Value = cboEdtVCVNNAME.SelectedValue;

                TextBox txtEdtMNSJAMNT = (TextBox)e.Item.FindControl("txtEdtMNSJAMNT");
                oSqlCommand.Parameters.Add("@pMNSJAMNT", SqlDbType.Money).Value = txtEdtMNSJAMNT.Text;

                RadDatePicker rdpEdtDTSJDUED = (RadDatePicker)e.Item.FindControl("rdpEdtDTSJDUED");
                oSqlCommand.Parameters.Add("@pDTSJDUED", SqlDbType.VarChar).Value = rdpEdtDTSJDUED.SelectedDate;

                //TextBox txtEdtMNSJPAID = (TextBox)e.Item.FindControl("txtEdtMNSJPAID");
                //oSqlCommand.Parameters.Add("@pMNSJPAID", SqlDbType.Money).Value = txtEdtMNSJPAID.Text;

                //TextBox txtEdtDTSJPDAT = (TextBox)e.Item.FindControl("txtEdtDTSJPDAT");
                //oSqlCommand.Parameters.Add("@pDTSJPDAT", SqlDbType.VarChar).Value = txtEdtDTSJPDAT.Text;

                TextBox txtEdtVCSJINVC = (TextBox)e.Item.FindControl("txtEdtVCSJINVC");
                oSqlCommand.Parameters.Add("@pVCSJINVC", SqlDbType.VarChar).Value = txtEdtVCSJINVC.Text;

                RadComboBox cboEdtVCDPDESC = (RadComboBox)e.Item.FindControl("cboEdtVCDPDESC");
                oSqlCommand.Parameters.Add("@pINDPCODE", SqlDbType.Int).Value = cboEdtVCDPDESC.SelectedValue;

                RadComboBox cboEdtVCACNAME = (RadComboBox)e.Item.FindControl("cboEdtVCACNAME");
                oSqlCommand.Parameters.Add("@pINACCODE", SqlDbType.Int).Value = cboEdtVCACNAME.SelectedValue;

                TextBox txtEdtVCSJDESC = (TextBox)e.Item.FindControl("txtEdtVCSJDESC");
                oSqlCommand.Parameters.Add("@pVCSJDESC", SqlDbType.VarChar).Value = txtEdtVCSJDESC.Text;

                RadComboBox cboEdtVCVTDESC = (RadComboBox)e.Item.FindControl("cboEdtVCVTDESC");
                oSqlCommand.Parameters.Add("@pINVTCODE", SqlDbType.Int).Value = cboEdtVCVTDESC.SelectedValue;

                RadComboBox cboEdtVCCCDESC = (RadComboBox)e.Item.FindControl("cboEdtVCCCDESC");
                oSqlCommand.Parameters.Add("@pINCCCODE", SqlDbType.Int).Value = cboEdtVCCCDESC.SelectedValue;

                RadComboBox cboEdtVCAMDESC = (RadComboBox)e.Item.FindControl("cboEdtVCAMDESC");
                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = cboEdtVCAMDESC.SelectedValue;

                RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
                oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = cboEdtINYSCODE.SelectedValue;

                Label lblINSJVRSN = (Label)e.Item.FindControl("lblINSJVRSN");
                oSqlCommand.Parameters.Add("@pINSJVRSN", SqlDbType.Int).Value = lblINSJVRSN.Text;

                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;

                oSqlCommand.Connection.Open();
                oSqlCommand.ExecuteNonQuery();

                oSqlCommand.Connection.Close();
                oSqlCommand.Connection.Dispose();

                oRadGrid.CurrentPageIndex = Convert.ToInt32(Session["CurrentPageIndex"]);

                oRadGrid.Rebind();

                if (Convert.ToInt32(oSqlCommand.Parameters["@pRetVal"].Value) == Convert.ToInt32(ErrCode.USER_LOG_FAILURE))
                {
                    strDivMessage = "User Log Failure!";
                    Common.setMessage(divMsg, strDivMessage, true);
                    return;
                }

                strDivMessage = "Liability Code (" + lblINSJCODE.Text + ") has been updated successfully!";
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
            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oSqlCommand = new SqlCommand("spAcchdDelete1", oSqlConnection);
            oSqlCommand.CommandType = CommandType.StoredProcedure;

            try
            {

                //oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);


                oSqlCommand.Parameters.Add("@pINACCODE", SqlDbType.Int).Value = e.Item.OwnerTableView.DataKeyValues[e.Item.ItemIndex]["INACCODE"];
                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;


                oSqlCommand.Connection.Open();
                oSqlCommand.ExecuteNonQuery();

                strDivMessage = "Account Code (" + oSqlCommand.Parameters["@pINACCODE"].Value.ToString() + ") along with Name (" + strAccountName + ") has been deleted successfully!";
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
            this.Page.LoadComplete += new EventHandler(redirect);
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
                        ID = Convert.ToInt32(item.GetDataKeyValue("INTRCODE"));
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
                    RedirectTo = Constants.UCNAME_VOCHR;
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

        protected DataTable voucherTypeCombo()
        {
            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oSqlCommand = new SqlCommand("spVctypSpjnlCombo", oSqlConnection);

            oSqlCommand.CommandType = CommandType.StoredProcedure;
            oSqlCommand.Connection.Open();

            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;

            SqlDataAdapter oSqlDataAdapter = new SqlDataAdapter(oSqlCommand);

            DataTable oDataTable = new DataTable();
            oSqlDataAdapter.Fill(oDataTable);

            oSqlCommand.Connection.Close();
            oSqlCommand.Connection.Dispose();

            return oDataTable;
        }

        protected DataTable accountCombo()
        {
            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oTransSqlCommand = new SqlCommand("spAcchdPayCombo", oSqlConnection);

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

        protected DataTable costCenterCombo()
        {
            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oTransSqlCommand = new SqlCommand("spCstcnCombo", oSqlConnection);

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

        protected DataTable vendorCombo()
        {
            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oSpjnlSqlCommand = new SqlCommand("spVendorPayCombo", oSqlConnection);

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

        protected DataTable serviceCombo()
        {
            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oSpjnlSqlCommand = new SqlCommand("spAcmstCombo", oSqlConnection);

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

        protected DataTable statusCombo()
        {
            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oTransSqlCommand = new SqlCommand("spYsttsSpjnlCombo", oSqlConnection);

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


