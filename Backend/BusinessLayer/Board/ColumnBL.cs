using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using IntroSE.Kanban.Backend.ServiceLayer;
using log4net;

namespace IntroSE.Kanban.Backend.BusinessLayer.Board
{
    /// <summary>
    /// Represents a business layer object for a single column in a Kanban board.
    /// Manages tasks for one of the three columns: Backlog, In‑Progress, or Done.
    /// </summary>
    internal class ColumnBL
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private static string[] columnName = { "backlog", "in progress", "done" };

        private string title;
        private Dictionary<long, TaskBL> tasks;
        private int limit;


        /// <summary>
        /// Initializes a new instance of the <see cref="ColumnBL"/> class.
        /// <param name="titleNum">A number representing the column name, values can be between 0 to 2. <see cref="Title"/> property.</param>
        /// </summary>
        public ColumnBL(int titleNum)
        {
            tasks = new Dictionary<long, TaskBL>();
            
            if (titleNum < 0 || titleNum > 2)
            {
                Log.Error($"Critical error: Column must be between 0 to 2.");
                throw new InvalidOperationException($"Critical error: Column must be between 0 to 2.");
            } 
            this.title = columnName[titleNum];
            this.limit = -1;
        }


        /// <summary>
        /// Gets the column's title.
        /// A value of -1 indicates no limit.
        /// </summary>      
        public string Title { get => title; }
        
        /// <summary>
        /// Gets\Sets the column's task limit.
        /// A value of -1 indicates no limit.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the new limit is lower than the current number of tasks in the column.
        public int Limit
        {
            get => limit;
            set
            {
                if (value < tasks.Count && value > 0)
                {
                    Log.Error($"Critical error: Setting column limit failed in column {title}, limit {limit} is less than the current number of tasks.");
                    throw new InvalidOperationException($"Cannot set limit to {value} because the column already contains {tasks.Count} tasks.");
                }
                    
                limit = value;
            }
        }

        /// <summary>
        /// Sets the maximum number of tasks allowed in a column.
        /// </summary>
        /// <param name="limit">The new limit. A value of -1 removes the limit.</param>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the new limit is lower than the current number of tasks in the column.
        /// </exception>
        public void SetLimit(int limit) { Limit = limit; }
    }
}
