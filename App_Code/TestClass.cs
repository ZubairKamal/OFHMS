using System;
using System.Collections.Generic;
using System.Data;

/// <summary>
/// Summary description for TestClass
/// </summary>
public class TestClass
{
    public DataTable getModules(int intUserID)
    {
        DB objDB = new DB();

        try
        {
            objDB.SPName = "usp_getModules";
            DataTable dt = objDB.getDataTable();

            objDB = null;

            return dt;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objDB = null;
        }
    }

    public DataTable getFeaturesByModuleID(int intModuleID)
    {
        DB objDB = new DB();

        try
        {
            List<Parameter> Parameters = new List<Parameter>();
            Parameters.Add(new Parameter("ModuleID", intModuleID));

            objDB.SPName = "usp_getFeaturesByModuleID";
            objDB.Parameters = Parameters;
            DataTable dt = objDB.getDataTable();

            objDB = null;

            return dt;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objDB = null;
        }
    }

    public DataTable getModules()
    {
        try
        {
            DB objDB = new DB();

            objDB.SPName = "usp_getModules";
            DataTable dt = objDB.getDataTable();

            objDB = null;

            return dt;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable getActiveItems()
    {
        try
        {
            DB objDB = new DB();

            objDB.SPName = "usp_getActiveItems";
            DataTable dt = objDB.getDataTable();

            objDB = null;

            return dt;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }


    public DataTable getDepartmentGrid()
    {
        try
        {
            DB objDB = new DB();

            objDB.SPName = "spDepttGrid";
            DataTable dt = objDB.getDataTable();

            objDB = null;

            return dt;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable getTransactions()
    {
        try
        {
            DB objDB = new DB();

            objDB.SPName = "spDepttGridNew";
            DataTable dt = objDB.getDataTable();

            objDB = null;

            return dt;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public DataTable getDepartments()
    {
        try
        {
            DB objDB = new DB();

            objDB.SPName = "spDepttGrid";
            DataTable dt = objDB.getDataTable();

            objDB = null;

            return dt;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable getTransactions1()
    {
        try
        {
            DB objDB = new DB();

            objDB.SPName = "usp_getTransactions";
            DataTable dt = objDB.getDataTable();

            objDB = null;

            return dt;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataTable getTransactionByID(int intTransactionID)
    {
        try
        {
            DB objDB = new DB();

            List<Parameter> Parameters = new List<Parameter>();
            Parameters.Add(new Parameter("TransactionID", intTransactionID));

            objDB.SPName = "usp_getTransactionByID";
            objDB.Parameters = Parameters;

            DataTable dt = objDB.getDataTable();

            objDB = null;

            return dt;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public int saveTransaction(int intTransactionID, int intItemID, int intQuantity, decimal decAmount, string strRemarks)
    {
        try
        {
            DB objDB = new DB();

            List<Parameter> Parameters = new List<Parameter>();
            Parameters.Add(new Parameter("TransactionID", intTransactionID));
            Parameters.Add(new Parameter("ItemID", intItemID));
            Parameters.Add(new Parameter("Quantity", intQuantity));
            Parameters.Add(new Parameter("Amount", decAmount));
            Parameters.Add(new Parameter("Remarks", strRemarks));

            objDB.SPName = "usp_saveTransaction";
            objDB.Parameters = Parameters;

            int intRetVal = objDB.executeScalarReturnInt();

            objDB = null;

            return intRetVal;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public int deleteTransaction(int intTransactionID)
    {
        try
        {
            DB objDB = new DB();

            List<Parameter> Parameters = new List<Parameter>();
            Parameters.Add(new Parameter("TransactionID", intTransactionID));

            objDB.SPName = "usp_deleteTransaction";
            objDB.Parameters = Parameters;

            int intRetVal = objDB.executeScalarReturnInt();

            objDB = null;

            return intRetVal;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
}