using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace OrdenServicio.DataAcces
{
    public class DA_User
    {
        private Users _User;
        private SqlConnection _connection;
        public DA_User()
        {
            string conn = Properties.Settings.Default.ConnString;
            _connection = new SqlConnection(conn);
        }
        public string ReturnConnection()
        {
            SqlConnectionStringBuilder cnnStr = new SqlConnectionStringBuilder(Properties.Settings.Default.ConnString);
            return string.Format("Domain: {0} \t Server: {1} \t Database: {2} \t Conected: {3}", Environment.UserDomainName, cnnStr.DataSource, cnnStr.InitialCatalog, Environment.MachineName);
        }

        public Users Login(string user, string pass)
        {
            _User = new Users();
            using (SqlCommand comando = new SqlCommand())
            {
                //Ejecute Command for BD, in this case use stored procedure
                comando.Connection = _connection;
                _connection.Open();
                string sql = @"OSLoginSesion";
                comando.CommandText = sql;
                comando.CommandType = CommandType.StoredProcedure;
                comando.Parameters.Add("@UserId", SqlDbType.Int);
                comando.Parameters.Add("@UserName", SqlDbType.VarChar, 50);
                comando.Parameters.Add("@Password", SqlDbType.VarChar, 50);
                comando.Parameters.Add("@Sucess", SqlDbType.Bit);
                comando.Parameters.Add("@message", SqlDbType.VarChar, 150);
                comando.Parameters["@UserName"].Value = user;
                comando.Parameters["@Password"].Value = pass;
                comando.Parameters["@UserId"].Direction = ParameterDirection.Output;
                comando.Parameters["@Sucess"].Direction = ParameterDirection.Output;
                comando.Parameters["@message"].Direction = ParameterDirection.Output;

                comando.ExecuteNonQuery();

                _User.userId = comando.Parameters["@UserId"].Value.ToString();
                _User.success = (bool)comando.Parameters["@Sucess"].Value;
                _User.message = comando.Parameters["@message"].Value.ToString();
                _User.UserName = user;

                _connection.Close();
                return _User;
            }
        }
    }
    public class Users
    {
        public string UserName { get; set; }
        public string userId { get; set; }
        public bool success { get; set; }
        public string message { get; set; }
    }
    
}
