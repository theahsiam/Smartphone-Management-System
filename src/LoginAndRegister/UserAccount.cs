using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace Login_and_Register
{
    /// <summary>
    /// Login accounts, stored in the shared SmartphoneDB.dbo.Smartphones table as RecordType = 'USER'.
    /// Passwords are stored as salted PBKDF2-SHA256 hashes, never in plain text.
    /// </summary>
    static class UserAccount
    {
        private const int SaltBytes = 16;
        private const int HashBytes = 32;
        private const int Iterations = 100000;

        private static readonly string myConn = ConfigurationManager.ConnectionStrings["SmartphoneDB"].ConnectionString;

        public static bool Exists(string username)
        {
            using (var con = new SqlConnection(myConn))
            using (var com = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.Smartphones WHERE RecordType = N'USER' AND Username = @Username", con))
            {
                com.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                con.Open();
                return (int)com.ExecuteScalar() > 0;
            }
        }

        public static void Register(string username, string password)
        {
            var salt = new byte[SaltBytes];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(salt);

            using (var con = new SqlConnection(myConn))
            using (var com = new SqlCommand(
                "INSERT INTO dbo.Smartphones (RecordType, Username, PasswordHash, PasswordSalt, CreatedBy, SourceApp) " +
                "VALUES (N'USER', @Username, @PasswordHash, @PasswordSalt, @Username, @SourceApp)", con))
            {
                com.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                com.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 128).Value = Hash(password, salt);
                com.Parameters.Add("@PasswordSalt", SqlDbType.NVarChar, 64).Value = Convert.ToBase64String(salt);
                com.Parameters.Add("@SourceApp", SqlDbType.NVarChar, 50).Value = Smartphone.SourceApp;
                con.Open();
                com.ExecuteNonQuery();
            }
        }

        public static bool Authenticate(string username, string password)
        {
            string storedHash, storedSalt;
            using (var con = new SqlConnection(myConn))
            using (var com = new SqlCommand(
                "SELECT PasswordHash, PasswordSalt FROM dbo.Smartphones WHERE RecordType = N'USER' AND Username = @Username", con))
            {
                com.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                con.Open();
                using (var reader = com.ExecuteReader())
                {
                    if (!reader.Read()) return false;
                    storedHash = reader.GetString(0);
                    storedSalt = reader.GetString(1);
                }
            }

            var computed = Convert.FromBase64String(Hash(password, Convert.FromBase64String(storedSalt)));
            var expected = Convert.FromBase64String(storedHash);
            return FixedTimeEquals(computed, expected);
        }

        private static string Hash(string password, byte[] salt)
        {
            using (var kdf = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
                return Convert.ToBase64String(kdf.GetBytes(HashBytes));
        }

        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            var diff = 0;
            for (var i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
