
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Caching;
using System.Web.Security;
using System.Web.SessionState;

public static class Db
{
    private static readonly string connectionString =
        ConfigurationManager.ConnectionStrings["GeoTestDB"].ConnectionString;

    public static SqlConnection GetConnection()
    {
        return new SqlConnection(connectionString);
    }

    public static bool ColumnExists(SqlConnection connection, string tableName, string columnName)
    {
        const string query = @"
            SELECT COUNT(1)
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_SCHEMA = 'dbo'
              AND TABLE_NAME = @TableName
              AND COLUMN_NAME = @ColumnName;";

        bool shouldClose = connection.State != ConnectionState.Open;
        if (shouldClose)
        {
            connection.Open();
        }

        try
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@TableName", SqlDbType.VarChar, 128).Value = tableName;
                command.Parameters.Add("@ColumnName", SqlDbType.VarChar, 128).Value = columnName;
                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }
        finally
        {
            if (shouldClose && connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }
    }

    public static bool IsColumnNullable(SqlConnection connection, string tableName, string columnName)
    {
        const string query = @"
            SELECT IS_NULLABLE
            FROM INFORMATION_SCHEMA.COLUMNS
            WHERE TABLE_SCHEMA = 'dbo'
              AND TABLE_NAME = @TableName
              AND COLUMN_NAME = @ColumnName;";

        bool shouldClose = connection.State != ConnectionState.Open;
        if (shouldClose)
        {
            connection.Open();
        }

        try
        {
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@TableName", SqlDbType.VarChar, 128).Value = tableName;
                command.Parameters.Add("@ColumnName", SqlDbType.VarChar, 128).Value = columnName;
                object result = command.ExecuteScalar();
                return string.Equals(Convert.ToString(result), "YES", StringComparison.OrdinalIgnoreCase);
            }
        }
        finally
        {
            if (shouldClose && connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }
    }
}

namespace GeoTest.Helpers
{
    public sealed class AuthenticatedUser
    {
        public int UserId { get; set; }
        public string EmployeeId { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string DepartmentName { get; set; }
        public string Role { get; set; }
    }

    public static class AuthHelper
    {
        private const string UserSessionKey = "GeoTest.AuthenticatedUser";
        private const string RememberCookieName = "GeoTest.Remember";
        private const string FailedLoginCachePrefix = "GeoTest.LoginFail.";
        private const int MaxFailedLoginAttempts = 5;
        private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(5);

        private const int LegacySaltSize = 8;
        private const int LegacyHashSize = 24;
        private const int SaltSize = 12;
        private const int HashSize = 24;
        private const int Iterations = 100000;

        private static readonly Regex EmailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        private static readonly Regex PhoneRegex = new Regex(@"^\+?[0-9\s-]{10,15}$", RegexOptions.Compiled);

        public static AuthenticatedUser CurrentUser
        {
            get
            {
                HttpContext context = HttpContext.Current;
                if (context == null || context.Session == null)
                {
                    return null;
                }

                AuthenticatedUser sessionUser = context.Session[UserSessionKey] as AuthenticatedUser;
                if (sessionUser != null)
                {
                    return sessionUser;
                }

                return TryRestoreFromRememberCookie(context);
            }
        }

        public static bool IsAuthenticated
        {
            get { return CurrentUser != null; }
        }

        public static bool IsAdmin
        {
            get
            {
                AuthenticatedUser user = CurrentUser;
                return user != null && string.Equals(user.Role, "Admin", StringComparison.OrdinalIgnoreCase);
            }
        }

        public static bool IsValidEmail(string email, int maxLength = 50)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            string trimmed = email.Trim();
            if (trimmed.Length > maxLength || !EmailRegex.IsMatch(trimmed))
            {
                return false;
            }

            try
            {
                MailAddress parsed = new MailAddress(trimmed);
                return string.Equals(parsed.Address, trimmed, StringComparison.OrdinalIgnoreCase);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public static bool IsValidPassword(string password)
        {
            return !string.IsNullOrWhiteSpace(password) && password.Length >= 8 && password.Length <= 128;
        }

        public static bool IsValidPhone(string phone, int maxLength = 15)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                return false;
            }

            string trimmed = phone.Trim();
            return trimmed.Length <= maxLength && PhoneRegex.IsMatch(trimmed);
        }

        public static string EscapeLikePattern(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }

            return input
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("_", "[_]");
        }

        public static bool IsValidImageUpload(HttpPostedFile postedFile, out string errorMessage)
        {
            errorMessage = null;
            if (postedFile == null || postedFile.ContentLength == 0)
            {
                errorMessage = "The selected image file is empty.";
                return false;
            }

            if (postedFile.ContentLength > 5 * 1024 * 1024)
            {
                errorMessage = "Image size cannot exceed 5 MB.";
                return false;
            }

            string extension = Path.GetExtension(postedFile.FileName ?? string.Empty).ToLowerInvariant();
            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png" && extension != ".webp")
            {
                errorMessage = "Image must be JPG, JPEG, PNG, or WEBP.";
                return false;
            }

            byte[] header = new byte[12];
            long originalPos = postedFile.InputStream.Position;
            int bytesRead = postedFile.InputStream.Read(header, 0, header.Length);
            postedFile.InputStream.Position = originalPos;

            if (bytesRead < 4)
            {
                errorMessage = "Invalid image file.";
                return false;
            }

            bool isJpeg = (extension == ".jpg" || extension == ".jpeg") &&
                          header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
            bool isPng = extension == ".png" &&
                         header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;
            bool isWebp = extension == ".webp" && bytesRead >= 12 &&
                          header[0] == 'R' && header[1] == 'I' && header[2] == 'F' && header[3] == 'F' &&
                          header[8] == 'W' && header[9] == 'E' && header[10] == 'B' && header[11] == 'P';

            if (!isJpeg && !isPng && !isWebp)
            {
                errorMessage = "Uploaded file content does not match a valid image.";
                return false;
            }

            return true;
        }

        public static void RequireAuthenticated(HttpResponse response)
        {
            if (CurrentUser != null)
            {
                return;
            }

            HttpContext context = HttpContext.Current;
            response.Cache.SetCacheability(HttpCacheability.NoCache);
            response.Cache.SetNoStore();
            response.Cache.SetExpires(DateTime.UtcNow.AddYears(-1));
            response.Redirect("~/Pages/Authentication/Login.aspx", false);
            if (context != null)
            {
                response.SuppressContent = true;
                context.ApplicationInstance.CompleteRequest();
            }
        }

        public static bool RequireAdmin(HttpResponse response)
        {
            if (CurrentUser == null)
            {
                RequireAuthenticated(response);
                return false;
            }

            return IsAdmin;
        }

        public static void SignIn(HttpSessionState session, AuthenticatedUser user, bool rememberMe = false)
        {
            session.Clear();
            session[UserSessionKey] = user;

            HttpContext context = HttpContext.Current;
            if (context == null)
            {
                return;
            }

            if (rememberMe)
            {
                DateTime expires = DateTime.Now.AddDays(7);
                FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                    2,
                    user.UserId.ToString(),
                    DateTime.Now,
                    expires,
                    true,
                    user.Email ?? string.Empty);

                string encrypted = FormsAuthentication.Encrypt(ticket);
                HttpCookie cookie = new HttpCookie(RememberCookieName, encrypted)
                {
                    HttpOnly = true,
                    Expires = expires,
                    SameSite = SameSiteMode.Lax,
                    Secure = context.Request.IsSecureConnection
                };
                context.Response.Cookies.Set(cookie);
            }
            else
            {
                ExpireRememberCookie(context);
            }
        }

        public static void SignOut(HttpSessionState session, HttpResponse response)
        {
            if (session != null)
            {
                session.Clear();
                session.Abandon();
            }

            HttpContext context = HttpContext.Current;
            if (context != null)
            {
                ExpireRememberCookie(context);
                HttpCookie sessionCookie = new HttpCookie("ASP.NET_SessionId", string.Empty)
                {
                    HttpOnly = true,
                    Expires = DateTime.UtcNow.AddYears(-1)
                };
                response.Cookies.Set(sessionCookie);
            }

            response.Cache.SetCacheability(HttpCacheability.NoCache);
            response.Cache.SetNoStore();
            response.Cache.SetExpires(DateTime.UtcNow.AddYears(-1));
            response.Redirect("~/Pages/Authentication/Login.aspx", false);
            if (context != null)
            {
                response.SuppressContent = true;
                context.ApplicationInstance.CompleteRequest();
            }
        }

        private static void ExpireRememberCookie(HttpContext context)
        {
            HttpCookie expiredCookie = new HttpCookie(RememberCookieName, string.Empty)
            {
                HttpOnly = true,
                Expires = DateTime.UtcNow.AddYears(-1),
                SameSite = SameSiteMode.Lax,
                Secure = context.Request.IsSecureConnection
            };
            context.Response.Cookies.Set(expiredCookie);
        }

        private static AuthenticatedUser TryRestoreFromRememberCookie(HttpContext context)
        {
            HttpCookie cookie = context.Request.Cookies[RememberCookieName];
            if (cookie == null || string.IsNullOrWhiteSpace(cookie.Value))
            {
                return null;
            }

            try
            {
                FormsAuthenticationTicket ticket = FormsAuthentication.Decrypt(cookie.Value);
                int userId;
                if (ticket == null || ticket.Expired || !int.TryParse(ticket.Name, out userId))
                {
                    ExpireRememberCookie(context);
                    return null;
                }

                using (SqlConnection connection = Db.GetConnection())
                {
                    AuthenticatedUser user = LoadActiveUserById(connection, userId);
                    if (user == null || !string.Equals(user.Email, ticket.UserData, StringComparison.OrdinalIgnoreCase))
                    {
                        ExpireRememberCookie(context);
                        return null;
                    }

                    context.Session[UserSessionKey] = user;
                    return user;
                }
            }
            catch
            {
                ExpireRememberCookie(context);
                return null;
            }
        }

        public static bool IsLoginLockedOut(string email, string clientAddress)
        {
            string key = BuildFailureCacheKey(email, clientAddress);
            object value = HttpRuntime.Cache.Get(key);
            int attempts = value == null ? 0 : Convert.ToInt32(value);
            return attempts >= MaxFailedLoginAttempts;
        }

        public static void RecordFailedLogin(string email, string clientAddress)
        {
            string key = BuildFailureCacheKey(email, clientAddress);
            object value = HttpRuntime.Cache.Get(key);
            int attempts = (value == null ? 0 : Convert.ToInt32(value)) + 1;
            HttpRuntime.Cache.Insert(
                key,
                attempts,
                null,
                DateTime.UtcNow.Add(LockoutDuration),
                Cache.NoSlidingExpiration);
        }

        public static void ClearFailedLogins(string email, string clientAddress)
        {
            string key = BuildFailureCacheKey(email, clientAddress);
            HttpRuntime.Cache.Remove(key);
        }

        private static string BuildFailureCacheKey(string email, string clientAddress)
        {
            return FailedLoginCachePrefix + (email ?? string.Empty).Trim().ToLowerInvariant() + "|" + (clientAddress ?? string.Empty);
        }

        public static string HashPassword(string password)
        {
            byte[] salt = new byte[SaltSize];
            using (RandomNumberGenerator random = RandomNumberGenerator.Create())
            {
                random.GetBytes(salt);
            }

            using (Rfc2898DeriveBytes deriveBytes = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                byte[] hash = deriveBytes.GetBytes(HashSize);
                byte[] combined = new byte[salt.Length + hash.Length];
                Buffer.BlockCopy(salt, 0, combined, 0, salt.Length);
                Buffer.BlockCopy(hash, 0, combined, salt.Length, hash.Length);
                return Convert.ToBase64String(combined);
            }
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrWhiteSpace(storedHash))
            {
                return false;
            }

            try
            {
                byte[] combined = Convert.FromBase64String(storedHash);
                if (combined.Length == SaltSize + HashSize)
                {
                    byte[] salt = new byte[SaltSize];
                    byte[] expected = new byte[HashSize];
                    Buffer.BlockCopy(combined, 0, salt, 0, salt.Length);
                    Buffer.BlockCopy(combined, salt.Length, expected, 0, expected.Length);

                    using (Rfc2898DeriveBytes deriveBytes = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
                    {
                        byte[] actual = deriveBytes.GetBytes(HashSize);
                        return ConstantTimeEquals(actual, expected);
                    }
                }

                if (combined.Length == LegacySaltSize + LegacyHashSize)
                {
                    byte[] salt = new byte[LegacySaltSize];
                    byte[] expected = new byte[LegacyHashSize];
                    Buffer.BlockCopy(combined, 0, salt, 0, salt.Length);
                    Buffer.BlockCopy(combined, salt.Length, expected, 0, expected.Length);

                    using (Rfc2898DeriveBytes deriveBytes = new Rfc2898DeriveBytes(password, salt, Iterations))
                    {
                        byte[] actual = deriveBytes.GetBytes(LegacyHashSize);
                        return ConstantTimeEquals(actual, expected);
                    }
                }

                return false;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public static string GenerateNumericOtp()
        {
            byte[] bytes = new byte[4];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }

            uint value = BitConverter.ToUInt32(bytes, 0) % 1000000u;
            return value.ToString("D6");
        }

        public static string HashOtp(int userId, string otp)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] payload = Encoding.UTF8.GetBytes(userId + ":" + (otp ?? string.Empty).Trim());
                return Convert.ToBase64String(sha.ComputeHash(payload));
            }
        }

        public static bool VerifyOtpHash(int userId, string otp, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(otp) || string.IsNullOrWhiteSpace(storedHash))
            {
                return false;
            }

            try
            {
                byte[] expected = Convert.FromBase64String(storedHash);
                byte[] actual = Convert.FromBase64String(HashOtp(userId, otp));
                return ConstantTimeEquals(actual, expected);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        private static bool ConstantTimeEquals(byte[] actual, byte[] expected)
        {
            if (actual == null || expected == null || actual.Length != expected.Length)
            {
                return false;
            }

            int result = 0;
            for (int i = 0; i < actual.Length; i++)
            {
                result |= actual[i] ^ expected[i];
            }

            return result == 0;
        }

        public static AuthenticatedUser Authenticate(SqlConnection connection, string email, string password)
        {
            const string query = @"
                SELECT TOP 1 U.UserID, U.EmployeeID, U.Email, U.PasswordHash,
                       U.Role, E.FullName, E.Phone, D.DepartmentName
                FROM dbo.User_Accounts U
                LEFT JOIN dbo.Employees E ON E.EmployeeID = U.EmployeeID
                LEFT JOIN dbo.Departments D ON D.DepartmentID = E.DepartmentID
                WHERE U.Email = @Email AND U.isActive = 1;";

            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = email;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read() || !VerifyPassword(password, Convert.ToString(reader["PasswordHash"])))
                    {
                        return null;
                    }

                    return MapAuthenticatedUser(reader);
                }
            }
        }

        public static AuthenticatedUser LoadActiveUserById(SqlConnection connection, int userId)
        {
            const string query = @"
                SELECT TOP 1 U.UserID, U.EmployeeID, U.Email,
                       U.Role, E.FullName, E.Phone, D.DepartmentName
                FROM dbo.User_Accounts U
                LEFT JOIN dbo.Employees E ON E.EmployeeID = U.EmployeeID
                LEFT JOIN dbo.Departments D ON D.DepartmentID = E.DepartmentID
                WHERE U.UserID = @UserID AND U.isActive = 1;";

            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    return reader.Read() ? MapAuthenticatedUser(reader) : null;
                }
            }
        }

        private static AuthenticatedUser MapAuthenticatedUser(SqlDataReader reader)
        {
            return new AuthenticatedUser
            {
                UserId = Convert.ToInt32(reader["UserID"]),
                EmployeeId = reader["EmployeeID"] == DBNull.Value ? null : Convert.ToString(reader["EmployeeID"]),
                Email = Convert.ToString(reader["Email"]),
                FullName = reader["FullName"] == DBNull.Value ? Convert.ToString(reader["Email"]) : Convert.ToString(reader["FullName"]),
                Phone = reader["Phone"] == DBNull.Value ? string.Empty : Convert.ToString(reader["Phone"]),
                DepartmentName = reader["DepartmentName"] == DBNull.Value ? string.Empty : Convert.ToString(reader["DepartmentName"]),
                Role = Convert.ToString(reader["Role"])
            };
        }

        public static bool EmailExists(SqlConnection connection, string email)
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }

            using (SqlCommand command = new SqlCommand("SELECT COUNT(1) FROM dbo.User_Accounts WHERE Email = @Email;", connection))
            {
                command.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = email;
                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        public static string GetEmployeeIdForEmail(SqlConnection connection, string email)
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }

            using (SqlCommand command = new SqlCommand("SELECT TOP 1 EmployeeID FROM dbo.Employees WHERE Email = @Email;", connection))
            {
                command.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = email;
                object value = command.ExecuteScalar();
                return value == null || value == DBNull.Value ? null : Convert.ToString(value);
            }
        }
    }
}
