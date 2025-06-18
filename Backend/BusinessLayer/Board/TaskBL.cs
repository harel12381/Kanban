using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.DataAccessLayer;
using log4net;
using Microsoft.VisualBasic;

namespace IntroSE.Kanban.Backend.BusinessLayer.Board
{
    /// <summary>
    /// Business‑layer representation of a Kanban task.
    /// Handles validation of its core fields (title, description, due‑date) and
    /// emits log4net events for every mutating operation.
    /// </summary>
    internal class TaskBL
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private TaskDAL dto;
        private readonly long id;
        private readonly long boardId;
        private string title;
        private string description;
        private long assigneeId; 
        private readonly DateTime creationTime;
        private DateTime dueDate;

        public const int MAX_TITLE_LENGTH = 50;
        public const int MAX_DESCRIPTION_LENGTH = 300;
        public const int MIN_TITLE_LENGTH = 1;
        public const int UNASSIGNED = -1;

        /// <summary>
        /// Initializes a new instance of the <see cref="TaskBL"/> class.
        /// Creates a business-layer task with validated title, description, and due date.
        /// Sets the creation time (to now if not provided), initializes the assignee to unassigned (-1),
        /// and creates the corresponding data access layer (TaskDAL) object.
        /// Emits a log4net event upon successful creation.
        /// </summary>
        /// <param name="id">Unique identifier for the task (constant for its lifetime).</param>
        /// <param name="bid">Identifier of the board to which the task belongs.</param>
        /// <param name="title">Task title (1–50 characters, non-empty).</param>
        /// <param name="description">Task description (up to 300 characters, non-empty).</param>
        /// <param name="dueDate">Task due date (must be in the future).</param>
        /// <param name="creationTime">Optional creation timestamp; if null, uses current time.</param>
        /// <exception cref="ArgumentException">Thrown if any supplied value violates validation rules.</exception>
        public TaskBL(long id, long bid, string title, string description, DateTime dueDate)
        {
            this.id = id;
            this.boardId = bid;
            Title = title;
            Description = description;
            AssigneeId = UNASSIGNED;
            DueDate = dueDate;
            creationTime = DateTime.Now;
            Log.Info($"Task with title {title} id {id} created successfully.");
            this.dto = new TaskDAL(id, bid, title, description, -1, creationTime, dueDate);
            dto.Save();
            Log.Info($"Task with title {title} id {id} created successfully in DAL object.");
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TaskBL"/> class from a data access layer (DAL) task object.
        /// </summary>
        /// <param name="dbTask">The TaskDAL object to initialize from.</param>
        public TaskBL(TaskDAL dbTask)
        {
            this.id = dbTask.Id;
            this.boardId = dbTask.BoardId;
            this.title = dbTask.Title;
            this.description = dbTask.Description;
            this.assigneeId = dbTask.AssigneeId;
            this.creationTime = dbTask.CreationTime;
            this.dueDate = dbTask.DueDate;
            this.dto = dbTask;
            Log.Info($"Task with title {title} id {id} created successfully from DAL object.");
        }

        /// <summary>
        /// Gets or sets the task title.
        /// </summary>
        /// <exception cref="ArgumentException">Title length must be between 1 and 50 characters.</exception>
        public string Title
        {
            get => title;

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Log.Error("Critical error: Creation/Edit of task failed, description is empty or whitespace.");
                    throw new ArgumentException("Title cannot be empty or whitespace.");
                }

                if (value.Length < MIN_TITLE_LENGTH || value.Length > MAX_TITLE_LENGTH)
                {
                    Log.Error($"Critical error: Creation/Edit of task failed, title {value} is invalid.");
                    throw new ArgumentException("Title not valid");
                }

                title = value;
                if (dto != null)
                    dto.Title = value;
                Log.Info($"Task with id {id} title changed to {title}.");
            }
        }
        /// <summary>
        /// Gets or sets the task description.
        /// </summary>
        /// <exception cref="ArgumentException">Description length must not exceed 300 characters.</exception>
        public string Description {
            get => description;

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Log.Error("Critical error: Creation/Edit of task failed, description is empty or whitespace.");
                    throw new ArgumentException("Description cannot be empty or whitespace.");
                }

                if (value.Length > MAX_DESCRIPTION_LENGTH)
                {
                    Log.Error($"Critical error: Creation/Edit of task failed, description '{value}' is too long.");
                    throw new ArgumentException("Description not valid");
                }

                description = value;
                if (dto != null)
                    dto.Description = value;
                Log.Info($"Task with id {id} description changed to {description}.");
            }
        }
        /// <summary>
        /// Gets the task's unique identifier.
        /// </summary>
        public long Id { get => id; }

        /// <summary>
        /// Gets the task's unique assigneeId.
        /// </summary>
        public long AssigneeId { get => assigneeId; 
            set 
            {
                if (value == assigneeId)
                {
                    Log.Error($"Critical error: change of assigneeId failed,new assigneeId '{value}' is the same as current.");
                    throw new InvalidOperationException("cant change assigneeId to current value");
                }

                assigneeId = value;
                if (dto != null)
                    dto.AssigneeId = value;
                Log.Info($"Task with id {id} assigneeId changed to {assigneeId}.");
            } 
        }

        /// <summary>
        /// Gets the timestamp at which the task was created.
        /// </summary>
        public DateTime CreationTime { get => creationTime; }

        /// <summary>
        /// Gets or sets the task due date.
        /// </summary>
        /// <exception cref="ArgumentException">Due date cannot be set to a past time.</exception>
        public DateTime DueDate { 
            get => dueDate; 
            
            set
            {
                if (value.CompareTo(DateTime.Now) < 0)
                {
                    Log.Error($"Critical error: Creation/Edit of task failed, due date {value} is invalid.");
                    throw new ArgumentException("You cannot select a date in the past");
                }

                dueDate = value;
                if (dto != null)
                    dto.DueDate = value;
                Log.Info($"Task with id {id} due date changed to {dueDate}.");
            }
        }

        /// <summary>
        /// Edits the task's title, description, and due‑date in one call.
        /// </summary>
        /// <param name="title">New title.</param>
        /// <param name="description">New description.</param>
        /// <param name="dueDate">New due date.</param>
        public void EditTask(long userId, string title, string description, DateTime dueDate)
        {
            if (AssigneeId != UNASSIGNED && AssigneeId != userId)
            {
                Log.Error("Critical error: edit task failed, task is assigned not to the current user");
                throw new InvalidOperationException("You can only edit a task that is assigned to you or not assigned");
            }
            if (title == null && description == null)
            {
                Log.Error("Critical error: edit task failed, no changes provided.");
                throw new ArgumentException("You must provide at least one field to edit.");
            }

            if (!title.Equals(this.title))
                EditTitle(title);
            if (!description.Equals(this.description))
                EditDescription(description);
            if (!dueDate.Equals(this.dueDate))
                EditDueDate(dueDate);
            Log.Info($"Task with id {id} edited successfully.");
        }

        private void EditTitle(string title)
        {
           Title = title;
           if (dto != null)
               dto.Title = title;
           Log.Info($"Task with id {id} title changed to {title}.");
        }

        private void EditDescription(string description)
        {
            Description = description;
            if (dto != null)
                dto.Description = description;
            Log.Info($"Task with id {id} description changed to {description}.");
        }

        private void EditDueDate(DateTime dueDate)
        {
            DueDate = dueDate;
            if (dto != null)
                dto.DueDate = dueDate;
            Log.Info($"Task with id {id} due date changed to {dueDate}.");
        }

        /// <summary>
        /// Assigns the task to a user.
        /// </summary>
        /// <param name="assignerID">the assignerID</param>
        /// <param name="assigneeID">the assigneeID</param>
        public void AssignTask(long assignerID, long assigneeID)
        {
            if (AssigneeId == UNASSIGNED)
                AssigneeId = assigneeID;

            else if (AssigneeId != assigneeId)
            {
                Log.Error("Critical error: Assigning task failed, assignerId does not match assigneeId.");
                throw new InvalidOperationException("You can only assign a task to yourself or to someone else if you are the task's assignee.");
            }
            else
            {
                AssigneeId = assigneeID;
            }
            if (dto != null)
                dto.AssigneeId = assigneeID;
            Log.Info($"Task with id {id} assigned to user with id {assigneeID} by user with id {assignerID}.");
        }

        /// <summary>
        /// Returns whther the provided userID is the task's assignee or not.
        /// </summary>
        /// <param name="userID"> UserID to check if is the assignee of the task.</param>
        /// <returns></returns>
        public bool IsAssignee(long userID)
        {
            string msg = AssigneeId == userID ? $"The provided user is indeed the task's assignee, with id: {userID}" 
                : $"The provided user is NOT the task's assignee, with id: {userID}";
                
            Log.Info(msg);
            return AssigneeId == userID;
        }

        /// <summary>
        /// Progresses the task to the next column.
        /// Only the current assignee can progress the task.
        /// </summary>
        /// <param name="userId">The ID of the user attempting to progress the task.</param>
        /// <param name="column">The index of the column to progress the task to.</param>
        /// <exception cref="InvalidOperationException">Thrown if the user is not the assignee.</exception>
        public void ProgressTask(long userId, int column)
        {
            if (AssigneeId != userId)
            {
                Log.Error("Critical error: progress task failed, task is assigned not to the current user");
                throw new InvalidOperationException("You can only progress a task that is assigned to you or not assigned");
            }
            dto.Progress(column);
            Log.Info($"Task with id {id} progressed to column {column} by user {userId}.");
        }

        /// <summary>
        /// Deletes the task from the data base.
        /// </summary>
        public void Delete(long userId)
        {
            if (assigneeId != userId)
            {
                Log.Error("Critical error: delete task failed, task is assigned not to the current user");
                throw new InvalidOperationException("You can only delete a task that is assigned to you or not assigned");
            }

            dto.Delete();
            Log.Info($"Task with id {id} deleted successfully.");
        }
    }
}
