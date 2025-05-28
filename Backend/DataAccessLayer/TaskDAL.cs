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
        private string title;
        private string description;
        private long assigneeId;
        private DateTime creationTime;
        private DateTime dueDate;
        private TaskColumnDAL taskCol;

        private TaskController controller = new TaskController();
        private bool IsPersisted = false;

        public TaskDAL(long id, long boardId, string col, string title, string description, long assigneeId, DateTime creationTime, DateTime dueDate)
        {
            Id = id;
            Title = title;
            Description = description;
            AssigneeId = assigneeId;
            CreationTime = creationTime;
            DueDate = dueDate;
            taskCol = new TaskColumnDAL(boardId, id, col);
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
        /// Gets or sets the title of the task.
        /// When persisted, updates the title in the data source.
        /// </summary>
        public string Title
        {
            get => title;
            set
            {
                if (IsPersisted)
                {
                    Log.Info($"Updating Title for Task {Id}: '{title}' -> '{value}'");
                    controller.UpdateTitle(taskCol.BoardId, id, value);                
                }

                title = value;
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
                if (IsPersisted)
                {
                    Log.Info($"Updating Description for Task {Id}: '{description}' -> '{value}'");
                    controller.UpdateDescription(taskCol.BoardId, id, value);
                }

                description = value;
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
                if (IsPersisted)
                {
                    Log.Info($"Updating AssigneeId for Task {Id}: '{assigneeId}' -> '{value}'");
                    controller.UpdateAssigneeId(taskCol.BoardId, id, value);
                }

                assigneeId = value;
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
                    controller.UpdateDueDate(taskCol.BoardId, id, value);     
                }

                dueDate = value;
            }
        }

        /// <summary>
        /// Gets or sets the task-column mapping for this task.
        /// </summary>
        public TaskColumnDAL TaskColumn
        {
            get => taskCol;
            set
            {
                if (IsPersisted)
                {
                    Log.Info($"Updating TaskColumn for Task {Id} in DB.");
                    throw new InvalidOperationException("Cannot change TaskColumn after task is persisted.");
                }

                taskCol = value;
            }
        }

        /// <summary>
        /// Persists the current task to the data source.
        /// </summary>
        public void Save(long boardId)
        {
            if (IsPersisted)
            {
                Log.Error($"Attempted to save Task {Id}, but it is already persisted.");
                throw new InvalidOperationException("Task {Id} is already persisted.");
            }

            Log.Info($"Saving Task {Id} to the DB.");
            controller.Insert(boardId, this);
            IsPersisted = true;
        }

        /// <summary>
        /// Deletes the current task from the data source.
        /// </summary>
        public void Delete(long boardId)
        {
            if (!IsPersisted)
            {
                Log.Warn($"Attempted to delete Task {Id}, but it is not persisted.");
                throw new InvalidOperationException($"Task {Id} is not persisted.");
            }

            Log.Info($"Deleting Task {Id} from the DB.");
            controller.Remove(boardId, Id);
            IsPersisted = false;
        }
    }
}
