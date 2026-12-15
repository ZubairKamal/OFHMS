using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using OFHMS.Classes;

public class DB
{
    public string SPName { get; set; }
    public List<Parameter> Parameters { get; set; }

    public DataTable getDataTable()
    {
        DataTable dt = new DataTable();
        SqlConnection objSqlConnection = new SqlConnection();
        SqlCommand objSqlCommand = new SqlCommand();
        SqlDataAdapter objSqlDataAdapter = new SqlDataAdapter();

        try
        {
            objSqlConnection.ConnectionString = Common.getConnectionString();
            objSqlConnection.Open();

            objSqlCommand.CommandType = CommandType.StoredProcedure;
            objSqlCommand.Connection = objSqlConnection;
            objSqlCommand.CommandText = this.SPName;

            if (Parameters != null)
            {
                foreach (Parameter p in Parameters)
                {
                    objSqlCommand.Parameters.Add(new SqlParameter(p.Name, p.Value));
                }
            }

            objSqlDataAdapter.SelectCommand = objSqlCommand;
            objSqlDataAdapter.Fill(dt);

            return dt;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objSqlConnection.Close();
            objSqlConnection.Dispose();
            objSqlCommand.Dispose();
            objSqlDataAdapter.Dispose();
        }
    }

    public DataSet getDataSet()
    {
        DataSet ds = new DataSet();
        SqlConnection objSqlConnection = new SqlConnection();
        SqlCommand objSqlCommand = new SqlCommand();
        SqlDataAdapter objSqlDataAdapter = new SqlDataAdapter();

        try
        {
            objSqlConnection.ConnectionString = Common.getConnectionString();
            objSqlConnection.Open();

            objSqlCommand.CommandType = CommandType.StoredProcedure;
            objSqlCommand.Connection = objSqlConnection;
            objSqlCommand.CommandText = this.SPName;

            if (Parameters != null)
            {
                foreach (Parameter p in Parameters)
                {
                    objSqlCommand.Parameters.Add(new SqlParameter(p.Name, p.Value));
                }
            }

            objSqlDataAdapter.SelectCommand = objSqlCommand;
            objSqlDataAdapter.Fill(ds);

            return ds;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objSqlConnection.Close();
            objSqlConnection.Dispose();
            objSqlCommand.Dispose();
            objSqlDataAdapter.Dispose();
        }
    }

    public int executeScalarReturnInt()
    {
        int intRetVal = 0;

        SqlConnection objSqlConnection = new SqlConnection();
        SqlCommand objSqlCommand = new SqlCommand();

        try
        {
            objSqlConnection.ConnectionString = Common.getConnectionString();
            objSqlConnection.Open();

            objSqlCommand.CommandType = CommandType.StoredProcedure;
            objSqlCommand.Connection = objSqlConnection;
            objSqlCommand.CommandText = this.SPName;

            if (Parameters != null)
            {
                foreach (Parameter p in Parameters)
                {
                    objSqlCommand.Parameters.Add(new SqlParameter(p.Name, p.Value));
                }
            }

            intRetVal = Convert.ToInt32(objSqlCommand.ExecuteScalar());

            return intRetVal;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objSqlConnection.Close();
            objSqlConnection.Dispose();
            objSqlCommand.Dispose();
        }
    }

    public string executeScalarReturnString()
    {
        string strRetVal = string.Empty;

        SqlConnection objSqlConnection = new SqlConnection();
        SqlCommand objSqlCommand = new SqlCommand();

        try
        {
            objSqlConnection.ConnectionString = Common.getConnectionString();
            objSqlConnection.Open();

            objSqlCommand.CommandType = CommandType.StoredProcedure;
            objSqlCommand.Connection = objSqlConnection;
            objSqlCommand.CommandText = this.SPName;

            if (Parameters != null)
            {
                foreach (Parameter p in Parameters)
                {
                    objSqlCommand.Parameters.Add(new SqlParameter(p.Name, p.Value));
                }
            }

            strRetVal = Convert.ToString(objSqlCommand.ExecuteScalar());

            return strRetVal;
        }
        catch (Exception ex)
        {
            throw ex;
        }
        finally
        {
            objSqlConnection.Close();
            objSqlConnection.Dispose();
            objSqlCommand.Dispose();
        }
    }
}
