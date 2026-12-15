using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using MyEnums;

public partial class Login : System.Web.UI.Page
{
    /// <summary>
    /// This code is written to tackle "Event Handlers Might Not Be Not Raised in a Default Document in IIS 7 or IIS 7.5 Integrated Mode" issue
    /// </summary>
    public void Page_PreRender(object sender, EventArgs e)
    {

        if (string.IsNullOrEmpty(this.Page.Form.Action) && Convert.ToInt32(Request.QueryString["IsSignOut"]) != 1)
            this.Page.Form.Action = "./Default.aspx";
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DropDownList cboVCAMDESC = (DropDownList)pnlLogin.FindControl("cboVCAMDESC");
            cboVCAMDESC.DataSource = serviceTypeCombo();
            cboVCAMDESC.DataTextField = "VCAMDESC";
            cboVCAMDESC.DataValueField = "INAMCODE";
            cboVCAMDESC.SelectedValue = "10";
            cboVCAMDESC.Enabled = true;
            cboVCAMDESC.DataBind();
            //cboVCAMDESC.Focus();
            //Button signInButton = (Button)pnlLogin.FindControl("signInButton");
            //signInButton.Focus();
            TextBox txtVCUSIDNT = (TextBox)pnlLogin.FindControl("txtVCUSIDNT");
            txtVCUSIDNT.Focus();

        }

        //signInButton.Attributes.Add("onMouseOver", "document.body.style.cursor = 'hand';");
        //signInButton.Style.Add("cursor", "hand");
    }

    protected void signInButton_Click(object sender, EventArgs e)
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oLoginSqlCommand = new SqlCommand("spUsersLogin", oSqlConnection);

        try
        {

            oLoginSqlCommand.CommandType = CommandType.StoredProcedure;

            DropDownList cboVCAMDESC = (DropDownList)pnlLogin.FindControl("cboVCAMDESC");
            oLoginSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = cboVCAMDESC.SelectedValue;

            oLoginSqlCommand.Parameters.Add("@pVCUSIDNT", SqlDbType.VarChar).Value = txtVCUSIDNT.Text;

            TextBox txtVCUSPSWD = (TextBox)pnlLogin.FindControl("txtVCUSPSWD");
            oLoginSqlCommand.Parameters.Add("@pVCUSPSWD", SqlDbType.VarChar).Value = txtVCUSPSWD.Text;

            oLoginSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Direction = ParameterDirection.Output;
            oLoginSqlCommand.Parameters.Add("@pVCUSNAME", SqlDbType.VarChar, 50).Direction = ParameterDirection.Output;
            oLoginSqlCommand.Parameters.Add("@pVCAMDESC", SqlDbType.VarChar, 50).Direction = ParameterDirection.Output;
            oLoginSqlCommand.Parameters.Add("@pVCOBIURL", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
            //oLoginSqlCommand.Parameters.Add("@pVCUSMODL", SqlDbType.VarChar, 6000).Direction = ParameterDirection.Output;
            oLoginSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;

            oLoginSqlCommand.Connection.Open();
            oLoginSqlCommand.ExecuteNonQuery();


            if (Convert.ToInt32(oLoginSqlCommand.Parameters["@pRetVal"].Value) == Convert.ToInt32(ErrCode.SUCCESS))
            {
                Session["@pINUSCODE"] = Convert.ToInt32(oLoginSqlCommand.Parameters["@pINUSCODE"].Value);
                Session["@pINAMCODE"] = cboVCAMDESC.SelectedValue;
                Session["@pVCUSNAME"] = oLoginSqlCommand.Parameters["@pVCUSNAME"].Value.ToString();
                Session["@pVCAMDESC"] = oLoginSqlCommand.Parameters["@pVCAMDESC"].Value.ToString();
                //Session["@pVCUSMODL"] = oLoginSqlCommand.Parameters["@pVCUSMODL"].Value.ToString();
                //Session.Timeout = 1;
                //Response.Redirect(oLoginSqlCommand.Parameters["@pVCOBIURL"].Value.ToString());

                Response.Redirect("~/", false);

                //if (Convert.ToInt32(Session["@pINUSCODE"]) != 220)
                //{
                //    Response.Redirect("Transaction/Transaction.aspx");
                //}
                //else 
                //{
                //    Response.Redirect("Transaction/Inventory.aspx");
                //}

            }

            else if (Convert.ToInt32(oLoginSqlCommand.Parameters["@pRetVal"].Value) == Convert.ToInt32(ErrCode.INVALID_USER_ID))
            {
                RequiredFieldValidator oRequiredFieldValidator = (RequiredFieldValidator)pnlLogin.FindControl("RequiredFieldValidatorVCUSNAME");
                oRequiredFieldValidator.IsValid = false;
                oRequiredFieldValidator.ErrorMessage = "Invalid User ID or Password or Service!";
                return;
            }


        }

        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            oLoginSqlCommand.Connection.Close();
            oLoginSqlCommand.Connection.Dispose();

        }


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