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

    }
}
