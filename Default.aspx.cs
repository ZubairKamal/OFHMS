using System;
using System.Data;
using System.Web.UI;
using OFHMS.Classes;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Configuration;

public partial class _Default : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["@pINUSCODE"] == null)
            {
                Response.Redirect("~/Login.aspx?IsSignOut=1", false); //Response.Redirect("~/Login.aspx", false);
                return;
            }

            if (this.ViewState["IsPostBack"] == null)
            {
                ModuleID = getModules();
                CurrentModuleID = 0;
                this.ViewState["IsPostBack"] = true;
            }

            int intFeatureID = 0;

            if (CurrentModuleID == 0)
            {
                intFeatureID = getFeaturesByModuleID(ModuleID);
            }

            if (CurrentControlName == null)
            {
                loadDefaultFeature(intFeatureID);
            }
            else
            {
                loadUserControl(CurrentControlName);
            }

            if (ViewState["ReportRecordID"] == null)
            {
                ViewState["ReportRecordID"] = 0;
            }
        }
        catch (Exception ex)
        {
            Common.setMessage(divMsg, ex.Message, true);
        }
    }

    private int getModules()
    {
        int intRetVal = 0;
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oSqlCommand = new SqlCommand("spYmodlList", oSqlConnection);
        SqlDataAdapter oSqlDataAdapter = new SqlDataAdapter();
        DataTable oDataTable = new DataTable();
        oSqlCommand.CommandType = CommandType.StoredProcedure;


        try
        {
            oSqlCommand.Parameters.Add("@pINUSCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINUSCODE"]);
            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            oSqlCommand.Connection.Open();

            oSqlDataAdapter.SelectCommand = oSqlCommand;
            oSqlDataAdapter.Fill(oDataTable);


            if (oDataTable.Rows.Count > 0)
            {
                intRetVal = Convert.ToInt32(oDataTable.Rows[0]["TIYMCODE"].ToString());

                rtbMenu.DataSource = oDataTable;
                rtbMenu.DataValueField = "TIYMCODE";
                rtbMenu.DataTextField = "VCYMNAME";
                rtbMenu.DataBind();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            oSqlConnection.Close();
            oSqlConnection.Dispose();
            oSqlCommand = null;
            oSqlDataAdapter = null;
            oDataTable = null;
        }

        return intRetVal;
    }

    private int getFeaturesByModuleID(int intModuleID)
    {
        int intFeatureID = 0;
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString);
        SqlCommand oSqlCommand = new SqlCommand("spYfeatList", oSqlConnection);
        SqlDataAdapter oSqlDataAdapter = new SqlDataAdapter();
        DataTable oDataTable = new DataTable();
        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {
            oSqlCommand.Parameters.Add("@pTIYMCODE", SqlDbType.TinyInt).Value = intModuleID;
            oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
            oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            oSqlCommand.Connection.Open();

            oSqlDataAdapter.SelectCommand = oSqlCommand;
            oSqlDataAdapter.Fill(oDataTable);

            rtvNavigation.Nodes.Clear();

            string strParentName = string.Empty;

            for (int i = 0; i < oDataTable.Rows.Count; i++)
            {
                if (oDataTable.Rows[i]["VCYFPNAM"].ToString() == string.Empty)
                {
                    RadTreeNode node = new RadTreeNode();
                    node.Value = oDataTable.Rows[i]["TIYFCODE"].ToString();
                    node.Text = oDataTable.Rows[i]["VCYFNAME"].ToString();
                    strParentName = string.Empty;
                    rtvNavigation.Nodes.Add(node);
                }
                else
                {
                    if (oDataTable.Rows[i]["VCYFPNAM"].ToString() != strParentName)
                    {
                        RadTreeNode node = new RadTreeNode();
                        node.PostBack = false;
                        node.Value = string.Empty;
                        node.Text = oDataTable.Rows[i]["VCYFPNAM"].ToString();
                        strParentName = oDataTable.Rows[i]["VCYFPNAM"].ToString();
                        rtvNavigation.Nodes.Add(node);
                    }

                    rtvNavigation.Nodes[rtvNavigation.Nodes.Count - 1].Nodes.Add(new RadTreeNode(oDataTable.Rows[i]["VCYFNAME"].ToString(), oDataTable.Rows[i]["SysName"].ToString()));
                }

                if (intFeatureID == 0)
                {
                    intFeatureID = Convert.ToInt32(oDataTable.Rows[i]["TIYFCODE"].ToString());
                }
            }

            rtvNavigation.ExpandAllNodes();
            CurrentModuleID = intModuleID;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            oSqlConnection.Close();
            oSqlConnection.Dispose();
            oSqlCommand = null;
            oSqlDataAdapter = null;
            oDataTable = null;
            oDataTable = null;
        }

        return intFeatureID;
    }

    public void loadUserControl(string strControlName)
    {
        try
        {
            if (CurrentControlName != null)
            {
                Control ctrlCurrent = phContent.FindControl(CurrentControlName);

                if (!Object.Equals(ctrlCurrent, null))
                {
                    phContent.Controls.Remove(ctrlCurrent);
                }
            }

            string userControlID = strControlName;
            Control targetControl = phContent.FindControl(userControlID);

            if (Object.Equals(targetControl, null))
            {
                UserControl userControl = (UserControl)this.LoadControl("~/UC/" + strControlName + ".ascx");
                userControl.ID = userControlID.Replace("/", "").Replace("~", "");
                phContent.Controls.Add(userControl);
                CurrentControlName = strControlName;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }


    private void loadDefaultFeature(int intFeatureID)
    {
        try
        {
            loadUserControl(Common.resolveControlName(intFeatureID));
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    protected void rtvNavigation_NodeClick(object sender, RadTreeNodeEventArgs  e)
    {
        try
        {
            string strControlName = Common.resolveControlName(Convert.ToInt32(e.Node.Value.ToString()));

            if (strControlName != string.Empty)
            {
                loadUserControl(strControlName);
            }
        }
        catch (Exception ex)
        {
            Common.setMessage(divMsg, ex.Message, true);
        }
    }

    protected void rtbMenu_ButtonClick(object sender, RadToolBarEventArgs e)
    {
        try
        {
            divMsg.Visible = false;
            loadDefaultFeature(Convert.ToInt32(getFeaturesByModuleID(Convert.ToInt32(e.Item.Value.ToString()))));
        }
        catch (Exception ex)
        {
            Common.setMessage(divMsg, ex.Message, true);
        }
    }

    protected void btnSignOut_Click(object sender, EventArgs e)
    {
        Session.Abandon();
        Response.Redirect("~/Login.aspx?IsSignOut=1");
    }

    private int ModuleID
    {
        get
        {
            return (int)ViewState["ModuleID"];
        }
        set
        {
            ViewState["ModuleID"] = value;
        }
    }

    private int CurrentModuleID
    {
        get
        {
            return (int)ViewState["CurrentModuleID"];
        }
        set
        {
            ViewState["CurrentModuleID"] = value;
        }
    }

    private string CurrentControlName
    {
        get
        {
            return (string)ViewState["CurrentControlName"];
        }
        set
        {
            ViewState["CurrentControlName"] = value;
        }
    }

    public int ReportRecordID
    {
        get
        {
            return (int)ViewState["ReportRecordID"];
        }
        set
        {
            ViewState["ReportRecordID"] = value;
        }
    }

}