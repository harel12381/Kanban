using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using log4net;
using System.Reflection;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class UserController
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private const String UserTableName = "User";
        private readonly string _connectionString;
        private readonly string _tableName;

        /// <summary>
        /// Constructor for UserController.
        /// </summary>
        public UserController()
        {
            Log.Info("UserController constructor called.");   
            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db"));
            this._connectionString = $"Data Source={path}; Version=3;";
            this._tableName = UserTableName;
            CreateTableIfMissing();
        }

        /// <summary>
        /// Ensures that the "User" table exists in the database.
        /// Creates it if it is missing.
        /// </summary>
        private void CreateTableIfMissing()
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                command.CommandText = $"CREATE TABLE IF NOT EXISTS {UserTableName} (" +
                                      $"{UserDAL.UserIDColumnName} INTEGER PRIMARY KEY, " +
                                      $"{UserDAL.UserEmailColumnName} TEXT NOT NULL UNIQUE, " +
                                      $"{UserDAL.UserPasswordColumnName} TEXT NOT NULL);";
                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                    Log.Info($"Verified (or created) table '{UserTableName}' successfully.");
                }
                catch (Exception ex)
                {
                    Log.Error($"Failed to create or verify table '{UserTableName}'.", ex);
                    throw;   // Re-throw so the caller can handle it if needed.
                }
                finally
                {
                    command.Dispose();
                    connection.Close();

                }
            }
        }

        /// <summary>
        /// Converts data from the data base to a UserDAL object
        /// </summary>
        /// <param name="dataReader">TODO</param>
        /// <returns>UserDAL object based on the DB</returns>
        public UserDAL ConvertReaderToUser(SQLiteDataReader dataReader)
        {
            UserDAL ret = new UserDAL((long)dataReader.GetValue(0),
                               (string)dataReader.GetValue(1),
                               (string)dataReader.GetValue(2));
            ret.IsPersisted = true; // Mark as persisted since it was read from the database
            return ret;
        }


        /// <summary>
        /// Selects all users from the database and returns them as a list of UserDAL objects.
        /// </summary>
        /// <returns>a list of UserDAL objects.</returns>
        public List<UserDAL> SelectAll()
        {
            List<UserDAL> results = new List<UserDAL>();
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                command.CommandText = $"select * from {_tableName};";
                SQLiteDataReader dataReader = null;
                try
                {
                    connection.Open();
                    dataReader = command.ExecuteReader();
                    while (dataReader.Read())
                    {
                        results.Add(ConvertReaderToUser(dataReader));
                    }
                Log.Info("All users selected successfully.");
                }
                catch (Exception ex)
                {
                    Log.Error("Error occurred while selecting all users from the database.");
                    throw;
                }
                finally
                {
                    if (dataReader != null)
                    {
                        dataReader.Close();
                    }
                    command.Dispose();
                    connection.Close();
                }
                return results;
            }

        }

        /// <summary>
        /// Selects a user from the database by their ID and returns it as a UserDAL object.
        /// </summary>
        /// <param name="userID">The user Id</param>
        /// <returns>A UserDAL object</returns>
        public UserDAL Select(long userID)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                UserDAL result = null;
                SQLiteCommand command = new SQLiteCommand(null, connection);
                command.CommandText = $"select * from {_tableName} where {UserDAL.UserIDColumnName}=@idVal";
                SQLiteParameter idParam = new SQLiteParameter(@"idVal", userID);
                command.Parameters.Add(idParam);
                SQLiteDataReader dataReader = null;
                try
                {
                    connection.Open();
                    dataReader = command.ExecuteReader();
                    while (dataReader.Read())
                    {
                        result = ConvertReaderToUser(dataReader);
                    }
                Log.Info($"User with ID {userID} selected successfully.");  
                }
                catch (Exception ex)
                {
                    Log.Error($"Error occurred while selecting user with ID {userID} from the database.");
                    throw;
                }
                finally
                {
                    if (dataReader != null)
                        dataReader.Close();
                    command.Dispose();
                    connection.Close();
                }
                return result;
            }
        }

        /// <summary>
        /// Inserts a new user into the database.
        /// </summary>
        /// <param name="user">UserDAL instance</param>
        /// <returns>true if inserted</returns>
        public bool Insert(UserDAL user)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                int result = -1;
                try
                {
                    connection.Open();
                    command.CommandText = $"INSERT INTO {UserTableName} ({UserDAL.UserIDColumnName}, {UserDAL.UserEmailColumnName}, {UserDAL.UserPasswordColumnName}) " +
                        $"VALUES (@idVal, @emailVal, @passwordVal);";
                    SQLiteParameter idParam = new SQLiteParameter(@"idVal", user.Id);
                    SQLiteParameter emailParam = new SQLiteParameter(@"emailVal", user.Email);
                    SQLiteParameter passwordParam = new SQLiteParameter(@"passwordVal", user.Password);
                    command.Parameters.Add(idParam);
                    command.Parameters.Add(emailParam);
                    command.Parameters.Add(passwordParam);
                    result = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Log.Error($"Error occurred while inserting user with ID {user.Id} into the database.",ex);
                    return false;
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }
                if (result > 0)
                {
                    Log.Info($"User with ID {user.Id} inserted successfully.");
                }
                else
                {
                    Log.Warn($"Failed to insert user with ID {user.Id} into the database.");
                }
                return result > 0;
            }

        }

        /// <summary>
        /// Updates the password of a user in the database by their ID.
        /// </summary>
        /// <param name="userID">The user Id to update</param>
        /// <param name="Password">The password string to update</param>
        /// <returns>True if updated</returns>
        public bool UpdatePassword(long userID,string Password)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                int result = -1;
                SQLiteCommand command = new SQLiteCommand(null, connection);
                try
                {
                    connection.Open();
                    command.CommandText = $"UPDATE {UserTableName} SET {UserDAL.UserPasswordColumnName}=@passwordVal WHERE {UserDAL.UserIDColumnName}=@idVal;";
                    SQLiteParameter idParam = new SQLiteParameter(@"idVal", userID);
                    SQLiteParameter passwordParam = new SQLiteParameter(@"passwordVal", Password);
                    command.Parameters.Add(idParam);
                    command.Parameters.Add(passwordParam);
                    result = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Log.Error($"Error occurred while updating password for user with ID {userID} in the database.",ex);
                    return false;
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }
                if (result > 0)
                {
                    Log.Info($"Password for user with ID {userID} updated successfully.");
                }
                else
                {
                    Log.Warn($"Failed to update password for user with ID {userID} in the database.");
                }
                return result > 0;
            }
        }
        /// <summary>
        /// Deletes all user data from the database.
        /// </summary>
        public void DeleteAllData()
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                SQLiteCommand command = new SQLiteCommand(null, connection);
                try
                {
                    connection.Open();
                    command.CommandText = $"DELETE FROM {UserTableName};";
                    command.ExecuteNonQuery();
                    Log.Info("All user data deleted successfully.");
                }
                catch (Exception ex)
                {
                    Log.Error("Error occurred while deleting all user data from the database.", ex);
                    throw;
                }
                finally
                {
                    command.Dispose();
                    connection.Close();
                }
            }
        }
    }
}
