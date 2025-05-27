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
        private int limit;
        private static int UNLIMITED = -1;

        /// <summary>
        /// Initializes a new instance of the <see cref="ColumnBL"/> class.
        /// </summary>
        public ColumnBL()
        {
            this.limit = UNLIMITED;
        }

        /// <summary>
        /// Gets the column's task limit.
        /// A value of -1 indicates no limit.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the new limit is lower than the current number of tasks in the column.
        public int Limit
        {
            get => limit;
            set
            {
                if (value < tasks.count && value >= UNLIMITED)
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
