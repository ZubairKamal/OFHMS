using System;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Configuration;
using OFHMS.Classes;
using System.Web.UI.WebControls;
using MyEnums;

public partial class UC_GeneralJournal : System.Web.UI.UserControl
{
        #region Page Variables
            // Variables for RadComoBox Selected Value
            protected string strDebitCode;
            protected string strCreditCode;
            protected string strDepartmentCode;
            protected string strEntryTypeCode;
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

                rdpFrom.SelectedDate = System.DateTime.Now.AddDays(-200);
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
            SqlCommand oSqlCommand = new SqlCommand("spGjrnlGrid", oSqlConnection);
            SqlDataAdapter oSqlDataAdapter = new SqlDataAdapter();
            DataSet oDataSet = new DataSet();

            oSqlCommand.CommandType = CommandType.StoredProcedure;

            try
            {
                
                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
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

                // RadComboBox cboEdtVCDPDESC = (RadComboBox)e.Item.FindControl("cboEdtVCDPDESC");
                // cboEdtVCDPDESC.Focus();


                RadDatePicker rdpDate = (RadDatePicker)e.Item.FindControl("rdpDate");
                rdpDate.Focus();

        }
    }

        protected void oRadGrid_ItemDataBound(object sender, GridItemEventArgs e)
        {

            // Get RadGrid GridBoundColumn for setting values in edited fields (initial values to comobo before update)
            if (e.Item is GridDataItem)
            {
                strDepartmentCode = ((GridDataItem)e.Item)["DepartmentCode"].Text;
                strDebitCode = ((GridDataItem)e.Item)["DebitCode"].Text;
                strCreditCode = ((GridDataItem)e.Item)["CreditCode"].Text;
                strEntryTypeCode = ((GridDataItem)e.Item)["EntryType"].Text;
                strStatus = ((GridDataItem)e.Item)["Status"].Text;
            }

            // Initialize RadComboBox alongwith selected value //myInt = (<condition> ? <true value> : <false value>)
            if ((e.Item is GridEditFormItem) && (e.Item.IsInEditMode))
            {
                GridEditFormItem oGridEditFormItem = (GridEditFormItem)e.Item;

                #region Combos initialization

                RadComboBox cboEdtVCDPDESC = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCDPDESC");
                cboEdtVCDPDESC.DataSource = departmentCombo();
                cboEdtVCDPDESC.DataValueField = "INDPCODE";
                cboEdtVCDPDESC.DataTextField = "VCDPDESC";
                // in case update mode
                if (isInsertClicked == false) { cboEdtVCDPDESC.SelectedValue = strDepartmentCode; }
                cboEdtVCDPDESC.DataBind();
                // in case insert mode
                if (isInsertClicked == true) { cboEdtVCDPDESC.Items.Insert(0, new RadComboBoxItem("None", "0")); }

                RadComboBox cboEdtVCDRNAME = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCDRNAME");
                cboEdtVCDRNAME.DataSource = accountDrCombo();
                cboEdtVCDRNAME.DataValueField = "INACCODE";
                cboEdtVCDRNAME.DataTextField = "VCACNAME";
                // in case update mode
                if (isInsertClicked == false) { cboEdtVCDRNAME.SelectedValue = strDebitCode; }
                cboEdtVCDRNAME.DataBind();
                // in case insert mode
                if (isInsertClicked == true) { cboEdtVCDRNAME.Items.Insert(0, new RadComboBoxItem("None", "0")); }

                RadComboBox cboEdtVCCRNAME = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCCRNAME");
                cboEdtVCCRNAME.DataSource = accountCrCombo();
                cboEdtVCCRNAME.DataValueField = "INACCODE";
                cboEdtVCCRNAME.DataTextField = "VCACNAME";
                // in case update mode
                if (isInsertClicked == false) { cboEdtVCCRNAME.SelectedValue = strCreditCode; }
                cboEdtVCCRNAME.DataBind();
                // in case insert mode
                if (isInsertClicked == true) { cboEdtVCCRNAME.Items.Insert(0, new RadComboBoxItem("None", "0")); }

                RadComboBox cboEdtVCETNAME = (RadComboBox)oGridEditFormItem.FindControl("cboEdtVCETNAME");
                cboEdtVCETNAME.DataSource = entryTypeCombo();
                cboEdtVCETNAME.DataValueField = "INETCODE";
                cboEdtVCETNAME.DataTextField = "VCETNAME";

                // in case update mode
                if (isInsertClicked == false)
                {
                    if (cboEdtVCETNAME.SelectedValue == "")
                        cboEdtVCETNAME.Items.Insert(0, new RadComboBoxItem("None", "0"));

                    cboEdtVCETNAME.DataBind();
                    cboEdtVCETNAME.SelectedValue = strEntryTypeCode;
                }

                // in case insert mode
                if (isInsertClicked == true)
                {
                    cboEdtVCETNAME.DataBind();
                    cboEdtVCETNAME.Items.Insert(0, new RadComboBoxItem("None", "0"));
                }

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
                    TextBox txtEdtMNGJAMNT = (TextBox)e.Item.FindControl("txtEdtMNGJAMNT");
                    txtEdtMNGJAMNT.Enabled = false;


                    RadDatePicker rdpDate = (RadDatePicker)e.Item.FindControl("rdpDate");
                    Label lblDTGJDATE = (Label)e.Item.FindControl("lblDTGJDATE");
                    if (lblDTGJDATE.Text != "")
                        rdpDate.SelectedDate = Convert.ToDateTime(lblDTGJDATE.Text);

            }
            #endregion

            #region validations before inserting a record
            if (isInsertClicked == true)
                {
                    TextBox txtEdtMNGJAMNT = (TextBox)e.Item.FindControl("txtEdtMNGJAMNT");
                    if (txtEdtMNGJAMNT.Text == "0" || txtEdtMNGJAMNT.Text == "")
                    {
                        txtEdtMNGJAMNT.Text = "";
                        RequiredFieldValidator orfvtxtEdtMNGJAMNT = (RequiredFieldValidator)e.Item.FindControl("rfvtxtEdtMNGJAMNT");
                        orfvtxtEdtMNGJAMNT.ErrorMessage = "The Amount must be greater then zero";
                    }
                }
                #endregion

            }
        }

        protected void oRadGrid_InsertCommand(object source, GridCommandEventArgs e)
        {
            //ramUC.Alert("Insert triggerred");
            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oSqlCommand = new SqlCommand("spGjrnlAdd", oSqlConnection);
            oSqlCommand.CommandType = CommandType.StoredProcedure;

            try
            {

                oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);

                // Label lblDTGJDATE = (Label)e.Item.FindControl("lblDTGJDATE");
                // oSqlCommand.Parameters.Add("@pDTGJDATE", SqlDbType.VarChar).Value = System.DateTime.Now; // lblDTGJDATE.Text;

                RadDatePicker rdpDate = (RadDatePicker)e.Item.FindControl("rdpDate");
                oSqlCommand.Parameters.Add("@pDTGJDATE", SqlDbType.DateTime).Value = rdpDate.DbSelectedDate; // lblDTTRDATE.Text;


            RadComboBox cboEdtVCDRNAME = (RadComboBox)e.Item.FindControl("cboEdtVCDRNAME");
                oSqlCommand.Parameters.Add("@pINDRCODE", SqlDbType.Int).Value = cboEdtVCDRNAME.SelectedValue;

                RadComboBox cboEdtVCCRNAME = (RadComboBox)e.Item.FindControl("cboEdtVCCRNAME");
                oSqlCommand.Parameters.Add("@pINCRCODE", SqlDbType.Int).Value = cboEdtVCCRNAME.SelectedValue;

                RadComboBox cboEdtVCDPDESC = (RadComboBox)e.Item.FindControl("cboEdtVCDPDESC");
                oSqlCommand.Parameters.Add("@pINDPCODE", SqlDbType.Int).Value = cboEdtVCDPDESC.SelectedValue;

                TextBox txtEdtVCGJTITL = (TextBox)e.Item.FindControl("txtEdtVCGJTITL");
                oSqlCommand.Parameters.Add("@pVCGJTITL", SqlDbType.VarChar).Value = txtEdtVCGJTITL.Text;

                TextBox txtEdtVCGJDESC = (TextBox)e.Item.FindControl("txtEdtVCGJDESC");
                oSqlCommand.Parameters.Add("@pVCGJDESC", SqlDbType.VarChar).Value = txtEdtVCGJDESC.Text;

                TextBox txtEdtMNGJAMNT = (TextBox)e.Item.FindControl("txtEdtMNGJAMNT");
                oSqlCommand.Parameters.Add("@pMNGJAMNT", SqlDbType.VarChar).Value = txtEdtMNGJAMNT.Text;

                Label lblVCGJMNTH = (Label)e.Item.FindControl("lblVCGJMNTH");
                oSqlCommand.Parameters.Add("@pVCGJMNTH", SqlDbType.VarChar).Value = lblVCGJMNTH.Text;

                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);

                oSqlCommand.Parameters.Add("@pINVNCODE", SqlDbType.Int).Value = 0;

                RadComboBox cboEdtVCETNAME = (RadComboBox)e.Item.FindControl("cboEdtVCETNAME");
                oSqlCommand.Parameters.Add("@pINETCODE", SqlDbType.Int).Value = cboEdtVCETNAME.SelectedValue;

                oSqlCommand.Parameters.Add("@pVCGJRTYP", SqlDbType.VarChar).Value = "GJ";
                oSqlCommand.Parameters.Add("@pINGJREFR", SqlDbType.Int).Value = 0;

                RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
                oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = cboEdtINYSCODE.SelectedValue;

                Label lblINGJVRSN = (Label)e.Item.FindControl("lblINGJVRSN");
                oSqlCommand.Parameters.Add("@pINGJVRSN", SqlDbType.Int).Value = 0;// lblINGJVRSN.Text;

                oSqlCommand.Parameters.Add("@pVCGJNMBR", SqlDbType.VarChar, 19).Direction = ParameterDirection.Output;
                oSqlCommand.Parameters.Add("@pBIGJVNMB", SqlDbType.BigInt).Direction = ParameterDirection.Output;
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

                strDivMessage = "Journal Voucher Code (" + Convert.ToInt32(oSqlCommand.Parameters["@pBIGJVNMB"].Value) + ") along with Reference (" 
                    + oSqlCommand.Parameters["@pVCGJNMBR"].Value + ") has been added successfully!";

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
            SqlCommand oSqlCommand = new SqlCommand("spGjrnlEdit", oSqlConnection);
            oSqlCommand.CommandType = CommandType.StoredProcedure;

            try
            {
                oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);

                Label lblVCGJNMBR = (Label)e.Item.FindControl("lblVCGJNMBR");
                oSqlCommand.Parameters.Add("@pVCGJNMBR", SqlDbType.VarChar).Value = lblVCGJNMBR.Text;

                Label lblBIGJVNMB = (Label)e.Item.FindControl("lblBIGJVNMB");
                oSqlCommand.Parameters.Add("@pBIGJVNMB", SqlDbType.Int).Value = lblBIGJVNMB.Text;

                //Label lblDTGJDATE = (Label)e.Item.FindControl("lblDTGJDATE");
                //oSqlCommand.Parameters.Add("@pDTGJDATE", SqlDbType.VarChar).Value = lblDTGJDATE.Text;


                RadDatePicker rdpEdtDTGJDATE = (RadDatePicker)e.Item.FindControl("rdpDate");
                oSqlCommand.Parameters.Add("@pDTGJDATE", SqlDbType.VarChar).Value = rdpEdtDTGJDATE.SelectedDate;

                RadComboBox cboEdtVCDRNAME = (RadComboBox)e.Item.FindControl("cboEdtVCDRNAME");
                oSqlCommand.Parameters.Add("@pINDRCODE", SqlDbType.Int).Value = cboEdtVCDRNAME.SelectedValue;

                RadComboBox cboEdtVCCRNAME = (RadComboBox)e.Item.FindControl("cboEdtVCCRNAME");
                oSqlCommand.Parameters.Add("@pINCRCODE", SqlDbType.Int).Value = cboEdtVCCRNAME.SelectedValue;

                RadComboBox cboEdtVCDPDESC = (RadComboBox)e.Item.FindControl("cboEdtVCDPDESC");
                oSqlCommand.Parameters.Add("@pINDPCODE", SqlDbType.Int).Value = cboEdtVCDPDESC.SelectedValue;

                TextBox txtEdtVCGJTITL = (TextBox)e.Item.FindControl("txtEdtVCGJTITL");
                oSqlCommand.Parameters.Add("@pVCGJTITL", SqlDbType.VarChar).Value = txtEdtVCGJTITL.Text;

                TextBox txtEdtVCGJDESC = (TextBox)e.Item.FindControl("txtEdtVCGJDESC");
                oSqlCommand.Parameters.Add("@pVCGJDESC", SqlDbType.VarChar).Value = txtEdtVCGJDESC.Text;

                TextBox txtEdtMNGJAMNT = (TextBox)e.Item.FindControl("txtEdtMNGJAMNT");
                oSqlCommand.Parameters.Add("@pMNGJAMNT", SqlDbType.VarChar).Value = txtEdtMNGJAMNT.Text;

                Label lblVCGJMNTH = (Label)e.Item.FindControl("lblVCGJMNTH");
                oSqlCommand.Parameters.Add("@pVCGJMNTH", SqlDbType.VarChar).Value = lblVCGJMNTH.Text;

                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);

                RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
                oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = cboEdtINYSCODE.SelectedValue;

                Label lblINGJVRSN = (Label)e.Item.FindControl("lblINGJVRSN");
                oSqlCommand.Parameters.Add("@pINGJVRSN", SqlDbType.Int).Value = lblINGJVRSN.Text;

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


                strDivMessage = "Journal Voucher Code (" + lblBIGJVNMB.Text + ") along with Reference (" + lblVCGJNMBR.Text + ") has been updated successfully!";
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
                        ID = Convert.ToInt32(item.GetDataKeyValue("BIGJVNMB"));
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
                    RedirectTo = Constants.UCNAME_JVCHR;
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

        protected DataTable accountDrCombo()
        {
            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oTransSqlCommand = new SqlCommand("spAcchdDrGjrnlCombo", oSqlConnection);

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

        protected DataTable accountCrCombo()
        {
            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oTransSqlCommand = new SqlCommand("spAcchdCrGjrnlCombo", oSqlConnection);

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

        protected DataTable entryTypeCombo()
        {
            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oTransSqlCommand = new SqlCommand("spEntypCombo", oSqlConnection);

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

            else if (e.CommandName == RadGrid.EditCommandName)
            {
                //ramUC.Alert(e.Item.Controls.ToString());
                //RequiredFieldValidator orfvtxtEdtMNTRAMNT = (RequiredFieldValidator)e.Item.FindControl("rfvtxtEdtMNTRAMNT");
                TextBox txtEdtMNTRAMNT = (TextBox)e.Item.OwnerTableView.FindControl("txtEdtMNTRAMNT"); 
                //FindControl("txtEdtMNTRAMNT");
                //txtEdtMNTRAMNT.Enabled = false;
            }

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


