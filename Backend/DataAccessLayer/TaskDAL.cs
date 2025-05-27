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
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        public long id;
        public string title;
        public string description;
        public long assigneeId;
        public DateTime creationTime;
        public DateTime dueDate;
        private TaskController controller = new TaskController();
        private bool IsPersisted = false;

        public TaskDAL(long id, string title, string description, long assigneeId, DateTime creationTime, DateTime dueDate)
        {
            Id = id;
            Title = title;
            Description = description;
            AssigneeId = assigneeId;
            CreationTime = creationTime;
            DueDate = dueDate;
        }

        /// <summary>
        /// Gets the unique identifier of the task.
        /// </summary>
        public long Id
        {
            get => id;
            private set
            {
                if (IsPersisted)
                {
                    Log.Info($"Updating Title for Task {Id}: '{id}' -> '{value}'");
                    controller.UpdateId(value);
                }

                id = value;
            }
        }

        /// <summary>
        /// Gets or sets the title of the task.
        /// When persisted, updates the title in the data source.
        /// </summary>
        public string Title
        {
            get => title;
            private set
            {
                if (IsPersisted)
                {
                    Log.Info($"Updating Title for Task {Id}: '{title}' -> '{value}'");
                    controller.UpdateTitle(value);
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
                    controller.UpdateDescription(value);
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
                    controller.UpdateAssigneeId(value);
                }

                assigneeId = value;
            }
        }

        /// <summary>
        /// Gets the creation time of the task.
        /// When persisted, updates the creation time in the data source.
        /// </summary>
        public DateTime CreationTime
        {
            get => creationTime;
            private set
            {
                if (IsPersisted)
                {
                    Log.Info($"Updating CreationTime for Task {Id}: '{creationTime}' -> '{value}'");
                    controller.UpdateCreationTime(value);
                }

                creationTime = value;
            }
        }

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
                    controller.UpdateDueDate(value);
                }

                dueDate = value;
            }
        }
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
            controller.Insert(this);
            IsPersisted = true;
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
            controller.Remove(Id);
            IsPersisted = false;
        }
    }
}
