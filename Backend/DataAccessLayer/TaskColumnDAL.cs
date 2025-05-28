using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using log4net;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class TaskColumnDAL
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private long boardId;
        private long taskId;
        private string columnName;

        private bool isPersisted = false;
        private readonly TaskColumnController controller = new TaskColumnController();

        /// <summary>
        /// Gets the unique identifier of the board associated with this task-column mapping.
        /// </summary>
        public long BoardId { get => boardId; private set => boardId = value; }
        /// <summary>
        /// Gets the unique identifier of the task associated with this task-column mapping.
        /// </summary>
        public long TaskId { get => taskId; private set => taskId = value; }
        /// <summary>
        /// Gets the name of the column associated with this task-column mapping.
        /// </summary>
        public string ColumnName { get => columnName;
            set 
            {
                if (isPersisted)
                {
                    Log.Info($"TaskColumn is persisted, updated column name for taskId {TaskId} in DB.");
                    controller.UpdateColumnName(BoardId, TaskId, value);
                }
                columnName = value;
            }
        }

        public const string BoardIdColumnName = "BoardId";
        public const string TaskIdColumnName = "TaskId";
        public const string ColumnNameColumnName = "ColumnName";

        /// <summary>
        /// Constructor for TaskColumnDAL
        /// </summary>
        /// <param name="boardId">The unique identifier of the board associated with this task-column mapping.</param>
        /// <param name="taskId">The unique identifier of the task associated with this task-column mapping.</param>
        /// <param name="columnName">The name of the column associated with this task-column mapping.</param>
        public TaskColumnDAL(long boardId, long taskId, string columnName)
        {
            BoardId = boardId;
            TaskId = taskId;
            ColumnName = columnName;
        }



    }
}
