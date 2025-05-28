using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using log4net;
using System.IO;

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

    }
}
