using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using log4net;
using System.IO;
using System.Data.SQLite;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class BoardMemberController
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private const String BoardMemberTableName = "BoardMember";
        private readonly string _connectionString;
        private readonly string _tableName;

        public BoardMemberController()
        {
            Log.Info("BoardMemberController constructor called.");
            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db"));
            this._connectionString = $"Data Source={path}; Version=3;";
            this._tableName = BoardMemberTableName;
        }

        /// <summary>
        /// Converts a SQLiteDataReader row into a BoardMemberDAL object.
        /// Expects the reader to contain BoardID and UserID columns at positions 0 and 1 respectively.
        /// </summary>
        /// <param name="dataReader">The SQLiteDataReader positioned at the row to convert.</param>
        /// <returns>A BoardMemberDAL object representing the current row in the data reader.</returns>
        public BoardMemberDAL ConvertReaderToBoardMember(SQLiteDataReader dataReader)
        {
            return new BoardMemberDAL((long)dataReader.GetValue(0), (long)dataReader.GetValue(1));
        }


    }
}
