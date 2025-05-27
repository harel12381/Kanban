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
        }

        /// <summary>
        /// Converts data from the data base to a UserDAL object
        /// </summary>
        /// <param name="dataReader">TODO</param>
        /// <returns>UserDAL object based on the DB</returns>
        public UserDAL ConvertReaderToUser(SQLiteDataReader dataReader)
        {
            return new UserDAL((long)dataReader.GetValue(0),
                               (string)dataReader.GetValue(1),
                               (string)dataReader.GetValue(2));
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
                }
                catch (Exception ex)
                {
                    Log.Error("Error occurred while selecting all users from the database.", ex);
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
                Log.Info("All users selected successfully.");
                return results;
            }

        }

        /// <summary>
        /// Selects a user from the database by their ID and returns it as a UserDAL object.
        /// </summary>
        /// <param name="userID"></param>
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
                }
                catch (Exception ex)
                {
                    Log.Error($"Error occurred while selecting user with ID {userID} from the database.", ex);
                }
                finally
                {
                    if (dataReader != null)
                        dataReader.Close();
                    command.Dispose();
                    connection.Close();
                }
                Log.Info($"User with ID {userID} selected successfully.");  
                return result;
            }
        }

    }
}
