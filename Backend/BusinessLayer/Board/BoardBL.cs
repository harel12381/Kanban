using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.DataAccessLayer;
using log4net;

namespace IntroSE.Kanban.Backend.BusinessLayer.Board
{
    /// <summary>
    /// Represents a Kanban board business layer object.
    /// Handles tasks distribution across three columns: Backlog(0), In‑Progress(1) and Done(2).
    /// </summary>
    internal class BoardBL
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly long boardID;
        private BoardDAL dto;
        private long ownerID;
        private string name;
        private List<long> members;
        private long nextTaskID;
        private ColumnBL[] columns;

        public const int NUMBER_OF_COLUMNS = 3;
        public const int BACKLOG_COLUMN = 0;
        public const int INPROGRES_COLUMN = 1;
        public const int DONE_COLUMN = 2;

        /// <summary>
        /// Initializes a new instance of the <see cref="BoardBL"/> class.
        /// </summary>
        /// <param name="id">Unique identifier that will be exposed via the <see cref="Id"/> property.</param>
        /// <param name="name">Human‑readable name for the board.</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="name"/> is null or empty.</exception>
        public BoardBL(long id, long ownerID, string name)
        {
            this.boardID = id;
            OwnerID = ownerID;
            Name = name;
            members = new List<long>();
            members.Add(ownerID);
            nextTaskID = 0;
            columns = new ColumnBL[NUMBER_OF_COLUMNS];
            dto = new BoardDAL(id, ownerID, name, nextTaskID);
            for (int i = 0; i < NUMBER_OF_COLUMNS; i++)
            {
                columns[i] = new ColumnBL(dto.Columns[i]);
            }
            dto.Save();

            Log.Info($"Board with name {name} and id {boardID} created successfully.");
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BoardBL"/> class from an existing <see cref="BoardDAL"/> object.
        /// </summary>
        /// <param name="boardDAL"></param>
        public BoardBL(BoardDAL boardDAL)
        {
            this.dto = boardDAL;
            this.boardID = boardDAL.Id;
            this.ownerID = boardDAL.OwnerID;
            this.name = boardDAL.Name;
            this.nextTaskID = boardDAL.NextTaskID;
            this.members = new List<long>();
            columns = new ColumnBL[NUMBER_OF_COLUMNS];
            for (int i = 0; i < NUMBER_OF_COLUMNS; i++)
                columns[i] = new ColumnBL(dto.Columns[i]);
            Log.Info($"Board with name {name} and id {boardID} loaded successfully.");
        }

        /// <summary>
        /// Gets the unique identifier of the board.
        /// </summary>
        public long Id { get => boardID; }

        /// <summary>
        /// Gets or sets the board's name.
        /// </summary>
        /// <exception cref="ArgumentException">Thrown when setting an invalid name value.</exception>
        public string Name
        {
            get => name;
            set
            {

                if (string.IsNullOrWhiteSpace(value))
                {
                    Log.Error($"Critical error: Creation of board failed, name {value} is invalid.");
                    throw new ArgumentException("Name is invalid");
                }
                name = value;
                if (dto != null) 
                {
                    Log.Info($"Updating name for board {Id}: '{dto.Name}' -> '{value}'");
                    dto.Name = value;
                }
            }
        }

        /// <summary>
        /// Gets or set the ownerID
        /// </summary>
        /// <exception cref="ArgumentException">Thrown when setting an invalid ownerID value.</exception>

        public long OwnerID
        {
            get => ownerID;
            set
            {
                if (value < 0)
                {
                    Log.Error($"Critical error: Creation of board failed, owner id {value} is invalid.");
                    throw new ArgumentException("Owner ID cannot be negative.");
                }
                ownerID = value;
                if (dto != null)
                {
                    Log.Info($"Updating owner for board {Id}: '{dto.OwnerID}' -> '{value}'");
                    dto.OwnerID = value;
                }
            }
        }

        /// <summary>
        /// Gets or sets the list of members in the board.
        /// </summary>
        public List<long> Members
        {
            get => members;
            set
            {
                if (value == null)
                {
                    Log.Error($"Critical error: Creation of board failed, members list is null.");
                    throw new ArgumentException("Members list cannot be null.");
                }
                members = value;
            }
        }

        private void CheckMember(long userID)
        {
            if (!members.Contains(userID))
            {
                Log.Error($"Critical error: User {userID} is not a member of board {Name} id {Id}.");
                throw new InvalidOperationException("User is not a member of the board.");
            }
        }

        /// <summary>
        /// Loads all tasks from the database and distributes them into the appropriate columns.
        /// </summary>
        public void LoadAllTasks()
        {
            Log.Info($"Loading all tasks for board {Name} id {Id}.");
            List<TaskDAL> tasks = dto.SelectAllTasks();
            foreach (TaskDAL task in tasks)
            {
                TaskBL newTask = new TaskBL(task);
                columns[Array.IndexOf(ColumnBL.columnName, task.TaskCol.ColumnName)].InsertTask(newTask);
            }
        }

        /// <summary>
        /// Adds a new task to the Backlog column (ordinal 0).
        /// </summary>
        /// <param name="title">Task title (1‑50 chars).</param>
        /// <param name="description">Task description (&lt;=300 chars).</param>
        /// <param name="dueDate">Task due date (must be in the future).</param>
        /// <returns>The newly created <see cref="TaskBL"/> instance.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the Backlog column is at its limit as defined in <see cref="SetColLimit"/>.
        /// </exception>
        public TaskBL AddTask(long userID, string title, string description, DateTime dueDate)
        {
            CheckMember(userID);
            if (!columns[BACKLOG_COLUMN].IsAbleToAdd())
            {
                Log.Error($"Critical error: Adding task failed, backlog column in board {Name} id {Id} is at its limit.");
                throw new InvalidOperationException("Backlog column is at its limit, cannot add more tasks.");
            }
            TaskBL newTask = new TaskBL(nextTaskID, boardID, title, description, dueDate);
            columns[BACKLOG_COLUMN].InsertTask(newTask);
            Log.Info($"Task with title {title} id {nextTaskID} added to board {Name} id {Id} successfully.");
            nextTaskID++;
            this.dto.NextTaskID = nextTaskID; // Update the next task ID in the DTO
            return newTask;
        }

        /// <summary>
        /// Edits an existing task's title, description and due date.
        /// </summary>
        /// <param name="taskId">Identifier of the task to edit.</param>
        /// <param name="dueDate">New due date (must not be in the past).</param>
        /// <param name="title">New title.</param>
        /// <param name="description">New description.</param>
        /// <returns>The updated <see cref="TaskBL"/> instance.</returns>
        /// <exception cref="ArgumentException">Thrown when attempting to edit a task that is already in the Done column.</exception>
        /// <exception cref="KeyNotFoundException">Thrown when <paramref name="taskId"/> does not exist.</exception>
        public TaskBL EditTask(long userID, long taskId, DateTime dueDate, string title, string description)
        {
            CheckMember(userID);

            if (columns[DONE_COLUMN].GetTask(taskId) != null)
            {
                Log.Error($"Critical error: Edit of task failed, task {taskId} is done.");
                throw new ArgumentException("A task that is done cannot be editted.");
            }

            TaskBL toEdit;
            for (int i = 0; i < NUMBER_OF_COLUMNS - 1; i++)
                if (columns[i].GetTask(taskId) != null)
                {
                    toEdit = columns[i].GetTask(taskId);
                    toEdit.EditTask(userID, title, description, dueDate);
                    Log.Info($"Task with id {taskId} in board {Name} id {Id} edited successfully.");
                    return toEdit;
                }

            Log.Error($"Critical error: Edit of task failed, task {taskId} does not exist.");
            throw new KeyNotFoundException("Task does not exist in the board.");
        }

        /// <summary>
        /// Deletes a task from the board regardless of its column.
        /// </summary>
        /// <param name="taskId">Identifier of the task to delete.</param>
        /// <exception cref="InvalidOperationException">Thrown when the task does not exist.</exception>
        public void DelTask(long userID, long taskId)
        {
            CheckMember(userID);

            for (int i = 0; i < NUMBER_OF_COLUMNS; i++)
            {
                TaskBL task = columns[i].RemoveTask(userID, taskId);
                if (task != null)
                {
                    task.Delete(userID);
                    Log.Info($"Task with id {taskId} in board {Name} id {Id} deleted successfully.");
                    return;
                }
            }
            Log.Error($"Critical error: Deletion of task failed, task {taskId} does not exist.");
            throw new InvalidOperationException("Task does not exist in the board");
        }

        /// <summary>
        /// Assign a Task to a user.
        /// </summary>
        /// <param name="taskId">Identifier of the task to delete.</param>
        /// <param name="assignerID">Identifier of the assigner.</param>
        /// <param name="assigneeID">Identifier of the assignee.</param>
        /// <exception cref="InvalidOperationException">Thrown when the task does not exist.</exception>
        public void AssignTask(long assignerID, long assigneeID, long taskID)
        {
            CheckMember(assignerID);
            CheckMember(assigneeID);

            for (int i = 0; i < NUMBER_OF_COLUMNS  - 1; i++)
            {
                if (columns[i].GetTask(taskID) != null)
                {
                    columns[i].GetTask(taskID).AssignTask(assignerID, assigneeID);
                    Log.Info($"Task with id {taskID} in board {Name} id {Id} assigned successfully.");
                    return;
                }
            }

            Log.Error($"Critical error: Assignment of task failed, task {taskID} does not exist in board {Name} id {Id}.");
            throw new InvalidOperationException("Task does not exist in the board.");
        }


        /// <summary>
        /// Moves a task to the next column in the workflow.
        /// </summary>
        /// <param name="taskId">Identifier of the task to progress.</param>
        /// <exception cref="ArgumentException">Thrown when the task is already in the Done column.</exception>
        /// <exception cref="InvalidOperationException">Thrown when the task does not exist.</exception>
        public void ProgressTask(long userID, long taskId)
        {
            CheckMember(userID);

            if (columns[DONE_COLUMN].GetTask(taskId) != null)
            {
                Log.Error($"Critical error: Progression of task failed, task {taskId} is done.");
                throw new ArgumentException("Cannot progres a task on the last column.");
            }

            if (columns[BACKLOG_COLUMN].GetTask(taskId) != null && columns[INPROGRES_COLUMN].GetTask(taskId) != null)
            {
                Log.Error($"Critical error: Progression of task failed, task {taskId} does not exist.");
                throw new InvalidOperationException("Task does not exist in the board.");
            }

            for (int i = 0; i < NUMBER_OF_COLUMNS - 1; i++)
            {
                if (columns[i].GetTask(taskId) != null)
                {
                    if (!columns[i+1].IsAbleToAdd())
                    {
                        Log.Error($"Critical error: Progression of task failed, column {ColumnBL.columnName[i+1]} in board {Name} id {Id} is at its limit.");
                        throw new InvalidOperationException("Column is at its limit, cannot progress task.");
                    }
                    TaskBL task = columns[i].RemoveTask(userID, taskId);
                    columns[i + 1].InsertTask(task);
                    task.ProgressTask(userID, i+1);
                    Log.Info($"Task with id {taskId} in board {Name} id {Id} progressed successfully.");
                    return;
                }
            }
        }

        /// <summary>
        /// Retrieves all tasks in a specific column.
        /// </summary>
        /// <param name="col">Column ordinal (0‑2).</param>
        /// <returns>
        /// A dictionary mapping task identifiers to <see cref="TaskBL"/> objects that reside in the requested column.
        /// </returns>
        /// <exception cref="InvalidOperationException">Thrown when <paramref name="col"/> is outside the valid range.</exception>
        public Dictionary<long, TaskBL> ListBoardCol(long userID, int col)
        {
            CheckMember(userID);

            if (col < BACKLOG_COLUMN || col > DONE_COLUMN)
            {
                Log.Error($"Critical error: Listing of column failed in board {Name} id {Id}, column {col} does not exist.");
                throw new InvalidOperationException("Column number not in range");
            }

            Log.Info($"Listing column {col} in board {Name} id {Id}.");
            return columns[col].ListColumn();
        }



        /// <summary>
        /// Gets the maximum number of tasks allowed in a column.
        /// </summary>
        /// <param name="col">Column ordinal (0‑2).</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="col"/> is outside the valid range. </exception>
        public int GetColLimit(long userID, int col)
        {
            CheckMember(userID);
            int ret;
            if (col > DONE_COLUMN || col < BACKLOG_COLUMN)
            {
                Log.Error($"Critical error: Getting column limit failed in board {Name} id {Id}, column {col} does not exist.");
                throw new ArgumentException("Not a valid column.");
            }
            ret = columns[col].Limit;
            Log.Info($"Successfully returned col: {col} from board: {Name} and user: {userID}.");
            return ret;
        }


        /// <summary>
        /// Sets the maximum number of tasks allowed in a column.
        /// </summary>
        /// <param name="col">Column ordinal (0‑2).</param>
        /// <param name="lim">The new limit. A value of -1 removes the limit.</param>
        /// <exception cref="ArgumentException">Thrown when <paramref name="col"/> is outside the valid range or <paramref name="lim"/> is non‑positive.</exception>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the new limit is lower than the current number of tasks in the column.
        /// </exception>
        public void SetColLimit(long userID, int col, int lim)
        {
            if (OwnerID != userID)
            {
                Log.Error($"Critical error: User {userID} attempted to set column limit in board {Name} id {Id} without being the owner.");
                throw new InvalidOperationException("User is not the owner of this board");
            }

            if (col > DONE_COLUMN || col < BACKLOG_COLUMN)
            {
                Log.Error($"Critical error: Setting column limit failed in board {Name} id {Id}, column {col} does not exist.");
                throw new ArgumentException("Not a valid coloumn.");
            }
            if (lim == 0)
            {
                Log.Error($"Critical error: Setting column limit failed in board {Name} id {Id}, limit cannot be 0.");
                throw new ArgumentException("Limit cannot be 0.");
            }

            columns[col].SetLimit(lim);
            Log.Info($"Column limit in board {Name} id {Id} in column {col} set to {lim}.");
        }

        /// <summary>
        /// Retrieves a task by its identifier.
        /// </summary>
        /// <param name="taskId">Identifier of the desired task.</param>
        /// <returns>The <see cref="TaskBL"/> corresponding to <paramref name="taskId"/>.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the requested task does not exist.</exception>
        public TaskBL GetTask(long userID, long taskId)
        {
            CheckMember(userID);

            for (int i = 0; i < NUMBER_OF_COLUMNS; i++)
                if (columns[i].GetTask(taskId) != null)
                {
                    Log.Info($"Task with id {taskId} in board {Name} id {Id} got successfully.");
                    return columns[i].GetTask(taskId);
                }

            Log.Error($"Critical error: Getting task in board {Name} id {Id} failed, task {taskId} does not exist.");
            throw new InvalidOperationException("Task does not exist on the board.");
        }

        /// <summary>
        /// Adds a user to the board as a member.
        /// </summary>
        /// <param name="userID">Identifier of the user to be added.</param>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the user is already a member of the board.
        /// </exception>
        public void JoinBoard(long userID)
        {
            if (members.Contains(userID))
            {
                Log.Error($"Critical error: User {userID} is already a member of board {Name} id {Id}.");
                throw new InvalidOperationException("User is already a member of the board.");
            }

            members.Add(userID);
            Log.Info($"User {userID} joined board {Name} id {Id} successfully.");
        }

        /// <summary>
        /// Removes a user from the board's members.
        /// </summary>
        /// <param name="userID">Identifier of the user to be removed.</param>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the user is not currently a member of the board.
        /// </exception>
        public void LeaveBoard(long userID)
        {
            if (!members.Contains(userID))
            {
                Log.Error($"Critical error: User {userID} is not a member of board {Name} id {Id}.");
                throw new InvalidOperationException("User is not a member of the board.");
            }

            members.Remove(userID);
            Log.Info($"User {userID} left board {Name} id {Id} successfully.");
        }

        /// <summary>
        /// Transfers ownership of the board to another member.
        /// </summary>
        /// <param name="ownerID">Identifier of the current owner.</param>
        /// <param name="newOwnerID">Identifier of the new owner.</param>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the new owner is not a member of the board.
        /// </exception>
        public void TransferBoard(long ownerID, long newOwnerID)
        {
            if (ownerID != this.ownerID)
            {
                Log.Error($"Critical error: User {ownerID} attempted to transfer ownership of board {Name} id {Id} without being the owner.");
                throw new InvalidOperationException("Only the owner can transfer ownership of the board.");
            }

            if (!members.Contains(newOwnerID) || !members.Contains(ownerID))
            {
                Log.Error($"Critical error: User {newOwnerID} is not a member of board {Name} id {Id}.");
                throw new InvalidOperationException("New owner must be a member of the board.");
            }

            OwnerID = newOwnerID;
            dto.OwnerID = newOwnerID;
            Log.Info($"Ownership of board {Name} id {Id} transferred from user {ownerID} to user {newOwnerID} successfully.");
        }


        public void Delete(long userId)
        {
            if (userId != ownerID)
            {
                Log.Error($"Critical error: User {userId} attempted to delete board {Name} id {Id} without being the owner.");
                throw new InvalidOperationException("Only the owner can delete the board.");
            }

            dto.Delete();
        }
    }
}
