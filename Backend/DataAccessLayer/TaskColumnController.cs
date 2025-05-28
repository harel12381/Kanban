using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using log4net;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class TaskColumnController
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private const String TaskColumnTableName = "TaskColumn";
        private readonly string _connectionString;
        private readonly string _tableName;

        /// <summary>
        /// 
        /// </summary>
        /// <summary>
        /// Initializes a new instance of the TaskColumnController class.
        /// Sets up the connection string and table name for task column data access.
        /// </summary>
        public TaskColumnController()
        {
            Log.Info("TaskColumnController constructor called.");
            string path = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "kanban.db"));
            this._connectionString = $"Data Source={path}; Version=3;";
            this._tableName = TaskColumnTableName;
        }

    }
}
