
using System;
using System.Data;
using System.Data.SqlClient;
using GeoTest.Models;

namespace GeoTest.Data
{
    public enum EmployeeDeleteOutcome
    {
        Deleted,
        Deactivated,
        AlreadyInactive,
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
                const string query = @"
                    UPDATE dbo.Employees
                    SET DepartmentID = @DepartmentID,
                        FullName = @FullName,
                        Email = @Email,
                        Phone = @Phone,
                        JoiningDate = @JoiningDate,
                        Status = @Status
                    WHERE EmployeeID = @EmployeeID;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = employee.EmployeeID;
                    command.Parameters.Add("@DepartmentID", SqlDbType.Int).Value = employee.DepartmentID;
                    command.Parameters.Add("@FullName", SqlDbType.VarChar, 50).Value = employee.FullName;
                    command.Parameters.Add("@Email", SqlDbType.VarChar, 50).Value = employee.Email;
                    command.Parameters.Add("@Phone", SqlDbType.VarChar, 10).Value = employee.Phone;
                    command.Parameters.Add("@JoiningDate", SqlDbType.Date).Value = employee.JoiningDate.Date;
                    command.Parameters.Add("@Status", SqlDbType.VarChar, 50).Value = employee.Status;

                    connection.Open();
                    return command.ExecuteNonQuery();
                }
            }
        }

        // ==========================================
        // 5. DEACTIVATE EMPLOYEE
        // ==========================================

        public int Deactivate(string employeeId)
        {
            using (SqlConnection connection = Db.GetConnection())
            {
                string query = @"
                    UPDATE dbo.Employees
                    SET Status = @Status
                    WHERE EmployeeID = @EmployeeID
                      AND Status <> @Status;";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@Status", SqlDbType.VarChar, 50
                    ).Value = "Inactive";

                    command.Parameters.Add(
                        "@EmployeeID", SqlDbType.VarChar, 50
                    ).Value = employeeId;

                    connection.Open();

                    return command.ExecuteNonQuery();
                }
            }
        }

        // ==========================================
        // 6. SAFE DELETE OR DEACTIVATE EMPLOYEE
        // ==========================================

        public EmployeeDeleteOutcome DeleteOrDeactivate(string employeeId)
        {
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

                    int dependentAccounts = 0;
                    using (SqlCommand userCountCmd = new SqlCommand(
                        "SELECT COUNT(1) FROM dbo.User_Accounts WHERE EmployeeID = @EmployeeID;",
                        connection,
                        transaction))
                    {
                        userCountCmd.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = employeeId;
                        dependentAccounts = Convert.ToInt32(userCountCmd.ExecuteScalar());
                    }

                    int dependentTransactions = 0;
                    using (SqlCommand txCountCmd = new SqlCommand(
                        "SELECT COUNT(1) FROM dbo.Inventory_Transactions WHERE EmployeeID = @EmployeeID;",
                        connection,
                        transaction))
                    {
                        txCountCmd.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = employeeId;
                        dependentTransactions = Convert.ToInt32(txCountCmd.ExecuteScalar());
                    }

                    if (dependentAccounts > 0 || dependentTransactions > 0)
                    {
                        int affected = 0;

                        using (SqlCommand deactivateEmpCmd = new SqlCommand(
                            "UPDATE dbo.Employees SET Status = @Status WHERE EmployeeID = @EmployeeID AND Status <> @Status;",
                            connection,
                            transaction))
                        {
                            deactivateEmpCmd.Parameters.Add("@Status", SqlDbType.VarChar, 50).Value = "Inactive";
                            deactivateEmpCmd.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = employeeId;
                            affected += deactivateEmpCmd.ExecuteNonQuery();
                        }

                        if (dependentAccounts > 0)
                        {
                            using (SqlCommand deactivateAccCmd = new SqlCommand(
                                "UPDATE dbo.User_Accounts SET isActive = 0 WHERE EmployeeID = @EmployeeID AND isActive = 1;",
                                connection,
                                transaction))
                            {
                                deactivateAccCmd.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = employeeId;
                                affected += deactivateAccCmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return affected > 0
                            ? EmployeeDeleteOutcome.Deactivated
                            : EmployeeDeleteOutcome.AlreadyInactive;
                    }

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
            }
        }

    }
}
