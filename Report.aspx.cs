using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using Microsoft.Reporting.WebForms;
using System.Data;
using System.Data.SqlClient;
using PrintReportSample;


public partial class Report : System.Web.UI.Page
{
    protected int ID = 0;
    protected string strReport = "";
    protected string strFrom = "";
    protected string strTo = "";
    protected string strDeptt = "";
    protected string strAccnt = "";
    protected int intLoan = 0;
    protected int intAdvance = 0;
    protected int intAbsence = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
     
        if (!IsPostBack)
        { 
            if (Request.QueryString["Report"] != null && Request.QueryString["Report"] != "")
            {
                strReport = Request.QueryString["Report"];
                strFrom = Request.QueryString["From"];
                strTo = Request.QueryString["To"];
                strDeptt = Request.QueryString["Deptt"];
                strAccnt = Request.QueryString["Accnt"];
                ID = Convert.ToInt32(Request.QueryString["ID"]);
                intLoan = Convert.ToInt32(Request.QueryString["Loan"]);
                intAdvance = Convert.ToInt32(Request.QueryString["Advance"]);
                intAbsence = Convert.ToInt32(Request.QueryString["Absence"]);
                ShowReport();
            }
            else
            {
                oReportViewer.Visible = false;
                return;
            }
        }

    }

    private void ShowReport()
    {
        SqlConnection oSqlConnection = new SqlConnection(ConfigurationManager.ConnectionStrings["strConnection"].ConnectionString); //strNew strConnection
        SqlCommand oSqlCommand = new SqlCommand();
        DataSet oDataSet = new DataSet();
        SqlDataAdapter oSqlDataAdapter = new SqlDataAdapter(oSqlCommand);
        ReportDataSource oReportDataSource = null;

        oSqlCommand.Connection = oSqlConnection;
        oSqlCommand.CommandType = CommandType.StoredProcedure;

        try
        {
            if (strReport == "0")
            {
                oReportViewer.Visible = false;
                return;
            }
            else if (strReport == "Invoice")
            {
                oSqlCommand.CommandText = "spRptInvceSingle";
                oSqlCommand.Parameters.Add("@pINICCODE", SqlDbType.Int).Value = ID;
                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            }
            else if (strReport == "SalesTaxInvoice")
            {
                oSqlCommand.CommandText = "spRptInvceSingle";
                oSqlCommand.Parameters.Add("@pINICCODE", SqlDbType.Int).Value = ID;
                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            }
            else if (strReport == "Quotation")
            {
                oSqlCommand.CommandText = "spRptQuotnSingle";
                oSqlCommand.Parameters.Add("@pINQTCODE", SqlDbType.Int).Value = ID;
                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            }
            else if (strReport == "Delivery")
            {
                oSqlCommand.CommandText = "spRptDchlnSingle";
                oSqlCommand.Parameters.Add("@pINDCCODE", SqlDbType.Int).Value = ID;
                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            }
            else if (strReport == "PrintVoucher")
            {
                oSqlCommand.CommandText = "spRptTransDetail";
                oSqlCommand.Parameters.Add("@pINTRCODE", SqlDbType.Int).Value = ID;
                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            }
            else if (strReport == "PrintJournalVoucher")
            {
                oSqlCommand.CommandText = "spRptGjrnlDetail";
                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
                oSqlCommand.Parameters.Add("@pBIGJVNMB", SqlDbType.Int).Value = ID;
                oSqlCommand.Parameters.Add("@pDTGJDATE", SqlDbType.Int).Value = 0;
                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            }
            else if (strReport == "PrintInventoryOrder")
            {
                oSqlCommand.CommandText = "spRptInvorDetail";
                oSqlCommand.Parameters.Add("@pINODCODE", SqlDbType.Int).Value = ID;
                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            }
            else if (strReport == "ExpenseReport")
            {
                oSqlCommand.CommandText = "spRptExpenseReport";
                oSqlCommand.Parameters.Add("@pINDPCODE", SqlDbType.VarChar).Value = strDeptt;
                oSqlCommand.Parameters.Add("@pINACCODE", SqlDbType.VarChar).Value = strAccnt;
                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
                oSqlCommand.Parameters.Add("@pFROM", SqlDbType.VarChar).Value = strFrom;
                oSqlCommand.Parameters.Add("@pTO", SqlDbType.VarChar).Value = strTo;
                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            }
            else if (strReport == "RevenueReport")
            {
                oSqlCommand.CommandText = "spRptRevenueReport";
                oSqlCommand.Parameters.Add("@pINDPCODE", SqlDbType.VarChar).Value = strDeptt;
                oSqlCommand.Parameters.Add("@pINACCODE", SqlDbType.VarChar).Value = strAccnt;
                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
                oSqlCommand.Parameters.Add("@pFROM", SqlDbType.VarChar).Value = strFrom;
                oSqlCommand.Parameters.Add("@pTO", SqlDbType.VarChar).Value = strTo;
                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            }
            else if (strReport == "GeneralLedger")
            {
                if (strAccnt.Equals("0")) return; // if no head of account is selected then return
                oSqlCommand.CommandText = "spRptGeneralLedger";
                oSqlCommand.Parameters.Add("@pINACCODE", SqlDbType.VarChar).Value = strAccnt;
                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
                oSqlCommand.Parameters.Add("@pFROM", SqlDbType.VarChar).Value = strFrom;
                oSqlCommand.Parameters.Add("@pTO", SqlDbType.VarChar).Value = strTo;
                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            }
            else if (strReport == "SpecialJournal")
            {
                if (strAccnt.Equals("0")) return; // if no head of account is selected then return
                oSqlCommand.CommandText = "spRptSpecialJournal";
                oSqlCommand.Parameters.Add("@pINVNCODE", SqlDbType.VarChar).Value = strAccnt;
                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
                oSqlCommand.Parameters.Add("@pFROM", SqlDbType.VarChar).Value = strFrom;
                oSqlCommand.Parameters.Add("@pTO", SqlDbType.VarChar).Value = strTo;
                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            }
            else if (strReport == "TrialBalance")
            {
                oSqlCommand.CommandText = "spRptTrialBalance";
                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
                oSqlCommand.Parameters.Add("@pFROM", SqlDbType.VarChar).Value = strFrom;
                oSqlCommand.Parameters.Add("@pTO", SqlDbType.VarChar).Value = strTo;
                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            }
            else if (strReport == "PostClosingTrialBalance")
            {
                oSqlCommand.CommandText = "spRptPostClosingTrialBalance";
                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
                oSqlCommand.Parameters.Add("@pFROM", SqlDbType.VarChar).Value = strFrom;
                oSqlCommand.Parameters.Add("@pTO", SqlDbType.VarChar).Value = strTo;
                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            }
            else if (strReport == "IncomeStatementMonthwise")
            {
                oSqlCommand.CommandText = "spRptIncomeStatementMonthwiseSummary";
                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
                oSqlCommand.Parameters.Add("@pFROM", SqlDbType.VarChar).Value = strFrom;
                oSqlCommand.Parameters.Add("@pTO", SqlDbType.VarChar).Value = strTo;
                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            }
            else if (strReport == "IncomeStatement")
            {
                oSqlCommand.CommandText = "spRptIncomeStatement";
                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
                oSqlCommand.Parameters.Add("@pFROM", SqlDbType.VarChar).Value = strFrom;
                oSqlCommand.Parameters.Add("@pTO", SqlDbType.VarChar).Value = strTo;
                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            }
            else if (strReport == "BalanceSheet")
            {
                oSqlCommand.CommandText = "spRptBalanceSheet";
                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
                oSqlCommand.Parameters.Add("@pFROM", SqlDbType.VarChar).Value = strFrom;
                oSqlCommand.Parameters.Add("@pTO", SqlDbType.VarChar).Value = strTo;
                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            }
            else if (strReport == "EmployeeAttendanceReport")
            {
                oSqlCommand.CommandText = "spRptEmplyAttendance";
                oSqlCommand.Parameters.Add("@pINEMCODE", SqlDbType.VarChar).Value = strAccnt;
                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
                oSqlCommand.Parameters.Add("@pFROM", SqlDbType.VarChar).Value = strFrom;
                oSqlCommand.Parameters.Add("@pTO", SqlDbType.VarChar).Value = strTo;
                oSqlCommand.Parameters.Add("@pINEMLOAN", SqlDbType.Int).Value = intLoan;
                oSqlCommand.Parameters.Add("@pINEMADVN", SqlDbType.Int).Value = intAdvance;
                oSqlCommand.Parameters.Add("@pINEMABSN", SqlDbType.Int).Value = intAbsence;
                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            }
            else
            {
                oSqlCommand.CommandText = "spRpt" + strReport;
                oSqlCommand.Parameters.Add("@pINAMCODE", SqlDbType.Int).Value = Convert.ToInt32(Session["@pINAMCODE"]);
                oSqlCommand.Parameters.Add("@pFROM", SqlDbType.VarChar).Value = strFrom;
                oSqlCommand.Parameters.Add("@pTO", SqlDbType.VarChar).Value = strTo;
                oSqlCommand.Parameters.Add("@pRetVal", SqlDbType.Int).Direction = ParameterDirection.Output;
            
            }

            oSqlDataAdapter.Fill(oDataSet, "rsReportData"); // dataset name to be set in each report XML rdlc

            oReportViewer.Visible = true;
            oReportDataSource = new ReportDataSource("rsReportData", oDataSet.Tables[0]);

            if (strReport == "PrintVoucher")
            {
                oReportViewer.LocalReport.ReportPath = "Report\\rptVoucher.rdlc";
            }
            else
            {
                oReportViewer.LocalReport.ReportPath = "Report\\rpt" + strReport + ".rdlc";

            }

            oReportViewer.LocalReport.DataSources.Clear();
            oReportViewer.LocalReport.DataSources.Add(oReportDataSource);
            oReportViewer.LocalReport.Refresh();

            //ReportPrintDocument oReportPrintDocument = new ReportPrintDocument(oReportViewer.LocalReport);

            //oReportPrintDocument.Print();


        }

        catch (Exception ex)
        {
            throw ex;
        }

        finally
        {
            if ((oSqlConnection != null) && (oSqlConnection.State == ConnectionState.Open)) oSqlConnection.Close();
            if (oSqlConnection != null) oSqlConnection = null;
            if (oSqlCommand != null) oSqlCommand = null;
            if (oSqlDataAdapter != null) oSqlDataAdapter = null;
            if (oReportDataSource != null) oReportDataSource = null;
        }

    }
}