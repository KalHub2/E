using System;
using System.Data.OleDb;
using StroyMaterialsWinForms.Models;

namespace StroyMaterialsWinForms.Data
{
    public sealed class UserRepository
    {
        public UserSession Authenticate(string login, string password)
        {
            const string sql = @"SELECT u.UserId, (u.LastName & ' ' & u.FirstName & IIF(u.MiddleName IS NULL OR u.MiddleName = '', '', ' ' & u.MiddleName)) AS FullName, u.Login, r.RoleName
FROM Users AS u INNER JOIN Roles AS r ON u.RoleId = r.RoleId
WHERE u.Login = ? AND u.UserPassword = ?";

            using (OleDbConnection connection = Db.CreateConnection())
            using (OleDbCommand command = new OleDbCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@login", login);
                command.Parameters.AddWithValue("@password", password);
                connection.Open();

                using (OleDbDataReader reader = command.ExecuteReader())
                {
                    if (reader == null || !reader.Read())
                    {
                        return null;
                    }

                    return new UserSession
                    {
                        UserId = Convert.ToInt32(reader["UserId"]),
                        FullName = Convert.ToString(reader["FullName"]),
                        Login = Convert.ToString(reader["Login"]),
                        RoleName = Convert.ToString(reader["RoleName"]),
                        IsGuest = false
                    };
                }
            }
        }
    }
}
