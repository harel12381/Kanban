using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using IntroSE.Kanban.Backend.BusinessLayer.Board;
using log4net;
using System.Reflection;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    /// <summary>
    /// Service‑layer wrapper that exposes task‑level operations to clients (API/UI). Each method delegates
    /// business logic to <see cref="BoardFacade"/> and serializes the outcome into a JSON
    /// <see cref="Response{T}"/> according to the project specification.
    /// </summary>
    public class TaskService
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private BoardFacade boards;

        /// <summary>
        /// Initializes a new instance of the <see cref="TaskService"/> class.
        /// </summary>
        /// <param name="boards">Shared <see cref="BoardFacade"/> used to perform task operations.</param>
        internal TaskService(BoardFacade boards)
        {
            this.boards = boards;
            Log.Info("TaskService initizied");
        }

        /// <summary>
        /// Adds a new task to a board's Backlog column and returns it as a <see cref="TaskSL"/> DTO.
        /// </summary>
        /// <param name="userID">User identifier (must be logged‑in).</param>
        /// <param name="boardID">Board identifier.</param>
        /// <param name="title">Task title.</param>
        /// <param name="descripition">Task description.</param>
        /// <param name="dueDate">Task due date.</param>
        /// <returns>JSON response containing the created task or an error message.</returns>
        public string AddTask(long userID, long boardID, string title, string descripition, DateTime dueDate)
        {
            TaskSL newTask;
            try
            {
                newTask = new TaskSL(boards.AddTask(userID, boardID, title, descripition, dueDate));
            }
            catch(Exception e)
            {
                Log.Error($"Critical error: Couldn't Add Task to user: {userID} on board: {boardID}, with error message: {e.Message}" +
                    $" Task title: {title}, description: {descripition}, dueDate: {dueDate}.");
                return JsonSerializer.Serialize(new Response<TaskSL>(e.Message));
            }
            Log.Info($"Successfully Add task to user: {userID} board: {boardID}. Task title: {title}, description: {descripition}, dueDate: {dueDate}.");
            return JsonSerializer.Serialize(new Response<TaskSL>(newTask));
        }

        /// <summary>
        /// Deletes a task from the specified board.
        /// </summary>
        /// <param name="userID">User identifier.</param>
        /// <param name="boardID">Board identifier.</param>
        /// <param name="taskID">Task identifier.</param>
        /// <returns>Empty JSON response on success, or error.</returns>
        public string DelTask(long userID,long boardID, long taskID)
        {
            try
            {
                boards.DelTask(userID, boardID, taskID);
            }
            catch (Exception e)
            {
                Log.Error($"Critical error: Couldn't Delete task: {taskID} from board: {boardID} belongs to user: {userID}.");
                return JsonSerializer.Serialize(new Response<object>(e.Message));
            }
            Log.Info($"Successfully Deleted task: {taskID} from board: {boardID} belongs to usr: {userID}.");
            return JsonSerializer.Serialize(new Response<object>());
        }

        /// <summary>
        /// Retrieves a single task.
        /// </summary>
        /// <param name="userID">User identifier.</param>
        /// <param name="boardID">Board identifier.</param>
        /// <param name="taskID">Task identifier.</param>
        /// <returns>JSON response containing the task DTO or error.</returns>
        public string GetTask(long userID, long boardID, long taskID)
        {
            TaskSL newTask;
            try
            {
                newTask = new TaskSL(boards.GetTask(userID, boardID, taskID));
            }
            catch (Exception e)
            {
                Log.Error($"Critical error: Couldn't get task: {taskID} from board: {boardID} belongs to user: {userID}.");
                return JsonSerializer.Serialize(new Response<TaskSL>(e.Message));
            }
            Log.Info($"Successfully Get task: {taskID} from board: {boardID} belongs to usr: {userID}.");
            return JsonSerializer.Serialize(new Response<TaskSL>(newTask));
        }

        /// <summary>
        /// Advances a task to the next column.
        /// </summary>
        /// <param name="userID">User identifier.</param>
        /// <param name="boardID">Board identifier.</param>
        /// <param name="taskID">Task identifier.</param>
        /// <returns>Empty JSON response on success, or error.</returns>
        public string ProgressTask(long userID, long boardID,long taskID)
        {
            try
            {
                boards.ProgressTask(userID, boardID, taskID);
            }
            catch (Exception e)
            {
                return JsonSerializer.Serialize(new Response<object>(e.Message));
            }

            return JsonSerializer.Serialize(new Response<object>());
        }

        /// <summary>
        /// Retrieves all tasks that are currently in the In‑Progress column (1) across all of the user's boards.
        /// </summary>
        /// <param name="userID">User identifier.</param>
        /// <returns>JSON response with a linked list of <see cref="TaskSL"/> DTOs.</returns>
        public string GetAllInProgress(long userID) 
        {
            LinkedList<TaskSL> list = new LinkedList<TaskSL>();
            try
            {
                foreach (TaskBL task in boards.GetAllInProgress(userID))
                {
                    list.AddLast(new TaskSL(task));
                }
            }
            catch (Exception e)
            {
                return JsonSerializer.Serialize(new Response<LinkedList<TaskSL>>(e.Message));
            }
            return JsonSerializer.Serialize(new Response<LinkedList<TaskSL>>(list));
        }

        /// <summary>
        /// Edits a task's core fields (title, description, due date).
        /// </summary>
        /// <param name="userID">User identifier.</param>
        /// <param name="boardID">Board identifier.</param>
        /// <param name="taskID">Task identifier.</param>
        /// <param name="title">New title.</param>
        /// <param name="desc">New description.</param>
        /// <param name="dueDate">New due date.</param>
        /// <returns>JSON response containing the updated task DTO or error.</returns>
        public string EditTask(long userID, long boardID, long taskID, string title, string desc, DateTime dueDate) 
        {
            TaskSL newTask;
            try
            {
                newTask = new TaskSL(boards.EditTask(userID, boardID, taskID ,dueDate, title, desc));
            }
            catch (Exception e)
            {
                Log.Error($"Critical error: Couldn't Edit task: {taskID} from board: {boardID} belongs to user: {userID}." +
                    $" Task title: {title}, description: {desc}, dueDate: {dueDate}.");
                return JsonSerializer.Serialize(new Response<TaskSL>(e.Message));
            }
            Log.Info($"Successfully Edit task: {taskID} from board: {boardID} belongs to usr: {userID}." +
                $" Task title: {title}, description: {desc}, dueDate: {dueDate}.");
            return JsonSerializer.Serialize(new Response<TaskSL>(newTask));
        }

        /// <summary>
        /// Assigns a task to a specified user within a board.
        /// </summary>
        /// <param name="assignerID">User ID of the person assigning the task.</param>
        /// <param name="assigneeID">User ID of the person to whom the task is being assigned.</param>
        /// <param name="boardID">Board identifier.</param>
        /// <param name="taskID">Task identifier.</param>
        /// <returns>Empty JSON response on success, or error.</returns>
        public string AssignTask(long assignerID, long assigneeID, long boardID, long taskID)
        {
            return JsonSerializer.Serialize(new Response<Object>());
        }

    }
}
