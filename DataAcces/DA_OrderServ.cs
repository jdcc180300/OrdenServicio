
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace OrdenServicio.DataAcces
{
    public class DA_OrderServ
    {
        private SqlConnection _connection;
        private SqlConnection _connectionUdl;
        public DA_OrderServ()
        {
            string conn = Properties.Settings.Default.ConnString;
            _connection = new SqlConnection(conn);
            string conn2 = "";
            int NumConn = 0;
            string exePath = Application.StartupPath;
            string[] lines = System.IO.File.ReadAllLines(exePath + "\\OSConnect.udl");
            foreach (string line in lines)
            {
                if (NumConn == 0)
                {
                    conn2 = line;
                }
                if (NumConn == 1)
                {
                    conn2 = line;
                }
                if (NumConn == 2)
                {
                    conn2 = line;
                }
                NumConn++;
            }
            _connectionUdl = new SqlConnection(conn2);
        }
        public string ReturnConnection()
        {
            SqlConnectionStringBuilder cnnStr = new SqlConnectionStringBuilder(Properties.Settings.Default.ConnString);
            return string.Format("Domain: {0} \t Server: {1} \t Database: {2} \t Conected: {3}", Environment.UserDomainName, cnnStr.DataSource, cnnStr.InitialCatalog, Environment.MachineName);
        }

        public DataTable GetLastOS(string datehoy, string datelast, string userId)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = string.Format(@"SELECT os.OrderId, os.FolioOS, os.DateOS, sup.NameSupp, oc.NameComp, ISNULL(SUM(od.TotalPrice),0) AS Amount, os.PayTerm, os.Remarks, os.RequestBy, os.AuthorizedBy FROM OSOrderServices AS os 
                                    INNER JOIN OSSupplier AS sup ON os.SupplierId_FK = sup.SupplierId
                                    INNER JOIN OSCompany AS oc ON os.CompanyId_FK = oc.CompId
                                    LEFT OUTER JOIN OSDetails AS od ON os.OrderId = od.OrderId_FK
                                    WHERE os.DateOS BETWEEN '{0}' AND '{1}'
                                    AND os.UserId_FK = {2}
                                    AND os.Eliminated = 0
                                    GROUP BY  os.OrderId, os.FolioOS, os.DateOS, sup.NameSupp, oc.NameComp, os.PayTerm, os.Remarks, os.RequestBy, os.AuthorizedBy
                                    ORDER BY os.OrderId", datelast,datehoy,userId);
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public DataTable GetListCompany()
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT oc.CompId, oc.NameComp, oc.AddresComp, oc.LocationComp, oc.EntityComp, oc.CPComp, oc.RFCComp,
                                    oc.Attention, oc.PhoneComp, oc.Created_at, oc.Updated_at  FROM OSCompany AS oc
                                    WHERE oc.Eliminated  = 0
                                    ORDER BY oc.CompId";
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public bool DeleteCompanyOS(string compId)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"UPDATE OSCompany SET Eliminated = 1, Updated_at = GETDATE() WHERE CompId = @compId ";
                   
                    cmd.Parameters.AddWithValue("@compId", compId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message);
                return false;
            }
            finally
            {
                _connection.Close();
            }
            return true;
        }

        public bool UpdateCompanyOS(string compId, string nameComp, string addresComp, string locationComp, string entityComp, string cPComp, string rFCComp, string attention, string phoneComp, string fechahoy)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = string.Format(@"UPDATE OSCompany SET NameComp ='{0}',AddresComp = '{1}' ,LocationComp = '{2}' ,EntityComp = '{3}',
                                                        CPComp = '{4}', RFCComp = '{5}', Attention = '{6}', PhoneComp = '{7}', Updated_at = '{8}' WHERE CompId = @compId", nameComp,addresComp,locationComp,entityComp,cPComp,rFCComp,attention,phoneComp,fechahoy);

                    cmd.Parameters.AddWithValue("@compId", compId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message);
                return false;
            }
            finally
            {
                _connection.Close();
            }
            return true;
        }

        public bool saveNewCompany(string nameComp, string addresComp, string localComp, string entityComp, string cpComp, string rfcComp, string attentionComp, string phoneComp)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"INSERT INTO OSCompany(NameComp,AddresComp,LocationComp,EntityComp,CPComp, RFCComp, Attention, PhoneComp, Eliminated)
                                        VALUES (@nameComp, @addresComp, @localComp, @entityComp, @cpComp, @rfcComp, @attentionComp, @phoneComp, 0)";
                    cmd.Parameters.AddWithValue("@nameComp", nameComp);
                    cmd.Parameters.AddWithValue("@addresComp", addresComp);
                    cmd.Parameters.AddWithValue("@localComp", localComp);
                    cmd.Parameters.AddWithValue("@entityComp", entityComp);
                    cmd.Parameters.AddWithValue("@cpComp", cpComp);
                    cmd.Parameters.AddWithValue("@rfcComp", rfcComp);
                    cmd.Parameters.AddWithValue("@attentionComp", attentionComp);
                    cmd.Parameters.AddWithValue("@phoneComp", phoneComp);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message);
                return false;
            }
            finally
            {
                _connection.Close();
            }
            return true;
        }

        public DataTable GetListSupplier()
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT os.SupplierId, os.NameSupp, os.AddresSupp, os.LocationSupp, os.EntitySupp, os.Attention, os.Phone, os.Created_at, os.Updated_at FROM OSSupplier AS os
                                    WHERE os.Eliminated = 0
                                    ORDER BY os.SupplierId";
                cmd.CommandText = query;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public bool UpdateSupplierOS(string suppId, string nameSupp, string addresSupp, string locationSupp, string entitySupp, string attention, string phone, string fechahoy)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = string.Format(@"UPDATE OSSupplier SET NameSupp ='{0}',AddresSupp = '{1}' ,LocationSupp = '{2}' ,EntitySupp = '{3}',
                                                        Attention = '{4}', Phone = '{5}', Updated_at = '{6}' WHERE SupplierId = @suppId", nameSupp, addresSupp, locationSupp, entitySupp, attention, phone, fechahoy);

                    cmd.Parameters.AddWithValue("@suppId", suppId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message);
                return false;
            }
            finally
            {
                _connection.Close();
            }
            return true;
        }

        public bool DeleteSupplierOS(string suppId)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"UPDATE OSSupplier SET Eliminated = 1, Updated_at = GETDATE() WHERE SupplierId = @suppId ";

                    cmd.Parameters.AddWithValue("@suppId", suppId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message);
                return false;
            }
            finally
            {
                _connection.Close();
            }
            return true;
        }

        public bool saveNewSupplier(string nameSupp, string addresSupp, string locationSupp, string entitySupp, string attention, string phone)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"INSERT INTO OSSupplier(NameSupp,AddresSupp,LocationSupp,EntitySupp, Attention, Phone, Eliminated)
                                        VALUES (@nameSupp, @addresSupp, @locationSupp, @entitySupp, @attention, @phone, 0)";
                    cmd.Parameters.AddWithValue("@nameSupp", nameSupp);
                    cmd.Parameters.AddWithValue("@addresSupp", addresSupp);
                    cmd.Parameters.AddWithValue("@locationSupp", locationSupp);
                    cmd.Parameters.AddWithValue("@entitySupp", entitySupp);
                    cmd.Parameters.AddWithValue("@attention", attention);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message);
                return false;
            }
            finally
            {
                _connection.Close();
            }
            return true;
        }

        public TermAndUses GetTerminos()
        {
            TermAndUses termAndUses = new TermAndUses();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"SELECT (ot.LangF1+ '.- ' + ot.DescriptionEng) AS DescriptionEng FROM OSTerms AS ot ORDER BY ot.LangF1";
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt1);
                }
                termAndUses.TermEng = dt1;
                cmd.CommandText = @"SELECT (ot.LangF2+ '.- ' + ot.DescriptionEsp) AS DescriptionEng FROM OSTerms AS ot ORDER BY ot.LangF2";
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt2);
                }
                termAndUses.TermEsp = dt2;
                _connection.Close();
            }
            return termAndUses;
        }

        public Contador GetConteo(string userId)
        {
            Contador dt = new Contador();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"SELECT ISNULL(COUNT(ords.OrderId),0) AS TotalHoy FROM OSOrderServices AS ords
                                        WHERE ords.Eliminated = 0
										AND ords.UserId_FK = @userId
                                        AND ords.DateOS = CONVERT(char(10), GETDATE(),126)";

                    cmd.Parameters.AddWithValue("@userId",userId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dt.TotalHoy = reader["TotalHoy"].ToString();
                        }
                    }
                    cmd.CommandText = @"SELECT ISNULL(COUNT(oc.CompId),0) AS TotalCompany FROM OSCompany As oc 
                                            WHERE oc.Eliminated = 0";


                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dt.TotalComp = reader["TotalCompany"].ToString();
                        }
                    }
                    cmd.CommandText = @"SELECT ISNULL(COUNT(os.SupplierId),0) AS TotalSupplier FROM OSSupplier As os 
                                            WHERE os.Eliminated = 0";


                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dt.TotalSupp = reader["TotalSupplier"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally { _connection.Close(); }
            return dt;
        }

        public DataTable get_CompanyCB()
        {
            DataTable dtyear = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                _connection.Open();
                cmd.Connection = _connection;
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"SELECT oc.CompId, oc.NameComp FROM OSCompany AS oc WHERE oc.Eliminated = 0";
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dtyear);
                }
                _connection.Close();
                DataRow drtitle = dtyear.NewRow();
                drtitle["CompId"] = "0";
                drtitle["NameComp"] = "--- Seleccione una opcion ---";
                dtyear.Rows.InsertAt(drtitle, 0);
                return dtyear;
            }
        }

        public DataTable get_SupplierCB()
        {
            DataTable dtyear = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                _connection.Open();
                cmd.Connection = _connection;
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"SELECT os.SupplierId, os.NameSupp FROM OSSupplier AS os WHERE os.Eliminated = 0";
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dtyear);
                }
                _connection.Close();
                DataRow drtitle = dtyear.NewRow();
                drtitle["SupplierId"] = "0";
                drtitle["NameSupp"] = "--- Seleccione una opcion ---";
                dtyear.Rows.InsertAt(drtitle, 0);
                return dtyear;
            }
        }

        public SupplierInfo GetSuppInfo(string supplierId)
        {
            SupplierInfo dt = new SupplierInfo();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"SELECT UPPER(os.NameSupp) AS NameSupp, os.AddresSupp, UPPER(os.LocationSupp + ', ' + os.EntitySupp) AS CitySupp, os.Attention, os.Phone FROM OSSupplier AS os
                                            WHERE os.SupplierId = @supplierId
                                            AND os.Eliminated = 0";

                    cmd.Parameters.AddWithValue("@supplierId", supplierId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dt.NameSupp = reader["NameSupp"].ToString();
                            dt.AddressSupp = reader["AddresSupp"].ToString();
                            dt.CitySupp = reader["CitySupp"].ToString();
                            dt.Attention = reader["Attention"].ToString();
                            dt.PhoneSupp = reader["Phone"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally { _connection.Close(); }
            return dt;
        }

        public CompanyInfo GetCOmpInfo(string companyId)
        {
            CompanyInfo dt = new CompanyInfo();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"SELECT UPPER(oc.NameComp) AS NameComp, oc.AddresComp, UPPER(oc.LocationComp + ', ' + oc.EntityComp) AS CityComp, oc.Attention, oc.PhoneComp FROM OSCompany AS oc
                                        WHERE oc.CompId = @companyId
                                        AND oc.Eliminated = 0";

                    cmd.Parameters.AddWithValue("@companyId", companyId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dt.NameComp = reader["NameComp"].ToString();
                            dt.AddressComp = reader["AddresComp"].ToString();
                            dt.CityComp = reader["CityComp"].ToString();
                            dt.Attention = reader["Attention"].ToString();
                            dt.PhoneComp = reader["PhoneComp"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally { _connection.Close(); }
            return dt;
        }

        public List<Item> get_CurrencyCB()
        {
            List<Item> ListItems = new List<Item>();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    _connection.Open();
                    cmd.Connection = _connection;
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"SELECT oc.CurrencyId, oc.Currency FROM OSCurrency AS oc WHERE oc.Eliminated = 0";
                   
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ListItems.Add(new Item(reader.GetInt32(0), reader.GetString(1)));
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {

                _connection.Close();
            }
            return ListItems;
        }

        public DataTable LoadFormDescriptionOs(string orderId_FK)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT * FROM OS_vDescOrder AS odo WHERE odo.OrderId = @orderId_FK";
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@orderId_FK", orderId_FK);
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public DataTable LoadFormAllocOs(string orderId_FK)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = _connection;
                _connection.Open();
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                string query = @"SELECT * FROM OS_vCostAsigned AS oca WHERE oca.OrderIdA = @orderId_FK";
                cmd.CommandText = query;
                cmd.Parameters.AddWithValue("@orderId_FK", orderId_FK);
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public bool DeleteDetailOs(string detailId)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"UPDATE OSDetails SET Eliminated = 1, Updated_at = GETDATE() WHERE DetailId = @detailId ";

                    cmd.Parameters.AddWithValue("@detailId", detailId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message);
                return false;
            }
            finally
            {
                _connection.Close();
            }
            return true;
        }

        public bool DeleteCostAllOs(string costAllId)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"UPDATE OSCostAllocation SET Eliminated = 1, Updated_at = GETDATE() WHERE CostAllId = @costAllId ";

                    cmd.Parameters.AddWithValue("@costAllId", costAllId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message);
                return false;
            }
            finally
            {
                _connection.Close();
            }
            return true;
        }

        public OrderService LoadOrderServices(string orderId)
        {
            OrderService dt = new OrderService();
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"SELECT oos.OrderId, oos.FolioOS, oos.DateOS, oos.BudgetOS, oos.DeliveryDateOS, os.SupplierId, os.NameSupp, oc.CompId, oc.NameComp,
                                            oos.CurrencyIdOS, oos.ExchangeRateOS, oos.IsPayTerm, oos.PayTerm, oos.WaytoPay, oos.PaymentMethod, oos.CFDI,
	                                        oos.Remarks, oos.RequestBy, oos.AuthorizedBy, oos.ReceivedBy, oos.ApprovedBy, oos.UserId_FK FROM OSOrderServices AS oos
                                            INNER JOIN OSSupplier AS os ON oos.SupplierId_FK = os.SupplierId
                                            INNER JOIN OSCompany AS oc ON oos.CompanyId_FK = oc.CompId
                                            WHERE oos.OrderId = @orderId
                                            AND oos.Eliminated = 0";

                    cmd.Parameters.AddWithValue("@orderId", orderId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dt.OderId = reader["OrderId"].ToString();
                            dt.FolioOS = reader["FolioOS"].ToString();
                            dt.DateOS = DateTime.Parse(reader["DateOS"].ToString());
                            dt.BudgetOS = reader["BudgetOS"].ToString();
                            dt.DeliveryDateOS = DateTime.Parse(reader["DeliveryDateOS"].ToString());
                            dt.SupplierId = int.Parse(reader["SupplierId"].ToString());
                            dt.NameSupp = reader["NameSupp"].ToString();
                            dt.CompId = int.Parse(reader["CompId"].ToString());
                            dt.NameComp = reader["NameComp"].ToString();
                            dt.CurrencyIdOS = int.Parse(reader["CurrencyIdOS"].ToString());
                            dt.ExchangeRateOS = decimal.Parse(reader["ExchangeRateOS"].ToString());
                            dt.IsPayTerm = bool.Parse(reader["IsPayTerm"].ToString());
                            dt.PayTerm = reader["PayTerm"].ToString();
                            dt.WayToPay = reader["WayToPay"].ToString();
                            dt.PaymentMethod = reader["PaymentMethod"].ToString();
                            dt.CFDI = reader["CFDI"].ToString();
                            dt.Remarks = reader["Remarks"].ToString();
                            dt.RequestBy = reader["RequestBy"].ToString();
                            dt.AuthorizedBy = reader["AuthorizedBy"].ToString();
                            dt.ReceivedBy = reader["ReceivedBy"].ToString();
                            dt.ApprovedBy = reader["ApprovedBy"].ToString();
                            dt.UserId_FK = reader["UserId_FK"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally { _connection.Close(); }
            return dt;
        }

        public bool DeleteRealDetailOs(string detailId)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"DELETE FROM OSDetails WHERE DetailId = @detailId ";

                    cmd.Parameters.AddWithValue("@detailId", detailId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message);
                return false;
            }
            finally
            {
                _connection.Close();
            }
            return true;
        }

        public bool SaveOrderService(OrderService ordServ, DataTable dataDescription, DataTable dataAllocation, string orderId_FK, string userId)
        {
            SqlTransaction transaction1,transaction2;
            DataRow[] dt1 = dataDescription.Select();
            DataRow[] dt2 = dataAllocation.Select();

            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    _connection.Open();
                    cmd.Connection = _connection;
                    cmd.CommandTimeout = 300;
                    //MessageBox.Show("Antes de insertar OS");
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = @"OS_AddUpdOrdServ";
                    cmd.Parameters.Add("@FolioOS", SqlDbType.VarChar,100);
                    cmd.Parameters.Add("@DateOS", SqlDbType.Date);
                    cmd.Parameters.Add("@BudgetOS", SqlDbType.VarChar,100);
                    cmd.Parameters.Add("@DeliveryDateOS", SqlDbType.Date);
                    cmd.Parameters.Add("@SupplierId_FK", SqlDbType.Int);
                    cmd.Parameters.Add("@CompanyId_FK", SqlDbType.Int);
                    cmd.Parameters.Add("@CurrencyIdOS", SqlDbType.Int);
                    cmd.Parameters.Add("@ExchangeRateOS", SqlDbType.Decimal);
                    cmd.Parameters.Add("@IsPayTerm", SqlDbType.Bit);
                    cmd.Parameters.Add("@PayTerm", SqlDbType.VarChar, 500);
                    cmd.Parameters.Add("@WayToPay", SqlDbType.VarChar, 500);
                    cmd.Parameters.Add("@PaymentMethod", SqlDbType.VarChar, 500);
                    cmd.Parameters.Add("@CFDI", SqlDbType.VarChar, 500);
                    cmd.Parameters.Add("@Remarks", SqlDbType.VarChar, 500);
                    cmd.Parameters.Add("@RequestBy", SqlDbType.VarChar, 100);
                    cmd.Parameters.Add("@AuthorizedBy", SqlDbType.VarChar, 100);
                    cmd.Parameters.Add("@ReceivedBy", SqlDbType.VarChar, 100);
                    cmd.Parameters.Add("@ApprovedBy", SqlDbType.VarChar, 100);
                    cmd.Parameters.Add("@UserId_FK", SqlDbType.VarChar,50);
                    cmd.Parameters.Add("@OrderId_FK", SqlDbType.Int);
                    cmd.Parameters.Add("@ReturnOrderId", SqlDbType.Int);
                    cmd.Parameters["@FolioOS"].Value = ordServ.FolioOS;
                    cmd.Parameters["@DateOS"].Value = ordServ.DateOS;
                    cmd.Parameters["@BudgetOS"].Value = ordServ.BudgetOS;
                    cmd.Parameters["@DeliveryDateOS"].Value = ordServ.DeliveryDateOS;
                    cmd.Parameters["@SupplierId_FK"].Value = ordServ.SupplierId;
                    cmd.Parameters["@CompanyId_FK"].Value = ordServ.CompId;
                    cmd.Parameters["@CurrencyIdOS"].Value = ordServ.CurrencyIdOS;
                    cmd.Parameters["@ExchangeRateOS"].Value = ordServ.ExchangeRateOS;
                    cmd.Parameters["@IsPayTerm"].Value = ordServ.IsPayTerm;
                    cmd.Parameters["@PayTerm"].Value = ordServ.PayTerm;
                    cmd.Parameters["@WayToPay"].Value = ordServ.WayToPay;
                    cmd.Parameters["@PaymentMethod"].Value = ordServ.PaymentMethod;
                    cmd.Parameters["@CFDI"].Value = ordServ.CFDI;
                    cmd.Parameters["@Remarks"].Value = ordServ.Remarks;
                    cmd.Parameters["@RequestBy"].Value = ordServ.RequestBy;
                    cmd.Parameters["@AuthorizedBy"].Value = ordServ.AuthorizedBy;
                    cmd.Parameters["@ReceivedBy"].Value = ordServ.ReceivedBy;
                    cmd.Parameters["@ApprovedBy"].Value = ordServ.ApprovedBy;
                    cmd.Parameters["@UserId_FK"].Value = userId;
                    cmd.Parameters["@OrderId_FK"].Value = orderId_FK;
                    cmd.Parameters["@ReturnOrderId"].Direction = ParameterDirection.Output;
                    cmd.ExecuteNonQuery();

                    //MessageBox.Show("Despues de insertar OS");
                    //Part of uploaded files
                    if (dt1.Length > 0)
                    {
                        //MessageBox.Show("Antes de insertar OSDetail");
                        string OrderId = cmd.Parameters["@ReturnOrderId"].Value.ToString();
                        transaction1 = _connection.BeginTransaction();
                        using (SqlCommand comando = new SqlCommand())
                        {
                            comando.Connection = _connection;
                            comando.CommandTimeout = 300;
                            comando.Transaction = transaction1;
                            comando.CommandType = CommandType.StoredProcedure;
                            comando.CommandText = @"OS_AddDescriptionDetail";
                            comando.Parameters.Add("@IsSaved", SqlDbType.Bit);
                            comando.Parameters.Add("@OrderId_FK", SqlDbType.Int);
                            comando.Parameters.Add("@DetailId", SqlDbType.Int);
                            comando.Parameters.Add("@DescriptionOS", SqlDbType.VarChar, 500);
                            comando.Parameters.Add("@QuantityOS", SqlDbType.Decimal);
                            comando.Parameters.Add("@UnitPrice", SqlDbType.Decimal);
                            comando.Parameters.Add("@TypeIVA", SqlDbType.Bit);
                            comando.Parameters.Add("@CurrencyId", SqlDbType.Int);
                            comando.Parameters.Add("@ExchangeRate", SqlDbType.Decimal);
                            comando.Parameters.Add("@TotalPrice", SqlDbType.Decimal);
                            foreach (DataRow row in dt1)
                            {
                                comando.Parameters["@IsSaved"].Value = row["IsSaved"];
                                comando.Parameters["@OrderId_FK"].Value = OrderId;
                                comando.Parameters["@DetailId"].Value = row["DetailId"];
                                comando.Parameters["@DescriptionOS"].Value = row["DescriptionOS"];
                                comando.Parameters["@QuantityOS"].Value = row["QuantityOS"];
                                comando.Parameters["@UnitPrice"].Value = row["UnitPrice"];
                                comando.Parameters["@TypeIVA"].Value = row["TypeIVA"];
                                comando.Parameters["@CurrencyId"].Value = row["CurrencyId"];
                                comando.Parameters["@ExchangeRate"].Value = row["ExchangeRate"];
                                comando.Parameters["@TotalPrice"].Value = row["TotalPrice"];
                                comando.ExecuteNonQuery();
                            }
                            transaction1.Commit();

                            //MessageBox.Show("Despues de insertar OSDetail");
                        }
                    }
                    if (dt2.Length > 0)
                    {

                        //MessageBox.Show("Antes de insertar OsCost");
                        string OrderId = cmd.Parameters["@ReturnOrderId"].Value.ToString();
                        transaction2 = _connection.BeginTransaction();
                        using (SqlCommand comando = new SqlCommand())
                        {
                            comando.Connection = _connection;
                            comando.CommandTimeout = 300;
                            comando.Transaction = transaction2;
                            comando.CommandType = CommandType.StoredProcedure;
                            comando.CommandText = @"OS_AddCostAllocation";
                            comando.Parameters.Add("@IsSavedA", SqlDbType.Bit);
                            comando.Parameters.Add("@OrderId_FK", SqlDbType.Int);
                            comando.Parameters.Add("@CostAllId", SqlDbType.Int);
                            comando.Parameters.Add("@Asigned", SqlDbType.VarChar, 500);
                            comando.Parameters.Add("@PerAsing", SqlDbType.Decimal);
                            comando.Parameters.Add("@CurrencyId_FK", SqlDbType.Decimal);
                            comando.Parameters.Add("@ExchangeRateA", SqlDbType.Decimal);
                            comando.Parameters.Add("@TotalPriceA", SqlDbType.Decimal);
                            foreach (DataRow row in dt2)
                            {
                                comando.Parameters["@IsSavedA"].Value = row["IsSavedA"];
                                comando.Parameters["@OrderId_FK"].Value = OrderId;
                                comando.Parameters["@CostAllId"].Value = row["CostAllId"];
                                comando.Parameters["@Asigned"].Value = row["Asigned"];
                                comando.Parameters["@PerAsing"].Value = row["PerAsing"];
                                comando.Parameters["@CurrencyId_FK"].Value = row["CurrencyIdA"];
                                comando.Parameters["@ExchangeRateA"].Value = row["ExchangeRateA"];
                                comando.Parameters["@TotalPriceA"].Value = row["TotalPriceA"];
                                comando.ExecuteNonQuery();
                            }
                            transaction2.Commit();

                            //MessageBox.Show("Despues de insertar OsCost");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
            finally { _connection.Close(); }
            return true;
        }

        public DataTable getCompSearch()
        {
            DataTable dtyear = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                _connection.Open();
                cmd.Connection = _connection;
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"SELECT oc.CompId, oc.NameComp FROM OSCompany AS oc WHERE oc.Eliminated = 0";
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dtyear);
                }
                _connection.Close();
                DataRow drtitle = dtyear.NewRow();
                drtitle["CompId"] = "0";
                drtitle["NameComp"] = "--- Todos los receptores ---";
                dtyear.Rows.InsertAt(drtitle, 0);
                return dtyear;
            }
        }

        public DataTable get_SuppSearch()
        {
            DataTable dtyear = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                _connection.Open();
                cmd.Connection = _connection;
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"SELECT os.SupplierId, os.NameSupp FROM OSSupplier AS os WHERE os.Eliminated = 0";
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dtyear);
                }
                _connection.Close();
                DataRow drtitle = dtyear.NewRow();
                drtitle["SupplierId"] = "0";
                drtitle["NameSupp"] = "--- Todos ---";
                dtyear.Rows.InsertAt(drtitle, 0);
                return dtyear;
            }
        }

        public DataTable LoadOrderServicesMenu(string filter)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                _connection.Open();
                cmd.Connection = _connection;
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"SELECT os.OrderId, os.FolioOS, os.DateOS, os.NameSupp, os.NameComp, os.Amount, os.PayTerm, os.Remarks, os.RequestBy, os.AuthorizedBy FROM OS_vOrdServBrowser AS os " + filter;
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public DataTable ExportOrdServ(string orderId_FK)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                _connection.Open();
                cmd.Connection = _connection;
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"SELECT oos.FolioOS, oos.DateOS, oos.BudgetOS, oos.DeliveryDateOS, os.NameSupp, os.AddresSupp, os.LocationSupp+','+os.EntitySupp AS DirectionSupp, os.Attention AS AttentionSupp, os.Phone,
	                                    oc.NameComp, oc.AddresComp, oc.LocationComp+','+oc.EntityComp AS DirectionComp, oc.CPComp, oc.RFCComp, oc.Attention AS AttentionComp, oc.PhoneComp,
	                                    oos.IsPayTerm, ISNULL(oos.PayTerm,'') AS PayTerm, ISNULL(oos.WayToPay,'') AS WayToPay, ISNULL(oos.PaymentMethod,'') AS PaymentMethod, ISNULL(oos.CFDI,'') AS CFDI,
                                        oos.Remarks, oos.RequestBy, oos.AuthorizedBy, oos.ReceivedBy, oos.ApprovedBy FROM OSOrderServices AS oos
                                    INNER JOIN OSSupplier AS os ON oos.SupplierId_FK = os.SupplierId
                                    INNER JOIN OSCompany AS oc ON oos.CompanyId_FK = oc.CompId
                                    WHERE oos.OrderId = @orderId_FK";
                cmd.Parameters.AddWithValue("@orderId_FK", orderId_FK);
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();
                return dt;
            }
        }

        public DataTable GetDescriptionOS(string orderId_FK)
        {
            DataTable dt = new DataTable();
            using (SqlCommand cmd = new SqlCommand())
            {
                _connection.Open();
                cmd.Connection = _connection;
                cmd.CommandTimeout = 300;
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = @"SELECT od.DescriptionOS, od.QuantityOS, od.UnitPrice, od.TotalPrice FROM OSDetails AS od
                                        WHERE od.orderId_FK = @orderId_FK
                                        AND od.TypeIVA = 0
                                        AND od.Eliminated = 0";
                cmd.Parameters.AddWithValue("@orderId_FK", orderId_FK);
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd))
                {
                    dataAdapter.Fill(dt);
                }
                _connection.Close();

                int rowcount = dt.Rows.Count;
                if (rowcount <= 6)
                {
                    int blanks = 6 - rowcount;

                    for (int i = 1; i <= blanks; i++)
                    {
                        DataRow row = dt.NewRow();
                        row["DescriptionOS"] = "";
                        dt.Rows.Add(row);
                    }
                }else
                {
                    int blanks = 12 - rowcount;

                    for (int i = 1; i <= blanks; i++)
                    {
                        DataRow row = dt.NewRow();
                        row["DescriptionOS"] = "";
                        dt.Rows.Add(row);
                    }
                }
                return dt;
            }
        }

        public bool DeleteOrderService(string orderId)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = _connection;
                    _connection.Open();
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"UPDATE OSOrderServices SET Eliminated = 1, Updated_at = GETDATE() WHERE OrderId = @orderId ";

                    cmd.Parameters.AddWithValue("@orderId", orderId);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message);
                return false;
            }
            finally
            {
                _connection.Close();
            }
            return true;
        }

        public decimal Get_ExchangeRate(string currencyId)
        {
            decimal _ExchangeRate = 0.0M;
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    _connectionUdl.Open();
                    cmd.Connection = _connectionUdl;
                    cmd.CommandTimeout = 300;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = @"select ExchangeRate from c_ExchangeRate where currencyid = @currencyId AND [Date] = @Today";
                    cmd.Parameters.AddWithValue("@currencyId", currencyId);
                    cmd.Parameters.AddWithValue("@Today", DateTime.Now.Date);
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        _ExchangeRate = Convert.ToDecimal(result);
                    }
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message);
                return _ExchangeRate;
            }
            finally
            {
                _connectionUdl.Close();
            }
            return _ExchangeRate;
        }
    }


    public class TermAndUses
    {
        public TermAndUses() { }
        public DataTable TermEng { get; set; }
        public DataTable TermEsp { get; set; }
    }
    public class Contador
    {
        public Contador() { }
        public string TotalHoy { get; set; }
        public string TotalSupp { get; set; }
        public string TotalComp { get; set; }
    }

    public class SupplierInfo
    {
        public string NameSupp { get; set; }
        public string AddressSupp { get; set; }
        public string CitySupp { get; set; }
        public string Attention { get; set; }
        public string PhoneSupp { get; set; }
    }
    public class CompanyInfo
    {
        public string NameComp { get; set; }
        public string AddressComp { get; set; }
        public string CityComp { get; set; }
        public string Attention { get; set; }
        public string PhoneComp { get; set; }
    }

    public class OrderService
    {
        public string OderId { get; set; }
        public string FolioOS { get; set; }
        public DateTime DateOS { get; set; }
        public string BudgetOS { get; set; }
        public DateTime DeliveryDateOS { get; set; }
        public int SupplierId { get; set; }
        public string NameSupp { get; set; }
        public int CompId { get; set; }
        public string NameComp { get; set; }
        public int CurrencyIdOS { get; set; }
        public decimal ExchangeRateOS { get; set; }
        public bool IsPayTerm { get; set; }
        public string PayTerm { get; set; }
        public string WayToPay { get; set; }
        public string PaymentMethod { get; set; }
        public string CFDI { get; set; }
        public string Remarks { get; set; }
        public string RequestBy { get; set; }
        public string AuthorizedBy { get; set; }
        public string ReceivedBy { get; set; }
        public string ApprovedBy { get; set; }
        public string UserId_FK { get; set; }
    }
}
