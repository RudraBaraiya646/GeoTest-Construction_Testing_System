
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using GeoTest.Helpers;
using GeoTest.Models;

namespace GeoTest.Data
{
    public enum EmployeeDeleteOutcome
    {
        Deleted,
        BlockedByDependencies,
        NotFound
    }

    public class EmployeeRepository
    {
        // ==========================================
        // 1. INSERT EMPLOYEE
        // ==========================================

        public int Insert(Employee employee)
        {
            using (SqlConnection connection = Db.GetConnection())
            {
                string query = @"
            INSERT INTO dbo.Employees
            (
                EmployeeID,
                DepartmentID,
                FullName,
                Email,
                Phone,
                JoiningDate,
                Status
            )
            VALUES
            (
                @EmployeeID,
                @DepartmentID,
                @FullName,
                @Email,
                @Phone,
                @JoiningDate,
                @Status
            );";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50)
                        .Value = employee.EmployeeID;

                    command.Parameters.Add("@DepartmentID", SqlDbType.Int)
                        .Value = employee.DepartmentID;

                    command.Parameters.Add("@FullName", SqlDbType.VarChar, 50)
                        .Value = employee.FullName;

                    command.Parameters.Add("@Email", SqlDbType.VarChar, 50)
                        .Value = employee.Email;

                    command.Parameters.Add("@Phone", SqlDbType.VarChar, 10)
                        .Value = employee.Phone;

                    command.Parameters.Add("@JoiningDate", SqlDbType.Date)
                        .Value = employee.JoiningDate.Date;

                    command.Parameters.Add("@Status", SqlDbType.VarChar, 50)
                        .Value = employee.Status;

                    connection.Open();

                    return command.ExecuteNonQuery();
                }
            }
        }

        // ==========================================
        // 2. GET ALL DEPARTMENTS
        // ==========================================

        public DataTable GetDepartments()
        {
            DataTable table = new DataTable();

            using (SqlConnection connection = Db.GetConnection())
            {
                string query = @"
                    SELECT
                        DepartmentID,
                        DepartmentName
                    FROM dbo.Departments
                    ORDER BY DepartmentName;";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }
                }
            }

            return table;
        }

        // ==========================================
        // 3. GET ALL EMPLOYEES WITH DEPARTMENT
        // ==========================================

        public DataTable GetAllWithDepartment()
        {
            DataTable table = new DataTable();

            using (SqlConnection connection = Db.GetConnection())
            {
                string query = @"
                    SELECT
                        E.EmployeeID,
                        E.DepartmentID,
                        D.DepartmentName,
                        E.FullName,
                        E.Email,
                        E.Phone,
                        E.JoiningDate,
                        E.Status
                    FROM dbo.Employees E
                    INNER JOIN dbo.Departments D
                        ON E.DepartmentID = D.DepartmentID
                    ORDER BY E.EmployeeID;";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }
                }
            }

            return table;
        }

        // ==========================================
        // 4. GET EMPLOYEE BY ID & UPDATE
        // ==========================================

        public Employee GetById(string employeeId)
        {
            using (SqlConnection connection = Db.GetConnection())
            using (SqlCommand command = new SqlCommand(
                "SELECT TOP 1 EmployeeID, DepartmentID, FullName, Email, Phone, JoiningDate, Status FROM dbo.Employees WHERE EmployeeID = @EmployeeID;",
                connection))
            {
                command.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = employeeId;
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return new Employee
                    {
                        EmployeeID = Convert.ToString(reader["EmployeeID"]),
                        DepartmentID = Convert.ToInt32(reader["DepartmentID"]),
                        FullName = Convert.ToString(reader["FullName"]),
                        Email = Convert.ToString(reader["Email"]),
                        Phone = Convert.ToString(reader["Phone"]),
                        JoiningDate = Convert.ToDateTime(reader["JoiningDate"]),
                        Status = Convert.ToString(reader["Status"])
                    };
                }
            }
        }

        public int Update(Employee employee)
        {
            using (SqlConnection connection = Db.GetConnection())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    const string query = @"
                        UPDATE dbo.Employees
                        SET DepartmentID = @DepartmentID,
                            FullName = @FullName,
                            Email = @Email,
                            Phone = @Phone,
                            JoiningDate = @JoiningDate,
                            Status = @Status
                        WHERE EmployeeID = @EmployeeID;";

                    int rows;
                    using (SqlCommand command = new SqlCommand(query, connection, transaction))
                    {
                        command.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = employee.EmployeeID;
                        command.Parameters.Add("@DepartmentID", SqlDbType.Int).Value = employee.DepartmentID;
                        command.Parameters.Add("@FullName", SqlDbType.VarChar, 50).Value = employee.FullName;
                        command.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = employee.Email;
                        command.Parameters.Add("@Phone", SqlDbType.VarChar, 10).Value = employee.Phone;
                        command.Parameters.Add("@JoiningDate", SqlDbType.Date).Value = employee.JoiningDate.Date;
                        command.Parameters.Add("@Status", SqlDbType.VarChar, 50).Value = employee.Status;
                        rows = command.ExecuteNonQuery();
                    }

                    if (rows > 0)
                    {
                        using (SqlCommand syncAccCmd = new SqlCommand(
                            "UPDATE dbo.User_Accounts SET isActive = @IsActive WHERE EmployeeID = @EmployeeID;",
                            connection,
                            transaction))
                        {
                            syncAccCmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = !AuthHelper.IsInactiveEmployeeStatus(employee.Status);
                            syncAccCmd.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = employee.EmployeeID;
                            syncAccCmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    return rows;
                }
            }
        }

        // ==========================================
        // 5. CHANGE EMPLOYEE STATUS (ADMIN ONLY)
        // ==========================================

        public bool ChangeStatus(string employeeId, string newStatus)
        {
            if (newStatus != "Active" && newStatus != "Inactive" && newStatus != "On Leave")
            {
                throw new ArgumentException("Unsupported employee status.", nameof(newStatus));
            }

            using (SqlConnection connection = Db.GetConnection())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    using (SqlCommand existsCmd = new SqlCommand(
                        "SELECT COUNT(1) FROM dbo.Employees WHERE EmployeeID = @EmployeeID;",
                        connection,
                        transaction))
                    {
                        existsCmd.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = employeeId;
                        if (Convert.ToInt32(existsCmd.ExecuteScalar()) == 0)
                        {
                            transaction.Rollback();
                            return false;
                        }
                    }

                    using (SqlCommand statusCmd = new SqlCommand(
                        "UPDATE dbo.Employees SET Status = @Status WHERE EmployeeID = @EmployeeID;",
                        connection,
                        transaction))
                    {
                        statusCmd.Parameters.Add("@Status", SqlDbType.VarChar, 50).Value = newStatus;
                        statusCmd.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = employeeId;
                        statusCmd.ExecuteNonQuery();
                    }

                    using (SqlCommand accountCmd = new SqlCommand(
                        "UPDATE dbo.User_Accounts SET isActive = @IsActive WHERE EmployeeID = @EmployeeID;",
                        connection,
                        transaction))
                    {
                        accountCmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = !AuthHelper.IsInactiveEmployeeStatus(newStatus);
                        accountCmd.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = employeeId;
                        accountCmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
            }
        }

        // ==========================================
        // 6. PERMANENT DELETE EMPLOYEE (NO AUTO-DEACTIVATE)
        // ==========================================

        public EmployeeDeleteOutcome DeletePermanent(string employeeId, out string blockedReason)
        {
            blockedReason = null;

            using (SqlConnection connection = Db.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    using (SqlCommand existsCmd = new SqlCommand(
                        "SELECT COUNT(1) FROM dbo.Employees WHERE EmployeeID = @EmployeeID;",
                        connection,
                        transaction))
                    {
                        existsCmd.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = employeeId;
                        if (Convert.ToInt32(existsCmd.ExecuteScalar()) == 0)
                        {
                            transaction.Rollback();
                            return EmployeeDeleteOutcome.NotFound;
                        }
                    }

                    int dependentAccounts = CountDependent(
                        connection,
                        transaction,
                        "SELECT COUNT(1) FROM dbo.User_Accounts WHERE EmployeeID = @EmployeeID;",
                        employeeId);

                    int dependentTransactions = CountDependent(
                        connection,
                        transaction,
                        "SELECT COUNT(1) FROM dbo.Inventory_Transactions WHERE EmployeeID = @EmployeeID;",
                        employeeId);

                    int dependentReports = CountDependent(
                        connection,
                        transaction,
                        "SELECT COUNT(1) FROM dbo.Reports R INNER JOIN dbo.User_Accounts U ON U.UserID = R.UserID WHERE U.EmployeeID = @EmployeeID;",
                        employeeId);

                    int dependentOtps = CountDependent(
                        connection,
                        transaction,
                        "SELECT COUNT(1) FROM dbo.Password_Reset_OTPs O INNER JOIN dbo.User_Accounts U ON U.UserID = O.UserID WHERE U.EmployeeID = @EmployeeID;",
                        employeeId);

                    if (dependentAccounts > 0 || dependentTransactions > 0 || dependentReports > 0 || dependentOtps > 0)
                    {
                        transaction.Rollback();
                        List<string> reasons = new List<string>();
                        if (dependentAccounts > 0) reasons.Add(dependentAccounts + " user account(s)");
                        if (dependentTransactions > 0) reasons.Add(dependentTransactions + " inventory transaction(s)");
                        if (dependentReports > 0) reasons.Add(dependentReports + " report(s)");
                        if (dependentOtps > 0) reasons.Add(dependentOtps + " password reset OTP record(s)");
                        blockedReason = string.Join(", ", reasons);
                        return EmployeeDeleteOutcome.BlockedByDependencies;
                    }

                    try
                    {
                        using (SqlCommand deleteCmd = new SqlCommand(
                            "DELETE FROM dbo.Employees WHERE EmployeeID = @EmployeeID;",
                            connection,
                            transaction))
                        {
                            deleteCmd.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = employeeId;
                            int deletedRows = deleteCmd.ExecuteNonQuery();
                            transaction.Commit();
                            return deletedRows > 0
                                ? EmployeeDeleteOutcome.Deleted
                                : EmployeeDeleteOutcome.NotFound;
                        }
                    }
                    catch (SqlException ex) when (ex.Number == 547)
                    {
                        transaction.Rollback();
                        blockedReason = "other dependent system records";
                        return EmployeeDeleteOutcome.BlockedByDependencies;
                    }
                }
            }
        }

        private static int CountDependent(SqlConnection connection, SqlTransaction transaction, string sql, string employeeId)
        {
            using (SqlCommand cmd = new SqlCommand(sql, connection, transaction))
            {
                cmd.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = employeeId;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

    }
}
