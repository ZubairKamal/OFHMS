using System;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Configuration;
using OFHMS.Classes;
using System.Web.UI.WebControls;
using MyEnums;

public partial class UC_AccountHead : System.Web.UI.UserControl
{
        #region Page Variables
        // Variables for RadComoBox Selected Value
            protected string strParentAccountCode;
            protected string strStatus;
            protected bool isError = false;
            protected bool isInsertClicked = false;


            // Div Message String & Others
            //protected string strDivMessage;
            protected string strAccountCode;
            protected string strAccountName;
            protected string strAccountVersion;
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

        protected void bindGrid()
        {
            oRadGrid.Rebind();
        }

        protected DataSet Grid()
        {
            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oSqlCommand = new SqlCommand("spAcchdGrid", oSqlConnection);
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
                strParentAccountCode = ((GridDataItem)e.Item)["ParentAccountCode"].Text;
                strStatus = ((GridDataItem)e.Item)["Status"].Text;
                strAccountName = ((GridDataItem)e.Item)["Account"].Text;
            }

            // Initialize RadComboBox alongwith selected value
            if ((e.Item is GridEditFormItem) && (e.Item.IsInEditMode))
            {
                GridEditFormItem oGridEditFormItem = (GridEditFormItem)e.Item;

                RadComboBox cboEdtINACPRNT = (RadComboBox)oGridEditFormItem.FindControl("cboEdtINACPRNT");
                cboEdtINACPRNT.DataSource = parentAccountCombo();
                cboEdtINACPRNT.DataValueField = "INACCODE";
                cboEdtINACPRNT.DataTextField = "VCACNAME";
                cboEdtINACPRNT.SelectedValue = strParentAccountCode;
                cboEdtINACPRNT.DataBind();

                RadComboBox cboEdtINYSCODE = (RadComboBox)oGridEditFormItem.FindControl("cboEdtINYSCODE");
                cboEdtINYSCODE.DataSource = statusCombo();
                cboEdtINYSCODE.DataValueField = "INYSCODE";
                cboEdtINYSCODE.DataTextField = "VCYSDESC";
                cboEdtINYSCODE.SelectedValue = strStatus;
                cboEdtINYSCODE.DataBind();

            }
        }

        protected void oRadGrid_InsertCommand(object source, GridCommandEventArgs e)
        {
            //ramUC.Alert("Insert triggerred");
            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oSqlCommand = new SqlCommand("spAcchdAdd", oSqlConnection);
            oSqlCommand.CommandType = CommandType.StoredProcedure;

            try
            {

                oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);

                TextBox txtEdtVCACNAME = (TextBox)e.Item.FindControl("txtEdtVCACNAME");
                oSqlCommand.Parameters.Add("@pVCACNAME", SqlDbType.VarChar).Value = txtEdtVCACNAME.Text;

                RadComboBox cboEdtINACPRNT = (RadComboBox)e.Item.FindControl("cboEdtINACPRNT");
                oSqlCommand.Parameters.Add("@pINACPRNT", SqlDbType.Int).Value = cboEdtINACPRNT.SelectedValue;

                TextBox txtEdtVCACDESC = (TextBox)e.Item.FindControl("txtEdtVCACDESC");
                oSqlCommand.Parameters.Add("@pVCACDESC", SqlDbType.VarChar).Value = txtEdtVCACDESC.Text;

                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);

                RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
                oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = cboEdtINYSCODE.SelectedValue;

                oSqlCommand.Parameters.Add("@pINACCODE", SqlDbType.Int).Direction = ParameterDirection.Output;
                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;


                oSqlCommand.Connection.Open();
                oSqlCommand.ExecuteNonQuery();

                oSqlCommand.Connection.Close();
                oSqlCommand.Connection.Dispose();

                oRadGrid.CurrentPageIndex = Convert.ToInt32(Session["CurrentPageIndex"]);
                oRadGrid.Rebind();

                strDivMessage = "Account Code (" + oSqlCommand.Parameters["@pINACCODE"].Value.ToString() + ") along with Name (" + txtEdtVCACNAME.Text + ") has been added successfully!";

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
            SqlCommand oSqlCommand = new SqlCommand("spAcchdEdit", oSqlConnection);
            oSqlCommand.CommandType = CommandType.StoredProcedure;

            try
            {
                oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);

                TextBox txtEdtINACCODE = (TextBox)e.Item.FindControl("txtEdtINACCODE");
                oSqlCommand.Parameters.Add("@pINACCODE", SqlDbType.Int).Value = txtEdtINACCODE.Text;

                TextBox txtEdtVCACNAME = (TextBox)e.Item.FindControl("txtEdtVCACNAME");
                oSqlCommand.Parameters.Add("@pVCACNAME", SqlDbType.VarChar).Value = txtEdtVCACNAME.Text;

                RadComboBox cboEdtINACPRNT = (RadComboBox)e.Item.FindControl("cboEdtINACPRNT");
                oSqlCommand.Parameters.Add("@pINACPRNT", SqlDbType.Int).Value = cboEdtINACPRNT.SelectedValue;

                TextBox txtEdtVCACDESC = (TextBox)e.Item.FindControl("txtEdtVCACDESC");
                oSqlCommand.Parameters.Add("@pVCACDESC", SqlDbType.VarChar).Value = txtEdtVCACDESC.Text;

                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);

                RadComboBox cboEdtINYSCODE = (RadComboBox)e.Item.FindControl("cboEdtINYSCODE");
                oSqlCommand.Parameters.Add("@pINYSCODE", SqlDbType.Int).Value = cboEdtINYSCODE.SelectedValue;

                TextBox txtEdtINACVRSN = (TextBox)e.Item.FindControl("txtEdtINACVRSN");
                oSqlCommand.Parameters.Add("@pINACVRSN", SqlDbType.Int).Value = txtEdtINACVRSN.Text;

                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;

                oSqlCommand.Connection.Open();
                oSqlCommand.ExecuteNonQuery();

                strDivMessage = "Account Code (" + oSqlCommand.Parameters["@pINACCODE"].Value.ToString() + ") along with Name (" + txtEdtVCACNAME.Text + ") has been updated successfully!";

                oRadGrid.CurrentPageIndex = Convert.ToInt32(Session["CurrentPageIndex"]);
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
            SqlCommand oSqlCommand = new SqlCommand("spAcchdDelete", oSqlConnection);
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
                strAccountName = ((GridDataItem)e.Item)["Account"].Text;
            }

            else if (e.CommandName == "Discard")
            {
                strAccountCode = ((GridDataItem)e.Item)["Code"].Text;
                strAccountVersion = ((GridDataItem)e.Item)["Version"].Text;
                discardAccount();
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

        protected DataTable parentAccountCombo()
        {
            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oAcchdSqlCommand = new SqlCommand("spAcchdCombo", oSqlConnection);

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

        protected void discardAccount()
        {
            SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
            SqlCommand oSqlCommand = new SqlCommand("spAcchdDiscard", oSqlConnection);
            oSqlCommand.CommandType = CommandType.StoredProcedure;

            try
            {

                oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);
                oSqlCommand.Parameters.Add("@pINACCODE", SqlDbType.Int).Value = Convert.ToInt32(strAccountCode);
                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
                oSqlCommand.Parameters.Add("@pINACVRSN", SqlDbType.Int).Value = Convert.ToInt32(strAccountVersion);
                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;


                oSqlCommand.Connection.Open();
                oSqlCommand.ExecuteNonQuery();

                strDivMessage = "Account Code (" + oSqlCommand.Parameters["@pINACCODE"].Value.ToString() + ") along with Name (" + strAccountName + ") has been discarded successfully!";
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


