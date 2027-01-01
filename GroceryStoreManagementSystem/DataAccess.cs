using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroceryStoreManagementSystem
{
    public class DataAccess
    {
        private const string ConnectionName = "GroceryStoreDB";

        private SqlConnection sqlcon;
        public SqlConnection Sqlcon
        {
            get { return this.sqlcon; }
            set { this.sqlcon = value; }
        }

        private SqlCommand sqlcom;
        public SqlCommand Sqlcom
        {
            get { return this.sqlcom; }
            set { this.sqlcom = value; }
        }

        private SqlDataAdapter sda;
        public SqlDataAdapter Sda
        {
            get { return this.sda; }
            set { this.sda = value; }
        }

        private DataSet ds;
        public DataSet Ds
        {
            get { return this.ds; }
            set { this.ds = value; }
        }

        // Set only while a transaction is running (see BeginTransaction)
        private SqlTransaction transaction;

        //internal DataTable dt;

        public DataAccess()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[ConnectionName];

            if (settings == null || settings.ConnectionString.Contains("YOUR_SERVER_NAME"))
            {
                throw new InvalidOperationException("Database connection is not configured. Set your SQL Server name in the '" + ConnectionName + "' connection string in App.config.");
            }

            this.Sqlcon = new SqlConnection(settings.ConnectionString);
            this.Sqlcon.Open();
        }

        private void QueryText(string query, SqlParameter[] parameters)
        {
            this.Sqlcom = new SqlCommand(query, this.Sqlcon, this.transaction);
            if (parameters != null)
            {
                this.Sqlcom.Parameters.AddRange(parameters);
            }
        }

        public DataSet ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            this.QueryText(sql, parameters);
            this.Sda = new SqlDataAdapter(this.Sqlcom);
            this.Ds = new DataSet();
            this.Sda.Fill(this.Ds);
            return Ds;
        }

        public DataTable ExecuteQueryTable(string sql, params SqlParameter[] parameters)
        {
            return this.ExecuteQuery(sql, parameters).Tables[0];
        }

        public int ExecuteDMLQuery(string sql, params SqlParameter[] parameters)
        {
            this.QueryText(sql, parameters);
            int u = this.Sqlcom.ExecuteNonQuery();
            return u;
        }

        // Every query between BeginTransaction and CommitTransaction succeeds or fails together
        public void BeginTransaction()
        {
            this.transaction = this.Sqlcon.BeginTransaction();
        }

        public void CommitTransaction()
        {
            this.transaction.Commit();
            this.transaction = null;
        }

        public void RollbackTransaction()
        {
            if (this.transaction == null)
            {
                return;
            }

            try
            {
                this.transaction.Rollback();
            }
            catch (Exception)
            {
                // The connection is already lost; SQL Server rolls the transaction back by itself
            }
            this.transaction = null;
        }

        // Makes %, _ and [ in a search box match literally inside a LIKE pattern
        public static string EscapeLike(string text)
        {
            return text.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
        }

        // True when an insert or update was refused because the value already exists
        public static bool IsDuplicateError(SqlException ex)
        {
            return ex.Number == 2627 || ex.Number == 2601;
        }
    }
}
