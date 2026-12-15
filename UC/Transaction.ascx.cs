using System;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Configuration;
using OFHMS.Classes;
using System.Web.UI.WebControls;
using MyEnums;

public partial class UC_Transaction : System.Web.UI.UserControl
{
        #region Page Variables
            // Variables for RadComoBox Selected Value
            protected string strAccountCode;
            protected string strVoucherTypeCode;
            protected string strCostCenterCode;
            protected string strDepartmentCode;
            protected string strStatus;
            protected bool isError = false;
            protected bool isInsertClicked = false;


            // Div Message String & Others
            //protected string strDivMessage;
            protected string strAccountName;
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

            if (this.ViewState["IsPostBack"] == null)
            {

                /// <summary>
                /// Checks User's Privileges
                /// </summary>
                if (AuthenticateUser(Convert.ToInt32(Session["@pINUSCODE"]), Convert.ToInt32(Session["@pINAMCODE"]), 
                    Objects.TRANS, Operations.VIEW) == ErrCode.INSUFFICINT_PRIVILGES)
                {
                    return;
                }

                this.Page.LoadComplete += new EventHandler(redirect);


                rdpFrom.SelectedDate = Convert.ToDateTime("7/1/2019"); // System.DateTime.Now.AddDays(-2); 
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
            SqlCommand oSqlCommand = new SqlCommand("spTransGrid", oSqlConnection);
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
            if (AuthenticateUser(Convert.ToInt32(Session["@pINUSCODE"]), Convert.ToInt32(Session["@pINAMCODE"]), 
                Objects.TRANS, Operations.VIEW) == ErrCode.INSUFFICINT_PRIVILGES)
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

                // RadComboBox cboEdtVCVTDESC = (RadComboBox)e.Item.FindControl("cboEdtVCVTDESC");
                // cboEdtVCVTDESC.Focus();

                RadDatePicker rdpDate = (RadDatePicker)e.Item.FindControl("rdpDate");
                rdpDate.Focus();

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
                if (isInsertClicked == false) { cboEdtVCVTDESC.SelectedValue = strVoucherTypeCode; }
                //cboEdtVCVTDESC.SelectedValue = (isInsertClicked == false) ? strVoucherTypeCode : "0";
                cboEdtVCVTDESC.DataBind();
                // in case insert mode
                if (isInsertClicked == true) { cboEdtVCVTDESC.Items.Insert(0, new RadComboBoxItem("None", "0")); }


                RadComboBox cboEdtVCCCDESC = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCCCDESC");
                cboEdtVCCCDESC.DataSource = costCenterCombo();
                cboEdtVCCCDESC.DataValueField = "INCCCODE";
                cboEdtVCCCDESC.DataTextField = "VCCCDESC";
                // in case update mode
                if (isInsertClicked == false) { cboEdtVCCCDESC.SelectedValue = strCostCenterCode; }
                cboEdtVCCCDESC.DataBind();
                // in case insert mode
                if (isInsertClicked == true) { cboEdtVCCCDESC.Items.Insert(0, new RadComboBoxItem("None", "0")); }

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
                    cboEdtVCCCDESC.Enabled = false;
                    cboEdtVCVTDESC.Enabled = false;
                    cboEdtVCDPDESC.Enabled = false;
                    cboEdtVCACNAME.Enabled = false;
                    TextBox txtEdtMNTRAMNT = (TextBox)e.Item.FindControl("txtEdtMNTRAMNT");
                    txtEdtMNTRAMNT.Enabled = false;

                    RadDatePicker rdpDate = (RadDatePicker)e.Item.FindControl("rdpDate");
                    Label lblDTTRDATE = (Label)e.Item.FindControl("lblDTTRDATE");

                    if (lblDTTRDATE.Text != "")
                        rdpDate.SelectedDate = Convert.ToDateTime(lblDTTRDATE.Text);

                    //rdpDate.Enabled = false;

            }
                #endregion

                #region validations before inserting a record
                if (isInsertClicked == true)
                {
                    TextBox txtEdtMNTRAMNT = (TextBox)e.Item.FindControl("txtEdtMNTRAMNT");
                    if (txtEdtMNTRAMNT.Text == "0" || txtEdtMNTRAMNT.Text == "")
                    {
                        txtEdtMNTRAMNT.Text = "";
                        RequiredFieldValidator orfvtxtEdtMNTRAMNT = (RequiredFieldValidator)e.Item.FindControl("rfvtxtEdtMNTRAMNT");
                        orfvtxtEdtMNTRAMNT.ErrorMessage = "The Amount must be greater then zero";
                    }
                }
                #endregion

            }
        }

        protected void oRadGrid_InsertCommand(object source, GridCommandEventArgs e)
        {
            //ramUC.Alert("Insert triggerred");
            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oSqlCommand = new SqlCommand("spTransAdd", oSqlConnection);
            oSqlCommand.CommandType = CommandType.StoredProcedure;

            try
            {

                oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);

                RadComboBox cboEdtVCVTDESC = (RadComboBox)e.Item.FindControl("cboEdtVCVTDESC");
                oSqlCommand.Parameters.Add("@pINVTCODE", SqlDbType.Int).Value = cboEdtVCVTDESC.SelectedValue;

                Label lblBITRVNMB = (Label)e.Item.FindControl("lblBITRVNMB");
                oSqlCommand.Parameters.Add("@pBITRVNMB", SqlDbType.Int).Value = 0; // lblBITRVNMB.Text;

            // Label lblDTTRDATE = (Label)e.Item.FindControl("lblDTTRDATE");
            // oSqlCommand.Parameters.Add("@pDTTRDATE", SqlDbType.DateTime).Value = System.DateTime.Now; // lblDTTRDATE.Text;

                RadDatePicker rdpDate = (RadDatePicker)e.Item.FindControl("rdpDate");
                oSqlCommand.Parameters.Add("@pDTTRDATE", SqlDbType.DateTime).Value = rdpDate.DbSelectedDate; // lblDTTRDATE.Text;
            
                RadComboBox cboEdtVCACNAME = (RadComboBox)e.Item.FindControl("cboEdtVCACNAME");
                oSqlCommand.Parameters.Add("@pINACCODE", SqlDbType.Int).Value = cboEdtVCACNAME.SelectedValue;

                RadComboBox cboEdtVCDPDESC = (RadComboBox)e.Item.FindControl("cboEdtVCDPDESC");
                oSqlCommand.Parameters.Add("@pINDPCODE", SqlDbType.Int).Value = cboEdtVCDPDESC.SelectedValue;

                TextBox txtEdtVCTRTITL = (TextBox)e.Item.FindControl("txtEdtVCTRTITL");
                oSqlCommand.Parameters.Add("@pVCTRTITL", SqlDbType.VarChar).Value = txtEdtVCTRTITL.Text;

                TextBox txtEdtVCTRDESC = (TextBox)e.Item.FindControl("txtEdtVCTRDESC");
                oSqlCommand.Parameters.Add("@pVCTRDESC", SqlDbType.VarChar).Value = txtEdtVCTRDESC.Text;

                TextBox txtEdtMNTRAMNT = (TextBox)e.Item.FindControl("txtEdtMNTRAMNT");
                oSqlCommand.Parameters.Add("@pMNTRAMNT", SqlDbType.VarChar).Value = txtEdtMNTRAMNT.Text;

                RadComboBox cboEdtVCCCDESC = (RadComboBox)e.Item.FindControl("cboEdtVCCCDESC");
                oSqlCommand.Parameters.Add("@pINCCCODE", SqlDbType.Int).Value = cboEdtVCCCDESC.SelectedValue;

                TextBox txtEdtVCTRCHQD = (TextBox)e.Item.FindControl("txtEdtVCTRCHQD");
                oSqlCommand.Parameters.Add("@pVCTRCHQD", SqlDbType.VarChar).Value = txtEdtVCTRCHQD.Text;

                TextBox txtEdtVCTRINVC = (TextBox)e.Item.FindControl("txtEdtVCTRINVC");
                oSqlCommand.Parameters.Add("@pVCTRINVC", SqlDbType.VarChar).Value = txtEdtVCTRINVC.Text;

                Label lblVCTRMNTH = (Label)e.Item.FindControl("lblVCTRMNTH");
                oSqlCommand.Parameters.Add("@pVCTRMNTH", SqlDbType.VarChar).Value = lblVCTRMNTH.Text;

                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);

                oSqlCommand.Parameters.Add("@pINVNCODE", SqlDbType.Int).Value = 0;

                RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
                oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = 10; // cboEdtINYSCODE.SelectedValue;

                Label lblINTRVRSN = (Label)e.Item.FindControl("lblINTRVRSN");
                oSqlCommand.Parameters.Add("@pINTRVRSN", SqlDbType.Int).Value = 0; // lblINTRVRSN.Text;

                oSqlCommand.Parameters.Add("@pINTRCODE", SqlDbType.Int).Direction = ParameterDirection.Output;
                oSqlCommand.Parameters.Add("@pVCTRNMBR", SqlDbType.VarChar, 19).Direction = ParameterDirection.Output;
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
                else if (Convert.ToInt32(oSqlCommand.Parameters["@pRetVal"].Value) == Convert.ToInt32(ErrCode.USER_LOG_FAILURE))
                {
                    strDivMessage = "User Log Failure!";
                    Common.setMessage(divMsg, strDivMessage, true);
                    return;
                }

                strDivMessage = "Transaction Code (" + oSqlCommand.Parameters["@pINTRCODE"].Value.ToString() + ") along with Reference (" + oSqlCommand.Parameters["@pVCTRNMBR"].Value.ToString() + ") has been added successfully!";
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
            SqlCommand oSqlCommand = new SqlCommand("spTransEdit", oSqlConnection);
            oSqlCommand.CommandType = CommandType.StoredProcedure;

            try
            {
                oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);

                Label lblINTRCODE = (Label)e.Item.FindControl("lblINTRCODE");
                oSqlCommand.Parameters.Add("@pINTRCODE", SqlDbType.Int).Value = lblINTRCODE.Text;

                RadComboBox cboEdtVCVTDESC = (RadComboBox)e.Item.FindControl("cboEdtVCVTDESC");
                oSqlCommand.Parameters.Add("@pINVTCODE", SqlDbType.Int).Value = cboEdtVCVTDESC.SelectedValue;

                Label lblVCTRNMBR = (Label)e.Item.FindControl("lblVCTRNMBR");
                oSqlCommand.Parameters.Add("@pVCTRNMBR", SqlDbType.VarChar).Value = lblVCTRNMBR.Text;

                Label lblBITRVNMB = (Label)e.Item.FindControl("lblBITRVNMB");
                oSqlCommand.Parameters.Add("@pBITRVNMB", SqlDbType.Int).Value = lblBITRVNMB.Text;

                //Label lblDTTRDATE = (Label)e.Item.FindControl("lblDTTRDATE");
                //oSqlCommand.Parameters.Add("@pDTTRDATE", SqlDbType.VarChar).Value = lblDTTRDATE.Text;

                RadDatePicker rdpEdtDTTRDATE = (RadDatePicker)e.Item.FindControl("rdpDate");
                oSqlCommand.Parameters.Add("@pDTTRDATE", SqlDbType.VarChar).Value = rdpEdtDTTRDATE.SelectedDate;

                RadComboBox cboEdtVCACNAME = (RadComboBox)e.Item.FindControl("cboEdtVCACNAME");
                oSqlCommand.Parameters.Add("@pINACCODE", SqlDbType.Int).Value = cboEdtVCACNAME.SelectedValue;

                RadComboBox cboEdtVCDPDESC = (RadComboBox)e.Item.FindControl("cboEdtVCDPDESC");
                oSqlCommand.Parameters.Add("@pINDPCODE", SqlDbType.Int).Value = cboEdtVCDPDESC.SelectedValue;

                TextBox txtEdtVCTRTITL = (TextBox)e.Item.FindControl("txtEdtVCTRTITL");
                oSqlCommand.Parameters.Add("@pVCTRTITL", SqlDbType.VarChar).Value = txtEdtVCTRTITL.Text;

                TextBox txtEdtVCTRDESC = (TextBox)e.Item.FindControl("txtEdtVCTRDESC");
                oSqlCommand.Parameters.Add("@pVCTRDESC", SqlDbType.VarChar).Value = txtEdtVCTRDESC.Text;

                TextBox txtEdtMNTRAMNT = (TextBox)e.Item.FindControl("txtEdtMNTRAMNT");
                oSqlCommand.Parameters.Add("@pMNTRAMNT", SqlDbType.VarChar).Value = txtEdtMNTRAMNT.Text;

                RadComboBox cboEdtVCCCDESC = (RadComboBox)e.Item.FindControl("cboEdtVCCCDESC");
                oSqlCommand.Parameters.Add("@pINCCCODE", SqlDbType.Int).Value = cboEdtVCCCDESC.SelectedValue;

                TextBox txtEdtVCTRCHQD = (TextBox)e.Item.FindControl("txtEdtVCTRCHQD");
                oSqlCommand.Parameters.Add("@pVCTRCHQD", SqlDbType.VarChar).Value = txtEdtVCTRCHQD.Text;

                TextBox txtEdtVCTRINVC = (TextBox)e.Item.FindControl("txtEdtVCTRINVC");
                oSqlCommand.Parameters.Add("@pVCTRINVC", SqlDbType.VarChar).Value = txtEdtVCTRINVC.Text;

                Label lblVCTRMNTH = (Label)e.Item.FindControl("lblVCTRMNTH");
                oSqlCommand.Parameters.Add("@pVCTRMNTH", SqlDbType.VarChar).Value = lblVCTRMNTH.Text;

                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);

                oSqlCommand.Parameters.Add("@pINVNCODE", SqlDbType.Int).Value = 0;

                RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
                oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = cboEdtINYSCODE.SelectedValue;

                Label lblINTRVRSN = (Label)e.Item.FindControl("lblINTRVRSN");
                oSqlCommand.Parameters.Add("@pINTRVRSN", SqlDbType.Int).Value = lblINTRVRSN.Text;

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

                strDivMessage = "Transaction Code (" + oSqlCommand.Parameters["@pINTRCODE"].Value.ToString() + ") along with Reference (" + lblVCTRNMBR.Text + ") has been updated successfully!";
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
                    this.Page.LoadComplete += new EventHandler(redirect);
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
            SqlCommand oSqlCommand = new SqlCommand("spVctypCombo", oSqlConnection);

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
            SqlCommand oTransSqlCommand = new SqlCommand("spAcchdTransCombo", oSqlConnection);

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
        //ramUC.Alert("Cancel triggerred");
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


