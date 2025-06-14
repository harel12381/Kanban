using System;
using System.Data.SQLite;
using System.IO;
using System.Reflection;
using System.Reflection.PortableExecutable;
using log4net;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class ColumnController
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private const string TableName = "Column";
        private readonly string _connectionString;

        /// <summary>
        /// Initializes a new instance of ColumnController.
        /// </summary>
        public ColumnController()
        {
            Log.Info("ColumnController constructor called.");
            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db"));
            _connectionString = $"Data Source={path}; Version=3;";
            CreateTableIfNotExists();
        }

        private void CreateTableIfNotExists()
        {
            Log.Info("Creating Column table if it does not exist.");
            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand(null, connection);
            try
            {
                command.CommandText = $"CREATE TABLE IF NOT EXISTS {TableName} (" +
                $"{ColumnDAL.ColumnNameBoardId} INTEGER NOT NULL, " +
                $"{ColumnDAL.ColomnNameTitle} TEXT NOT NULL, " +
                $"{ColumnDAL.ColomnNameLimit} INTEGER NOT NULL, " +
                $"PRIMARY KEY ({ColumnDAL.ColumnNameBoardId}, {ColumnDAL.ColomnNameTitle}));";

                connection.Open();
                command.ExecuteNonQuery();
                Log.Info("Column table created successfully.");
            }
            catch (Exception ex)
            {
                Log.Error("Error creating Column table.", ex);
                throw;
            }
            finally
            {
                connection.Close();
                command.Dispose();
            }
        }

        private ColumnDAL ConvertReaderToColumnDAL(SQLiteDataReader reader)
        {
            ColumnDAL ret = new ColumnDAL(
                        (long) reader.GetValue(0),
                        reader.GetString(1),
                        reader.GetInt32(2)
                    );
            ret.IsPersisted = true;
            return ret;
        }

        /// <summary>
        /// Retrieves a column limit entry for the given board and title.
        /// </summary>
        /// <param name="boardId">The board identifier.</param>
        /// <param name="title">The column title.</param>
        /// <returns>A ColumnDAL if found; otherwise null.</returns>
        public ColumnDAL Select(long boardId, string title)
        {
            Log.Info($"Selecting Column [Board={boardId}, Title={title}].");

            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand(
                $"SELECT {ColumnDAL.ColumnNameBoardId}, {ColumnDAL.ColomnNameTitle}, {ColumnDAL.ColomnNameLimit} FROM {TableName} WHERE {ColumnDAL.ColumnNameBoardId} = @b AND {ColumnDAL.ColomnNameTitle} = @t;",
                connection);
            command.Parameters.AddWithValue("@b", boardId);
            command.Parameters.AddWithValue("@t", title);

            SQLiteDataReader reader = null;
            try
            {
                connection.Open();
                reader = command.ExecuteReader();
                if (reader.Read())
                {
                    var dal = ConvertReaderToColumnDAL(reader);
                    Log.Info($"Column found: [{ColumnDAL.ColumnNameBoardId} ={boardId}, {ColumnDAL.ColomnNameTitle} ={title}, {ColumnDAL.ColomnNameLimit} ={dal.Limit}].");
                    return dal;
                }
                else
                {
                    Log.Warn($"Column not found: [{ColumnDAL.ColumnNameBoardId} ={boardId}, {ColumnDAL.ColomnNameTitle} ={title}].");
                }
            }
            catch (Exception ex)
            {
                Log.Error($"Error selecting Column [{ColumnDAL.ColumnNameBoardId} ={boardId}, {ColumnDAL.ColomnNameTitle} ={title}].", ex);
            }
            finally
            {
                reader?.Close();
                command.Dispose();
                connection.Close();
            }
            return null;
        }

        /// <summary>
        /// Inserts a new column limit entry into the database.
        /// </summary>
        /// <param name="column">The ColumnDAL to insert.</param>
        /// <returns>True if insert succeeded; otherwise false.</returns>
        public bool Insert(ColumnDAL column)
        {
            Log.Info($"Inserting Column [{ColumnDAL.ColumnNameBoardId} ={column.BoardId}, {ColumnDAL.ColomnNameTitle} ={column.Title}, {ColumnDAL.ColomnNameLimit} ={column.Limit}].");
            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand(
                $"INSERT INTO {TableName} ({ColumnDAL.ColumnNameBoardId}, {ColumnDAL.ColomnNameTitle}, {ColumnDAL.ColomnNameLimit}) VALUES (@b, @t, @l);",
                connection);
            command.Parameters.AddWithValue("@b", column.BoardId);
            command.Parameters.AddWithValue("@t", column.Title);
            command.Parameters.AddWithValue("@l", column.Limit);

            try
            {
                connection.Open();
                int rows = command.ExecuteNonQuery();
                Log.Info($"Inserted Column, rows affected: {rows}.");
                return rows > 0;
            }
            catch (Exception ex)
            {
                Log.Error($"Error inserting Column [{ColumnDAL.ColumnNameBoardId} ={column.BoardId}, {ColumnDAL.ColomnNameTitle} ={column.Title}].", ex);
                return false;
            }
            finally
            {
                connection.Close();
                command.Dispose();
            }
        }

        /// <summary>
        /// Updates the limit of an existing column entry.
        /// </summary>
        /// <param name="column">The ColumnDAL with new limit.</param>
        /// <returns>True if update succeeded; otherwise false.</returns>
        public bool Update(ColumnDAL column)
        {
            Log.Info($"Updating Column [{ColumnDAL.ColumnNameBoardId} ={column.BoardId}, {ColumnDAL.ColomnNameTitle} ={column.Title}] to {ColumnDAL.ColomnNameLimit} ={column.Limit}.");
            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand(
                $"UPDATE {TableName} SET {ColumnDAL.ColomnNameLimit}=@l WHERE {ColumnDAL.ColumnNameBoardId}=@b AND {ColumnDAL.ColomnNameTitle}=@t;",
                connection);
            command.Parameters.AddWithValue("@l", column.Limit);
            command.Parameters.AddWithValue("@b", column.BoardId);
            command.Parameters.AddWithValue("@t", column.Title);

            try
            {
                connection.Open();
                int rows = command.ExecuteNonQuery();
                Log.Info($"Updated Column, rows affected: {rows}.");
                return rows > 0;
            }
            catch (Exception ex)
            {
                Log.Error($"Error updating Column [{ColumnDAL.ColumnNameBoardId} ={column.BoardId}, {ColumnDAL.ColomnNameTitle} ={column.Title}].", ex);
                return false;
            }
            finally
            {
                connection.Close();
                command.Dispose();
            }
        }

        /// <summary>
        /// Deletes a column limit entry from the database.
        /// </summary>
        /// <param name="boardId">The board identifier.</param>
        /// <param name="title">The column title.</param>
        /// <returns>True if delete succeeded; otherwise false.</returns>
        public bool Remove(long boardId, string title)
        {
            Log.Info($"Deleting Column [{ColumnDAL.ColumnNameBoardId} ={boardId}, {ColumnDAL.ColomnNameTitle} ={title}].");
            using var connection = new SQLiteConnection(_connectionString);
            using var command = new SQLiteCommand($"DELETE FROM {TableName} WHERE {ColumnDAL.ColumnNameBoardId}=@b AND {ColumnDAL.ColomnNameTitle}=@t;",connection);
            command.Parameters.AddWithValue("@b", boardId);
            command.Parameters.AddWithValue("@t", title);

            try
            {
                connection.Open();
                int rows = command.ExecuteNonQuery();
                Log.Info($"Deleted Column, rows affected: {rows}.");
                return rows > 0;
            }
            catch (Exception ex)
            {
                Log.Error($"Error deleting Column [{ColumnDAL.ColumnNameBoardId} ={boardId}, {ColumnDAL.ColomnNameTitle} ={title}].", ex);
                return false;
            }
            finally
            {
                connection.Close();
                command.Dispose();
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
                    command.CommandText = $"DELETE FROM {TableName};";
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