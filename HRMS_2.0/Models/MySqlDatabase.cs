using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace HRMS_2._0.Models
{
    public class MySqlDatabase
    {
        private static readonly string _connectionString = ConfigurationManager.ConnectionStrings["HRMS"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
        public static DataTable ExecuteQuery(string query)
        {
            using (SqlConnection conn = GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                return dataTable;
            }
        }
        public static DataTable ExecuteQuery()
        {
            using (SqlConnection conn = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("", conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                return dataTable;
            }
        }
        public static int ExecuteNonQuery(string query)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected;
            }
        }
        public static object ExecuteScalar(string query)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                return cmd.ExecuteScalar();
            }
        }
        public static int ExecuteUpdateQuery(string query)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    return cmd.ExecuteNonQuery(); // Returns number of rows affected
                }
            }
        }
        public static int ExecuteQueryWithoutDT(string query)
        {
            using (SqlConnection conn = GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected;
                //if (rowsAffected > 0)
                //{
                //    return "Record deleted successfully.";
                //}
                //else
                //{
                //    return "No record found with the specified RowID.";
                //}
            }
        }
        public static DataSet ExecuteQueryDataSet(string query)
        {
            using (SqlConnection conn = GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataSet dataSet = new DataSet();
                adapter.Fill(dataSet);
                return dataSet;
            }
        }
        public static DataSet ExecuteQueryDataSet()
        {
            using (SqlConnection conn = GetConnection())
            {
                SqlCommand cmd = new SqlCommand("", conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataSet dataSet = new DataSet();
                adapter.Fill(dataSet);
                return dataSet;
            }
        }
        public static void ExecuteStoredProcedure(string storedProcedureName, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                SqlCommand cmd = new SqlCommand(storedProcedureName, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 300;
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddRange(parameters);
                }
                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        }
        public static DataTable ExecuteStoredProcedureDataTable(string storedProcedureName, SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                SqlCommand cmd = new SqlCommand(storedProcedureName, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 300;
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddRange(parameters);
                }
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                return dataTable;
            }
        }
        public static int ExecuteStoredProcedureDataTableReturnID(string storedProcedureName, SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                SqlCommand cmd = new SqlCommand(storedProcedureName, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 300;
                conn.Open();
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddRange(parameters);
                }
                var lastInsertedID = cmd.ExecuteScalar();
                conn.Close();
                return lastInsertedID != null && int.TryParse(lastInsertedID.ToString(), out int result) ? result : 0;
            }
        }
        public static DataSet ExecuteStoredProcedureDataSet(string storedProcedureName, SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                SqlCommand cmd = new SqlCommand(storedProcedureName, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 300;
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddRange(parameters);
                }
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataSet dataSet = new DataSet();
                adapter.Fill(dataSet);
                return dataSet;
            }
        }
    }
}


//public static DataTable ExecuteStoredProcedureDataTable(string storedProcedureName, Hashtable parameters)
//{
//    using (MySqlConnection conn = GetConnection())
//    {
//        MySqlCommand cmd = new MySqlCommand(storedProcedureName, conn);
//        cmd.CommandType = CommandType.StoredProcedure;
//        //cmd.Parameters.AddRange(parameters);
//        foreach (DictionaryEntry param in parameters)
//        {
//            cmd.Parameters.AddWithValue(param.Key.ToString(), param.Value);
//        }
//        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
//        DataTable dataTable = new DataTable();
//        adapter.Fill(dataTable);
//        return dataTable;
//    }
//}