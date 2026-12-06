using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Login_and_Register
{
    /// <summary>
    /// Smartphone entry stored in the shared SmartphoneDB.dbo.Smartphones table (RecordType = 'PHONE').
    /// </summary>
    class Smartphone
    {
        public const string SourceApp = "Login and Register";

        private static readonly string myConn = ConfigurationManager.ConnectionStrings["SmartphoneDB"].ConnectionString;

        public string PhoneId { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public decimal Price { get; set; }
        public string OperatingSystem { get; set; }
        public string CreatedBy { get; set; }

        private const string SelectQuery =
            "SELECT PhoneId AS [Phone ID], Brand, Model, Price, OperatingSystem AS [OS], " +
            "CreatedBy AS [Entered By], SourceApp AS [Source App], CreatedAt AS [Created At], UpdatedAt AS [Updated At] " +
            "FROM dbo.Smartphones WHERE RecordType = N'PHONE' ORDER BY RecordId";
        private const string InsertQuery =
            "INSERT INTO dbo.Smartphones (RecordType, PhoneId, Brand, Model, Price, OperatingSystem, CreatedBy, SourceApp) " +
            "VALUES (N'PHONE', @PhoneId, @Brand, @Model, @Price, @OperatingSystem, @CreatedBy, @SourceApp)";
        private const string UpdateQuery =
            "UPDATE dbo.Smartphones SET Brand = @Brand, Model = @Model, Price = @Price, OperatingSystem = @OperatingSystem, " +
            "UpdatedAt = SYSDATETIME() WHERE RecordType = N'PHONE' AND PhoneId = @PhoneId";
        private const string DeleteQuery =
            "DELETE FROM dbo.Smartphones WHERE RecordType = N'PHONE' AND PhoneId = @PhoneId";

        public DataTable GetSmartphones()
        {
            var datatable = new DataTable();
            using (var con = new SqlConnection(myConn))
            using (var com = new SqlCommand(SelectQuery, con))
            using (var adapter = new SqlDataAdapter(com))
            {
                adapter.Fill(datatable);
            }
            return datatable;
        }

        public bool InsertSmartphone(Smartphone phone)
        {
            using (var con = new SqlConnection(myConn))
            using (var com = new SqlCommand(InsertQuery, con))
            {
                AddPhoneParameters(com, phone);
                com.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 50).Value = (object)phone.CreatedBy ?? DBNull.Value;
                com.Parameters.Add("@SourceApp", SqlDbType.NVarChar, 50).Value = SourceApp;
                con.Open();
                return com.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdateSmartphone(Smartphone phone)
        {
            using (var con = new SqlConnection(myConn))
            using (var com = new SqlCommand(UpdateQuery, con))
            {
                AddPhoneParameters(com, phone);
                con.Open();
                return com.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteSmartphone(Smartphone phone)
        {
            using (var con = new SqlConnection(myConn))
            using (var com = new SqlCommand(DeleteQuery, con))
            {
                com.Parameters.Add("@PhoneId", SqlDbType.NVarChar, 50).Value = phone.PhoneId;
                con.Open();
                return com.ExecuteNonQuery() > 0;
            }
        }

        private static void AddPhoneParameters(SqlCommand com, Smartphone phone)
        {
            com.Parameters.Add("@PhoneId", SqlDbType.NVarChar, 50).Value = phone.PhoneId;
            com.Parameters.Add("@Brand", SqlDbType.NVarChar, 100).Value = phone.Brand;
            com.Parameters.Add("@Model", SqlDbType.NVarChar, 100).Value = phone.Model;
            var price = com.Parameters.Add("@Price", SqlDbType.Decimal);
            price.Precision = 10;
            price.Scale = 2;
            price.Value = phone.Price;
            com.Parameters.Add("@OperatingSystem", SqlDbType.NVarChar, 20).Value = (object)phone.OperatingSystem ?? DBNull.Value;
        }
    }
}
