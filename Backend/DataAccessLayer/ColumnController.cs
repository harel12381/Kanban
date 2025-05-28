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
        }
    }
}
