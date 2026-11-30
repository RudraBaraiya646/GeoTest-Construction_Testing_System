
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
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string EmployeeStatus { get; set; }
        public string Designation { get; set; }
        public string Role { get; set; }
    }

    public static class AuthHelper
    {
        public const string RoleAdmin = "Admin";
        public const string RoleEmployee = "Employee";

        private const string UserSessionKey = "GeoTest.AuthenticatedUser";
        private const string RequestUserItemKey = "GeoTest.RequestVerifiedUser";
        private const string RequestUserCheckedKey = "GeoTest.RequestUserChecked";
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

                if (context.Items.Contains(RequestUserCheckedKey))
                {
                    return context.Items[RequestUserItemKey] as AuthenticatedUser;
                }

                AuthenticatedUser sessionUser = context.Session[UserSessionKey] as AuthenticatedUser;
                if (sessionUser != null)
                {
                    AuthenticatedUser verified = RefreshActiveUserFromDb(context, sessionUser.UserId);
                    context.Items[RequestUserCheckedKey] = true;
                    context.Items[RequestUserItemKey] = verified;
                    if (verified == null)
                    {
                        context.Session.Remove(UserSessionKey);
                        ExpireRememberCookie(context);
                    }
                    else
                    {
                        context.Session[UserSessionKey] = verified;
                    }
                    return verified;
                }

                AuthenticatedUser restored = TryRestoreFromRememberCookie(context);
                context.Items[RequestUserCheckedKey] = true;
                context.Items[RequestUserItemKey] = restored;
                return restored;
            }
        }

        private static AuthenticatedUser RefreshActiveUserFromDb(HttpContext context, int userId)
        {
            try
            {
                using (SqlConnection connection = Db.GetConnection())
                {
                    return LoadActiveUserById(connection, userId);
                }
            }
            catch
            {
                return null;
            }
        }

        public static string NormalizeRole(string role)
        {
            return string.Equals((role ?? string.Empty).Trim(), RoleAdmin, StringComparison.OrdinalIgnoreCase)
                ? RoleAdmin
                : RoleEmployee;
        }

        public static bool IsInactiveEmployeeStatus(string status)
        {
            return string.Equals((status ?? string.Empty).Trim(), "Inactive", StringComparison.OrdinalIgnoreCase);
        }

        public static string ResolveEmployeeDesignation(string explicitDesignation, string departmentName)
        {
            if (!string.IsNullOrWhiteSpace(explicitDesignation))
            {
                return explicitDesignation.Trim();
            }

            string dept = (departmentName ?? string.Empty).Trim();
            switch (dept.ToLowerInvariant())
            {
                case "engineering":
                    return "Engineer";
                case "laboratory":
                    return "Laboratory Technician";
                case "quality control":
                    return "Quality Analyst";
                case "administration":
                    return "Manager";
                default:
                    return string.IsNullOrWhiteSpace(dept) ? "Employee" : dept;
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
                return user != null && string.Equals(NormalizeRole(user.Role), RoleAdmin, StringComparison.OrdinalIgnoreCase);
            }
        }

        public static bool IsEmployee
        {
            get { return CurrentUser != null && !IsAdmin; }
        }

        public static bool CanManageEmployees { get { return IsAdmin; } }
        public static bool CanChangeEmployeeStatus { get { return IsAdmin; } }
        public static bool CanDeleteEmployees { get { return IsAdmin; } }
        public static bool CanDeleteMachines { get { return IsAdmin; } }
        public static bool CanDeleteReports { get { return IsAdmin; } }
        public static bool CanDeleteInventory { get { return IsAdmin; } }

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

            context.Items[RequestUserCheckedKey] = true;
            context.Items[RequestUserItemKey] = user;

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
            bool inactiveBlocked;
            return Authenticate(connection, email, password, out inactiveBlocked);
        }

        public static AuthenticatedUser Authenticate(SqlConnection connection, string email, string password, out bool isInactiveBlocked)
        {
            isInactiveBlocked = false;

            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }

            bool hasEmpDesignation = Db.ColumnExists(connection, "Employees", "Designation");
            bool hasUserDesignation = Db.ColumnExists(connection, "User_Accounts", "Designation");

            string designationSelect = hasEmpDesignation
                ? "E.Designation AS ExplicitDesignation"
                : (hasUserDesignation ? "U.Designation AS ExplicitDesignation" : "CAST(NULL AS varchar(100)) AS ExplicitDesignation");

            string query = @"
                SELECT TOP 1 U.UserID, U.EmployeeID, U.Email, U.PasswordHash,
                       U.Role, U.isActive, E.DepartmentID, E.FullName, E.Phone,
                       E.Status AS EmployeeStatus, D.DepartmentName, " + designationSelect + @"
                FROM dbo.User_Accounts U
                LEFT JOIN dbo.Employees E ON E.EmployeeID = U.EmployeeID
                LEFT JOIN dbo.Departments D ON D.DepartmentID = E.DepartmentID
                WHERE U.Email = @Email;";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = email;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read() || !VerifyPassword(password, Convert.ToString(reader["PasswordHash"])))
                    {
                        return null;
                    }

                    bool isAccountActive = reader["isActive"] != DBNull.Value && Convert.ToBoolean(reader["isActive"]);
                    string employeeId = reader["EmployeeID"] == DBNull.Value ? null : Convert.ToString(reader["EmployeeID"]);
                    string empStatus = reader["EmployeeStatus"] == DBNull.Value ? string.Empty : Convert.ToString(reader["EmployeeStatus"]);
                    bool isEmployeeActive = string.IsNullOrWhiteSpace(employeeId) || !IsInactiveEmployeeStatus(empStatus);

                    if (!isAccountActive || !isEmployeeActive)
                    {
                        isInactiveBlocked = true;
                        return null;
                    }

                    return MapAuthenticatedUser(reader);
                }
            }
        }

        public static AuthenticatedUser LoadActiveUserById(SqlConnection connection, int userId)
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }

            bool hasEmpDesignation = Db.ColumnExists(connection, "Employees", "Designation");
            bool hasUserDesignation = Db.ColumnExists(connection, "User_Accounts", "Designation");

            string designationSelect = hasEmpDesignation
                ? "E.Designation AS ExplicitDesignation"
                : (hasUserDesignation ? "U.Designation AS ExplicitDesignation" : "CAST(NULL AS varchar(100)) AS ExplicitDesignation");

            string query = @"
                SELECT TOP 1 U.UserID, U.EmployeeID, U.Email,
                       U.Role, E.DepartmentID, E.FullName, E.Phone,
                       E.Status AS EmployeeStatus, D.DepartmentName, " + designationSelect + @"
                FROM dbo.User_Accounts U
                LEFT JOIN dbo.Employees E ON E.EmployeeID = U.EmployeeID
                LEFT JOIN dbo.Departments D ON D.DepartmentID = E.DepartmentID
                WHERE U.UserID = @UserID
                  AND U.isActive = 1
                  AND (E.EmployeeID IS NULL OR UPPER(LTRIM(RTRIM(E.Status))) <> 'INACTIVE');";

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
            string departmentName = reader["DepartmentName"] == DBNull.Value ? string.Empty : Convert.ToString(reader["DepartmentName"]);
            string explicitDesignation = reader["ExplicitDesignation"] == DBNull.Value ? string.Empty : Convert.ToString(reader["ExplicitDesignation"]);

            return new AuthenticatedUser
            {
                UserId = Convert.ToInt32(reader["UserID"]),
                EmployeeId = reader["EmployeeID"] == DBNull.Value ? null : Convert.ToString(reader["EmployeeID"]),
                Email = Convert.ToString(reader["Email"]),
                FullName = reader["FullName"] == DBNull.Value ? Convert.ToString(reader["Email"]) : Convert.ToString(reader["FullName"]),
                Phone = reader["Phone"] == DBNull.Value ? string.Empty : Convert.ToString(reader["Phone"]),
                DepartmentId = reader["DepartmentID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DepartmentID"]),
                DepartmentName = departmentName,
                EmployeeStatus = reader["EmployeeStatus"] == DBNull.Value ? "Active" : Convert.ToString(reader["EmployeeStatus"]),
                Designation = ResolveEmployeeDesignation(explicitDesignation, departmentName),
                Role = NormalizeRole(Convert.ToString(reader["Role"]))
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

    public enum PermanentDeleteStatus
    {
        Deleted,
        BlockedByDependencies,
        NotFound
    }

    public sealed class PermanentDeleteResult
    {
        public PermanentDeleteStatus Status { get; set; }
        public string Message { get; set; }
    }

    public static class ModuleDeleteHelper
    {
        public static PermanentDeleteResult DeleteMachinePermanent(int machineId)
        {
            string imagePathToDelete = null;

            using (SqlConnection connection = Db.GetConnection())
            {
                connection.Open();
                bool hasImagePath = Db.ColumnExists(connection, "Machines", "ImagePath");

                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    string machineLabel;
                    string selectSql = hasImagePath
                        ? "SELECT TOP 1 MachineName, MachineCode, ImagePath FROM dbo.Machines WHERE MachineID = @MachineID;"
                        : "SELECT TOP 1 MachineName, MachineCode, CAST(NULL AS varchar(500)) AS ImagePath FROM dbo.Machines WHERE MachineID = @MachineID;";

                    using (SqlCommand selectCmd = new SqlCommand(selectSql, connection, transaction))
                    {
                        selectCmd.Parameters.Add("@MachineID", SqlDbType.Int).Value = machineId;
                        using (SqlDataReader reader = selectCmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                reader.Close();
                                transaction.Rollback();
                                return new PermanentDeleteResult
                                {
                                    Status = PermanentDeleteStatus.NotFound,
                                    Message = "Machine record not found."
                                };
                            }

                            machineLabel = Convert.ToString(reader["MachineName"]) + " (" + Convert.ToString(reader["MachineCode"]) + ")";
                            imagePathToDelete = reader["ImagePath"] == DBNull.Value ? null : Convert.ToString(reader["ImagePath"]);
                        }
                    }

                    int calibrationCount = CountByIntKey(connection, transaction, "SELECT COUNT(1) FROM dbo.Calibration WHERE MachineID = @Id;", machineId);
                    int maintenanceCount = CountByIntKey(connection, transaction, "SELECT COUNT(1) FROM dbo.Maintenance_Records WHERE MachineID = @Id;", machineId);

                    if (calibrationCount > 0 || maintenanceCount > 0)
                    {
                        transaction.Rollback();
                        string detail = BuildDependencySummary(
                            calibrationCount > 0 ? calibrationCount + " calibration record(s)" : null,
                            maintenanceCount > 0 ? maintenanceCount + " maintenance record(s)" : null);

                        return new PermanentDeleteResult
                        {
                            Status = PermanentDeleteStatus.BlockedByDependencies,
                            Message = "Cannot permanently delete machine " + machineLabel + " because it has linked " + detail + "."
                        };
                    }

                    try
                    {
                        using (SqlCommand deleteCmd = new SqlCommand("DELETE FROM dbo.Machines WHERE MachineID = @Id;", connection, transaction))
                        {
                            deleteCmd.Parameters.Add("@Id", SqlDbType.Int).Value = machineId;
                            if (deleteCmd.ExecuteNonQuery() != 1)
                            {
                                transaction.Rollback();
                                return new PermanentDeleteResult
                                {
                                    Status = PermanentDeleteStatus.NotFound,
                                    Message = "Machine record not found."
                                };
                            }
                        }

                        transaction.Commit();
                    }
                    catch (SqlException ex) when (ex.Number == 547)
                    {
                        transaction.Rollback();
                        return new PermanentDeleteResult
                        {
                            Status = PermanentDeleteStatus.BlockedByDependencies,
                            Message = "Cannot permanently delete machine " + machineLabel + " because related records depend on it."
                        };
                    }

                    TryDeleteUploadFile(imagePathToDelete, "~/Uploads/Machines");

                    return new PermanentDeleteResult
                    {
                        Status = PermanentDeleteStatus.Deleted,
                        Message = "Machine " + machineLabel + " was permanently deleted."
                    };
                }
            }
        }

        public static PermanentDeleteResult DeleteReportPermanent(int reportId)
        {
            string filePathToDelete = null;

            using (SqlConnection connection = Db.GetConnection())
            {
                connection.Open();
                bool hasFilePath = Db.ColumnExists(connection, "Reports", "FilePath");
                bool hasPdfPath = !hasFilePath && Db.ColumnExists(connection, "Reports", "PdfPath");
                string pathColSelect = hasFilePath
                    ? "FilePath"
                    : (hasPdfPath ? "PdfPath" : "CAST(NULL AS varchar(500))");

                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    string reportLabel;
                    string selectSql = "SELECT TOP 1 ReportName, " + pathColSelect + " AS StoredPath FROM dbo.Reports WHERE ReportsID = @ReportsID;";

                    using (SqlCommand selectCmd = new SqlCommand(selectSql, connection, transaction))
                    {
                        selectCmd.Parameters.Add("@ReportsID", SqlDbType.Int).Value = reportId;
                        using (SqlDataReader reader = selectCmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                reader.Close();
                                transaction.Rollback();
                                return new PermanentDeleteResult
                                {
                                    Status = PermanentDeleteStatus.NotFound,
                                    Message = "Report record not found."
                                };
                            }

                            reportLabel = Convert.ToString(reader["ReportName"]);
                            filePathToDelete = reader["StoredPath"] == DBNull.Value ? null : Convert.ToString(reader["StoredPath"]);
                        }
                    }

                    try
                    {
                        using (SqlCommand deleteCmd = new SqlCommand("DELETE FROM dbo.Reports WHERE ReportsID = @ReportsID;", connection, transaction))
                        {
                            deleteCmd.Parameters.Add("@ReportsID", SqlDbType.Int).Value = reportId;
                            if (deleteCmd.ExecuteNonQuery() != 1)
                            {
                                transaction.Rollback();
                                return new PermanentDeleteResult
                                {
                                    Status = PermanentDeleteStatus.NotFound,
                                    Message = "Report record not found."
                                };
                            }
                        }

                        transaction.Commit();
                    }
                    catch (SqlException ex) when (ex.Number == 547)
                    {
                        transaction.Rollback();
                        return new PermanentDeleteResult
                        {
                            Status = PermanentDeleteStatus.BlockedByDependencies,
                            Message = "Cannot permanently delete report \"" + reportLabel + "\" because related database records depend on it."
                        };
                    }

                    TryDeleteUploadFile(filePathToDelete, "~/Uploads/Reports");

                    return new PermanentDeleteResult
                    {
                        Status = PermanentDeleteStatus.Deleted,
                        Message = "Report \"" + reportLabel + "\" was permanently deleted."
                    };
                }
            }
        }

        public static PermanentDeleteResult DeleteInventoryItemPermanent(int itemId)
        {
            string imagePathToDelete = null;

            using (SqlConnection connection = Db.GetConnection())
            {
                connection.Open();
                bool hasImagePath = Db.ColumnExists(connection, "Inventory_Items", "ImagePath");

                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    string itemLabel;
                    string selectSql = hasImagePath
                        ? "SELECT TOP 1 ItemName, ItemCode, ImagePath FROM dbo.Inventory_Items WHERE ItemID = @ItemID;"
                        : "SELECT TOP 1 ItemName, ItemCode, CAST(NULL AS varchar(500)) AS ImagePath FROM dbo.Inventory_Items WHERE ItemID = @ItemID;";

                    using (SqlCommand selectCmd = new SqlCommand(selectSql, connection, transaction))
                    {
                        selectCmd.Parameters.Add("@ItemID", SqlDbType.Int).Value = itemId;
                        using (SqlDataReader reader = selectCmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                reader.Close();
                                transaction.Rollback();
                                return new PermanentDeleteResult
                                {
                                    Status = PermanentDeleteStatus.NotFound,
                                    Message = "Inventory item not found."
                                };
                            }

                            itemLabel = Convert.ToString(reader["ItemName"]) + " (" + Convert.ToString(reader["ItemCode"]) + ")";
                            imagePathToDelete = reader["ImagePath"] == DBNull.Value ? null : Convert.ToString(reader["ImagePath"]);
                        }
                    }

                    int txCount = CountByIntKey(connection, transaction, "SELECT COUNT(1) FROM dbo.Inventory_Transactions WHERE ItemID = @Id;", itemId);
                    if (txCount > 0)
                    {
                        transaction.Rollback();
                        return new PermanentDeleteResult
                        {
                            Status = PermanentDeleteStatus.BlockedByDependencies,
                            Message = "Cannot permanently delete inventory item " + itemLabel + " because it has " + txCount + " stock transaction record(s) in history. Deleting it would compromise stock audit integrity."
                        };
                    }

                    try
                    {
                        using (SqlCommand deleteCmd = new SqlCommand("DELETE FROM dbo.Inventory_Items WHERE ItemID = @Id;", connection, transaction))
                        {
                            deleteCmd.Parameters.Add("@Id", SqlDbType.Int).Value = itemId;
                            if (deleteCmd.ExecuteNonQuery() != 1)
                            {
                                transaction.Rollback();
                                return new PermanentDeleteResult
                                {
                                    Status = PermanentDeleteStatus.NotFound,
                                    Message = "Inventory item not found."
                                };
                            }
                        }

                        transaction.Commit();
                    }
                    catch (SqlException ex) when (ex.Number == 547)
                    {
                        transaction.Rollback();
                        return new PermanentDeleteResult
                        {
                            Status = PermanentDeleteStatus.BlockedByDependencies,
                            Message = "Cannot permanently delete inventory item " + itemLabel + " because related records depend on it."
                        };
                    }

                    TryDeleteUploadFile(imagePathToDelete, "~/Uploads/Inventory");

                    return new PermanentDeleteResult
                    {
                        Status = PermanentDeleteStatus.Deleted,
                        Message = "Inventory item " + itemLabel + " was permanently deleted."
                    };
                }
            }
        }

        private static int CountByIntKey(SqlConnection connection, SqlTransaction transaction, string sql, int id)
        {
            using (SqlCommand cmd = new SqlCommand(sql, connection, transaction))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private static string BuildDependencySummary(params string[] parts)
        {
            var nonEmpty = new System.Collections.Generic.List<string>();
            foreach (string part in parts)
            {
                if (!string.IsNullOrWhiteSpace(part))
                {
                    nonEmpty.Add(part);
                }
            }
            return string.Join(" and ", nonEmpty);
        }

        private static void TryDeleteUploadFile(string storedPath, string allowedVirtualDir)
        {
            if (string.IsNullOrWhiteSpace(storedPath))
            {
                return;
            }

            try
            {
                string trimmed = storedPath.Trim();
                if (!trimmed.StartsWith("~/", StringComparison.Ordinal) && !trimmed.StartsWith("/", StringComparison.Ordinal))
                {
                    return;
                }

                string rootPhysical = System.Web.Hosting.HostingEnvironment.MapPath(allowedVirtualDir);
                string targetPhysical = System.Web.Hosting.HostingEnvironment.MapPath(trimmed);
                if (string.IsNullOrWhiteSpace(rootPhysical) || string.IsNullOrWhiteSpace(targetPhysical))
                {
                    return;
                }

                string normalizedRoot = Path.GetFullPath(rootPhysical).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
                string normalizedTarget = Path.GetFullPath(targetPhysical);
                if (normalizedTarget.StartsWith(normalizedRoot, StringComparison.OrdinalIgnoreCase) && File.Exists(normalizedTarget))
                {
                    File.Delete(normalizedTarget);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceWarning("Non-fatal cleanup warning deleting file '{0}': {1}", storedPath, ex.Message);
            }
        }
    }
}
