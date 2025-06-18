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

        public bool IsPersisted { get; set; } = false;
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
        public string ColumnName
        {
            get => columnName;
            set
            {
                if (IsPersisted)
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

        /// <summary>
        /// Saves the current TaskColumnDAL instance to the database if it has not already been persisted.
        /// Logs the operation and updates the IsPersisted flag accordingly.
        /// </summary>
        public void Save()
        {
            if (!IsPersisted)
            {
                Log.Info($"Saving TaskColumn with TaskId {TaskId} to the database.");
                if (controller.Insert(this))
                {
                    Log.Info($"TaskColumn with TaskId {TaskId} saved successfully.");
                    IsPersisted = true;
                }
                else
                {
                    Log.Error($"Failed to save TaskColumn with TaskId {TaskId} to the database.");
                    throw new Exception($"Failed to save TaskColumn with TaskId {TaskId} to the database.");
                }
            }
            else
            {
                Log.Warn($"TaskColumn with TaskId {TaskId} is already persisted, no need to save again.");
            }
        }


        /// <summary>
        /// Deletes the current TaskColumnDAL instance from the database if it has been persisted.
        /// Logs the operation and updates the IsPersisted flag accordingly.
        /// </summary>
        public void Delete()
        {
            if (IsPersisted)
            {
                Log.Info($"Deleting TaskColumn with TaskId {TaskId} from the database.");
                if (controller.Delete(BoardId, TaskId))
                {
                    IsPersisted = false;
                    Log.Info($"TaskColumn with TaskId {TaskId} deleted successfully.");
                }
                else
                {
                    Log.Error($"Failed to delete TaskColumn with TaskId {TaskId} from the database.");
                    throw new Exception($"Failed to delete TaskColumn with TaskId {TaskId} from the database.");
                }
            }
            else
            {
                Log.Warn($"TaskColumn with TaskId {TaskId} is not persisted, cannot delete.");
            }
        }
    }
}
