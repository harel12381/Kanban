using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using IntroSE.Kanban.Backend.DataAccessLayer;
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
        public static string[] columnName = { "backlog", "in progress", "done" };

        private string title;
        private ColumnDAL dto;
        private Dictionary<long, TaskBL> tasks;
        private int limit;
        private const int UNLIMITED = -1;


        /// <summary>
        /// Initializes a new instance of the <see cref="ColumnBL"/> class.
        /// <param name="titleNum">A number representing the column name, values can be between 0 to 2. <see cref="Title"/> property.</param>
        /// </summary>
        public ColumnBL(int titleNum, long boardId)
        {
            tasks = new Dictionary<long, TaskBL>();
            
            if (titleNum < BoardBL.BACKLOG_COLUMN || titleNum > BoardBL.DONE_COLUMN)
            {
                Log.Error($"Critical error: Column must be between 0 to 2.");
                throw new InvalidOperationException($"Critical error: Column must be between 0 to 2.");
            } 
            this.title = columnName[titleNum];
            this.limit = UNLIMITED;
            dto = new ColumnDAL(boardId, title, limit);
            dto.Save();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ColumnBL"/> class using an existing ColumnDAL object.
        /// </summary>
        /// <param name="dto"> the db object to be load from of type <see cref="ColumnDAL"/> </param>
        public ColumnBL(ColumnDAL dto)
        {
            this.title = dto.Title;
            this.limit = dto.Limit;
            this.dto = dto;
            tasks = new Dictionary<long, TaskBL>();
            Log.Info($"Column with title: {title} was created successfully.");
        }


        /// <summary>
        /// Gets the column's title.
        /// </summary>      
        public string Title { get => title; private set => title = value; }
        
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
                if ( value < UNLIMITED)
                {
                    Log.Error($"Critical error: Setting column limit failed in column {title}, limit {limit} is not a proper value.");
                    throw new InvalidOperationException($"The limit must be {UNLIMITED} for unlimited tasks or more. The provided limit it: {limit}");
                }
              
                else if (value < tasks.Count && value != UNLIMITED)
                {
                    Log.Error($"Critical error: Setting column limit failed in column {title}, limit {limit} is less than the current number of tasks.");
                    throw new InvalidOperationException($"Cannot set limit to {value} because the column already contains {tasks.Count} tasks.");
                }
                    
                if (dto != null)
                    dto.Limit = value;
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
        public void SetLimit(int limit)
        {
            Limit = limit;
            Log.Info($"Limit for column: {title} was succesfully set to: {limit}.");
        }

        /// <summary>
        /// Inserts a new task into the column.
        /// </summary>
        /// <param name="toInsert">The task to add.</param>
        /// <exception cref="ArgumentException">
        /// Thrown when a task with the same ID already exists in the column.
        /// </exception>
        public void InsertTask(TaskBL toInsert)
        {
            if(!IsAbleToAdd())
            {
                Log.Error($"Column already at max capacity, with: {tasks.Count} tasks in the column: {title}.");
                throw new InvalidOperationException($"Column already at max capacity, with: {tasks.Count} tasks in the column: {title}.");
            }
            
            if(tasks.ContainsKey(toInsert.Id))
            {
                Log.Error($"An element with the same key: {toInsert.Id}, already exists in the column: {title}.");
                throw new ArgumentException($"An element with the same key already exists in the colum: {title}.");
            }

            Log.Info($"Task with id: {toInsert.Id} was inserted succesfully to the column.");
            tasks.Add(toInsert.Id, toInsert);
        }

        /// <summary>
        /// Removes and returns a task from the column.
        /// </summary>
        /// <param name="userID">The ID of the user attempting removal.</param>
        /// <param name="taskID">The ID of the task to remove.</param>
        /// <returns>The removed <see cref="TaskBL"/>, or <c>null</c> if not found.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the specified user is not the assignee of the task.
        /// </exception>
        public TaskBL RemoveTask(long userID, long taskID)
        {
            if (!tasks.ContainsKey(taskID))
                return null;
            
            TaskBL taskToRemove = tasks[taskID];
            if (!taskToRemove.IsAssignee(userID))
            {
                Log.Error($"Only the task's assignee can remove the task! Assignee's id: {userID}, task id: {taskID}");
                throw new InvalidOperationException("Only the task's assignee can remove the task!");
            }
            
            tasks.Remove(taskID);
            Log.Info($"Task with id: {taskID} was deleted succesfully.");
            return taskToRemove;
        }

        /// <summary>
        /// Retrieves a task by its ID without removing it.
        /// </summary>
        /// <param name="taskID">The ID of the task to retrieve.</param>
        /// <returns>The <see cref="TaskBL"/>, or <c>null</c> if not found.</returns>
        public TaskBL GetTask(long taskID)
        {
            if (!tasks.ContainsKey(taskID))
                return null;

            Log.Info($"Task with id {taskID} got successfully.");
            return tasks[taskID];
        }

        /// <summary>
        /// Retrieves a dictionary of tasks in the column.
        /// </summary>
        /// <returns>
        /// A dictionary where the key is thetask ID,
        /// and the value is TaskBL.
        /// </returns>
        public Dictionary<long, TaskBL> ListColumn()
        {
            Log.Info($"The dictionary containing the tasks in the column returned.");
            return tasks;
        }

        /// <summary>
        /// Returns the number of tasks in the column.
        /// </summary>
        public int GetLenght()
        {
            Log.Info($"The number of the tasks in the column returned.");
            return tasks.Count;
        }

        /// <summary>
        /// Determines if a new task can be added to the column based on the current limit.
        /// </summary>
        /// <returns>True if a task can be added; otherwise, false.</returns>
        public bool IsAbleToAdd()
        {
            if (limit != UNLIMITED && tasks.Count >= limit)
            {
                Log.Error($"Column already at max capacity, with: {tasks.Count} tasks in the column: {title}.");
                return false;
            }
            return true;
        }
    }
}
