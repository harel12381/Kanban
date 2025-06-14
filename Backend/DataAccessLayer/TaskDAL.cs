using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using log4net;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class TaskDAL
    {
        public const string IdColumnName = "Id";
        public const string BoardIdColumnName = "BoardId";
        public const string TitleColumnName = "Title";
        public const string DescriptionColumnName = "Description";
        public const string AssigneeIdColumnName = "AssigneeId";
        public const string CreationTimeColumnName = "CreationTime";
        public const string DueDateColumnName = "DueDate";

        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private long id;
        private long boardId;
        private string title;
        private string description;
        private long assigneeId;
        private DateTime creationTime;
        private DateTime dueDate;
        private TaskColumnDAL taskCol;

        private TaskController controller = new TaskController();
        public bool IsPersisted { get; set; } = false;

        public TaskDAL(long id, long boardId, string title, string description, long assigneeId, DateTime creationTime, DateTime dueDate)
        {
            Id = id;
            this.boardId = boardId;
            Title = title;
            Description = description;
            AssigneeId = assigneeId;
            CreationTime = creationTime;
            DueDate = dueDate;
            taskCol = new TaskColumnDAL(boardId, id, BoardDAL.columnNames[0]);
        }

        /// <summary>
        /// Gets the unique identifier of the task.
        /// </summary>
        public long Id
        {
            get => id;
            private set => id = value;
        }

        /// <summary>
        /// Gets the unique identifier of the board to which this task belongs.
        /// </summary>
        public long BoardId { get => boardId; private set => boardId = value; }

        /// <summary>
        /// Gets or sets the title of the task.
        /// When persisted, updates the title in the data source.
        /// </summary>
        public string Title
        {
            get => title;
            set
            {
                title = value;
                if (IsPersisted)
                {
                    Log.Info($"Updating Title for Task {Id}: '{title}' -> '{value}'");
                    controller.UpdateTitle(boardId, id, value);                
                }

            }
        }

        /// <summary>
        /// Gets or sets the description of the task.
        /// When persisted, updates the description in the data source.
        /// </summary>
        public string Description
        {
            get => description;
            set
            {
                description = value;
                if (IsPersisted)
                {
                    Log.Info($"Updating Description for Task {Id}: '{description}' -> '{value}'");
                    controller.UpdateDescription(boardId, id, value);
                }

            }
        }

        /// <summary>
        /// Gets or sets the ID of the user assigned to the task.
        /// When persisted, updates the assignee in the data source.
        /// </summary>
        public long AssigneeId
        {
            get => assigneeId;
            set
            {
                assigneeId = value;
                if (IsPersisted)
                {
                    Log.Info($"Updating AssigneeId for Task {Id}: '{assigneeId}' -> '{value}'");
                    controller.UpdateAssigneeId(boardId, id, value);
                }

            }
        }

        /// <summary>
        /// Gets the creation time of the task.
        /// When persisted, updates the creation time in the data source.
        /// </summary>
        public DateTime CreationTime
        { get => creationTime; private set => creationTime = value; }

        /// <summary>
        /// Gets or sets the due date of the task.
        /// When persisted, updates the due date in the data source.
        /// </summary>
        public DateTime DueDate
        {
            get => dueDate;
            set
            {
                if (IsPersisted)
                {
                    Log.Info($"Updating DueDate for Task {Id}: '{dueDate}' -> '{value}'");
                    controller.UpdateDueDate(boardId, id, value);     
                }

                dueDate = value;
            }
        }

        /// <summary>
        /// Gets or sets the task-column mapping for this task.
        /// </summary>
        public TaskColumnDAL TaskCol { get => taskCol; set => taskCol = value; }

        /// <summary>
        /// Persists the current task to the data source.
        /// </summary>
        public void Save()
        {
            if (IsPersisted)
            {
                Log.Error($"Attempted to save Task {Id}, but it is already persisted.");
                throw new InvalidOperationException("Task {Id} is already persisted.");
            }

            Log.Info($"Saving Task {Id} to the DB.");
            if (controller.Insert(boardId, this))
            {
                Log.Info($"Task {Id} saved successfully.");
                taskCol.Save();
                IsPersisted = true;
            }
            else
            {
                Log.Error($"Failed to save Task {Id} to the DB.");
                throw new InvalidOperationException($"Failed to save Task {Id} to the DB.");
            }
        }

        /// <summary>
        /// Moves the task to a new column by updating its column index.
        /// Throws if the task is not persisted or the column index is invalid.
        /// </summary>
        /// <param name="columnIndex">The index of the new column to move the task to.</param>
        /// <exception cref="InvalidOperationException">Thrown if the task is not persisted.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the column index is out of range.</exception>
        public void Progress(int columnIndex)
        {
            if (!IsPersisted)
            {
                Log.Warn($"Attempted to progress Task {Id}, but it is not persisted.");
                throw new InvalidOperationException($"Task {Id} is not persisted.");
            }
            if (columnIndex < 0 || columnIndex >= BoardDAL.columnNames.Length)
            {
                Log.Error($"Invalid column index: {columnIndex}. Must be between 0 and {BoardDAL.columnNames.Length - 1}.");
                throw new ArgumentOutOfRangeException(nameof(columnIndex), "Column index must be within the valid range.");
            }
            Log.Info($"Progressing Task {Id} to column '{BoardDAL.columnNames[columnIndex]}'.");
            taskCol.ColumnName = BoardDAL.columnNames[columnIndex];
        }

        /// <summary>
        /// Marks the board as persisted, indicating it has been saved to the database.
        /// </summary>
        /// <exception cref="InvalidOperationException"></exception>
        public void PersistanceTrue()
        {
            if (IsPersisted)
            {
                Log.Warn($"Attempted to mark Task {Id} as persisted, but it is already persisted.");
                throw new InvalidOperationException($"Task {Id} is already persisted.");
            }
            IsPersisted= true;
        }


        /// <summary>
        /// Deletes the current task from the data source.
        /// </summary>
        public void Delete()
        {
            if (!IsPersisted)
            {
                Log.Warn($"Attempted to delete Task {Id}, but it is not persisted.");
                throw new InvalidOperationException($"Task {Id} is not persisted.");
            }

            Log.Info($"Deleting Task {Id} from the DB.");
            if(controller.Remove(boardId, Id))
            {
                Log.Info($"Task {Id} deleted successfully.");
                taskCol.Delete();
                IsPersisted = false;
            }
            else
            {
                Log.Error($"Failed to delete Task {Id} from the DB.");
                throw new InvalidOperationException($"Failed to delete Task {Id} from the DB.");
            }
        }
    }
}
