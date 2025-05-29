using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using IntroSE.Kanban.Backend.BusinessLayer.Board;
using IntroSE.Kanban.Backend.DataAccessLayer;


namespace IntroSE.Kanban.Backend.ServiceLayer
{
    /// <summary>
    /// A class for grading your work <b>ONLY</b>. The methods are not using good SE practices and you should <b>NOT</b> infer any insight on how to write the service layer/business layer. 
    /// <para>
    /// Each of the class' methods should return a JSON string with the following structure (see <see cref="System.Text.Json"/>):
    /// <code>
    /// {
    ///     "ErrorMessage": &lt;string&gt;,
    ///     "ReturnValue": &lt;object&gt;
    /// }
    /// </code>
    /// Where:
    /// <list type="bullet">
    ///     <item>
    ///         <term>ReturnValue</term>
    ///         <description>
    ///             The return value of the function.
    ///             <para>
    ///                 The value may be either a <paramref name="primitive"/>, a <paramref name="Task"/>, or an array of of them. See below for the definition of <paramref name="Task"/>.
    ///             </para>
    ///             <para>If the function does not return a value or an exception has occorred, then the field should be either null or undefined.</para>
    ///         </description>
    ///     </item>
    ///     <item>
    ///         <term>ErrorMessage</term>
    ///         <description>If an exception has occorred, then this field will contain a string of the error message. Otherwise, the field will be null or undefined.</description>
    ///     </item>
    /// </list>
    /// </para>
    /// <para>
    /// An empty response is a response that both fields are either null or undefined.
    /// </para>
    /// <para>
    /// The structure of the JSON of a Task, is:
    /// <code>
    /// {
    ///     "Id": &lt;int&gt;,
    ///     "CreationTime": &lt;DateTime&gt;,
    ///     "Title": &lt;string&gt;,
    ///     "Description": &lt;string&gt;,
    ///     "DueDate": &lt;DateTime&gt;
    /// }
    /// </code>
    /// </para>
    /// </summary>
    public class GradingService
    {
        private ServiceFactory sv;
        private UserService userService;
        private BoardService boardService;
        private TaskService taskService;
        public GradingService()
        {
            this.sv = new ServiceFactory();
            this.userService = sv.UserService;
            this.boardService = sv.BoardService;
            this.taskService = sv.TaskService;
        }


        /// <summary>
        /// This method registers a new user to the system.
        /// </summary>
        /// <param name="email">The user email address, used as the username for logging the system.</param>
        /// <param name="password">The user password.</param>
        /// <returns>An empty response, unless an error occurs (see <see cref="GradingService"/>)</returns>
        public string Register(string email, string password)
        {
            Response<UserSL> res = JsonSerializer.Deserialize<Response<UserSL>>(userService.Register(email, password));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }
            if (res.ReturnValue == null)
            {
                return JsonSerializer.Serialize(new Response<object>("There was an erorr in creating a user"));
            }
            return JsonSerializer.Serialize(new Response<object>());
        }


        /// <summary>
        ///  This method logs in an existing user.
        /// </summary>
        /// <param name="email">The email address of the user to login</param>
        /// <param name="password">The password of the user to login</param>
        /// <returns>A response with the user's email, unless an error occurs (see <see cref="GradingService"/>)</returns>
        public string Login(string email, string password)
        {
            Response<UserSL> res = JsonSerializer.Deserialize<Response<UserSL>>(userService.Login(email, password));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }
            if (res.ReturnValue == null)
            {
                return JsonSerializer.Serialize(new Response<object>("There was an erorr in login to user"));
            }

            return JsonSerializer.Serialize(new Response<object>(null, email));
        }


        /// <summary>
        /// This method logs out a logged in user. 
        /// </summary>
        /// <param name="email">The email of the user to log out</param>
        /// <returns>An empty response, unless an error occurs (see <see cref="GradingService"/>)</returns>
        public string Logout(string email)
        {
            return userService.Logout(email);
        }

        /// <summary>
        /// This method limits the number of tasks in a specific column.
        /// </summary>
        /// <param name="email">The email address of the user, must be logged in</param>
        /// <param name="boardName">The name of the board</param>
        /// <param name="columnOrdinal">The column ID. The first column is identified by 0, the ID increases by 1 for each column</param>
        /// <param name="limit">The new limit value. A value of -1 indicates no limit.</param>
        /// <returns>An empty response, unless an error occurs (see <see cref="GradingService"/>)</returns>
        public string LimitColumn(string email, string boardName, int columnOrdinal, int limit)
        {
            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            Response<long> res2 = JsonSerializer.Deserialize<Response<long>>(boardService.GetBoardId(boardName));
            if (res2.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res2.ErrorMessage));
            }

            return boardService.SetLimitCol(res.ReturnValue, res2.ReturnValue, columnOrdinal, limit);
        }

        /// <summary>
        /// This method gets the limit of a specific column.
        /// </summary>
        /// <param name="email">The email address of the user, must be logged in</param>
        /// <param name="boardName">The name of the board</param>
        /// <param name="columnOrdinal">The column ID. The first column is identified by 0, the ID increases by 1 for each column</param>
        /// <returns>A response with the column's limit, unless an error occurs (see <see cref="GradingService"/>)</returns>
        public string GetColumnLimit(string email, string boardName, int columnOrdinal)
        {

            if (columnOrdinal < 0 || columnOrdinal > 2)
            {
                return JsonSerializer.Serialize(new Response<object>("Invalid column ordinal"));
            }
            
            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            Response<long> res2 = JsonSerializer.Deserialize<Response<long>>(boardService.GetBoardId(boardName));
            if (res2.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res2.ErrorMessage));
            }

            return JsonSerializer.Serialize(new Response<object>(boardService.GetColLimit(res.ReturnValue, res2.ReturnValue, columnOrdinal));
        }




        /// <summary>
        /// This method gets the name of a specific column
        /// </summary>
        /// <param name="email">The email address of the user, must be logged in</param>
        /// <param name="boardName">The name of the board</param>
        /// <param name="columnOrdinal">The column ID. The first column is identified by 0, the ID increases by 1 for each column</param>
        /// <returns>A response with the column's name, unless an error occurs (see <see cref="GradingService"/>)</returns>
        public string GetColumnName(string email, string boardName, int columnOrdinal)
        {
            if (columnOrdinal < 0 || columnOrdinal > 2)
            {
                return JsonSerializer.Serialize(new Response<object>("Invalid column ordinal"));
            }
            
            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            Response<long> res2 = JsonSerializer.Deserialize<Response<long>>(boardService.GetBoardId(boardName));
            if (res2.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res2.ErrorMessage));
            }

            string[] columnNames = { "backlog", "in progress", "done" };

            return JsonSerializer.Serialize(new Response<object>(null, columnNames[columnOrdinal]));
        }

                
        /// <summary>
        /// This method adds a new task.
        /// </summary>
        /// <param name="email">Email of the user. The user must be logged in.</param>
        /// <param name="boardName">The name of the board</param>
        /// <param name="title">Title of the new task</param>
        /// <param name="description">Description of the new task</param>
        /// <param name="dueDate">The due date if the new task</param>
        /// <returns>An empty response, unless an error occurs (see <see cref="GradingService"/>)</returns>
        public string AddTask(string email, string boardName, string title, string description, DateTime dueDate)
        {
            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            Response<long> res2 = JsonSerializer.Deserialize<Response<long>>(boardService.GetBoardId(boardName));
            if (res2.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res2.ErrorMessage));
            }

            string jsonRes3 = taskService.AddTask(res.ReturnValue, res2.ReturnValue, title, description, dueDate);
            Response<TaskSL> res3 = JsonSerializer.Deserialize<Response<TaskSL>>(jsonRes3);
            if (res3.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res3.ErrorMessage));
            }
            if (res3.ReturnValue == null)
            {
                return JsonSerializer.Serialize(new Response<object>("There was an erorr in Add Task"));
            }

            return JsonSerializer.Serialize(new Response<object>());
        }


        /// <summary>
        /// This method updates the due date of a task
        /// </summary>
        /// <param name="email">Email of the user. Must be logged in</param>
        /// <param name="boardName">The name of the board</param>
        /// <param name="columnOrdinal">The column ID. The first column is identified by 0, the ID increases by 1 for each column</param>
        /// <param name="taskId">The task to be updated identified task ID</param>
        /// <param name="dueDate">The new due date of the column</param>
        /// <returns>An empty response, unless an error occurs (see <see cref="GradingService"/>)</returns>
        public string UpdateTaskDueDate(string email, string boardName, int columnOrdinal, int taskId, DateTime dueDate)
        {

            if (columnOrdinal < 0 || columnOrdinal > 2)
            {
                return JsonSerializer.Serialize(new Response<object>("Invalid column ordinal"));
            }
            
            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            Response<long> res2 = JsonSerializer.Deserialize<Response<long>>(boardService.GetBoardId(boardName));
            if (res2.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res2.ErrorMessage));
            }

            string jsonRes3 = taskService.GetTask(res.ReturnValue, res2.ReturnValue, taskId);
            Response<TaskSL> res3 = JsonSerializer.Deserialize<Response<TaskSL>>(jsonRes3);
            if (res3.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res3.ErrorMessage));
            }
            if (res3.ReturnValue == null)
            {
                return JsonSerializer.Serialize(new Response<object>("There was an erorr in get task"));
            }

            string jsonRes4 = taskService.EditTask(res.ReturnValue, res2.ReturnValue, taskId, res3.ReturnValue.Title, res3.ReturnValue.Description, dueDate);
            Response<TaskSL> res4 = JsonSerializer.Deserialize<Response<TaskSL>>(jsonRes4);
            if (res4.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res4.ErrorMessage));
            }
            if (res4.ReturnValue == null)
            {
                return JsonSerializer.Serialize(new Response<object>("There was an erorr in update task dueDate"));
            }

            return JsonSerializer.Serialize(new Response<object>());
        }


        /// <summary>
        /// This method updates task title.
        /// </summary>
        /// <param name="email">Email of user. Must be logged in</param>
        /// <param name="boardName">The name of the board</param>
        /// <param name="columnOrdinal">The column ID. The first column is identified by 0, the ID increases by 1 for each column</param>
        /// <param name="taskId">The task to be updated identified task ID</param>
        /// <param name="title">New title for the task</param>
        /// <returns>An empty response, unless an error occurs (see <see cref="GradingService"/>)</returns>
        public string UpdateTaskTitle(string email, string boardName, int columnOrdinal, int taskId, string title)
        {

            if (columnOrdinal < 0 || columnOrdinal > 2)
            {
                return JsonSerializer.Serialize(new Response<object>("Invalid column ordinal"));
            }
            
            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            Response<long> res2 = JsonSerializer.Deserialize<Response<long>>(boardService.GetBoardId(boardName));
            if (res2.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res2.ErrorMessage));
            }

            string jsonRes3 = taskService.GetTask(res.ReturnValue, res2.ReturnValue, taskId);
            Response<TaskSL> res3 = JsonSerializer.Deserialize<Response<TaskSL>>(jsonRes3);
            if (res3.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res3.ErrorMessage));
            }
            if (res3.ReturnValue == null)
            {
                return JsonSerializer.Serialize(new Response<object>("There was an erorr in get task"));
            }

            string jsonRes4 = taskService.EditTask(res.ReturnValue, res2.ReturnValue, taskId, title, res3.ReturnValue.Description, res3.ReturnValue.DueDate);
            Response<TaskSL> res4 = JsonSerializer.Deserialize<Response<TaskSL>>(jsonRes4);
            if (res4.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res4.ErrorMessage));
            }
            if (res4.ReturnValue == null)
            {
                return JsonSerializer.Serialize(new Response<object>("There was an erorr in update task title"));
            }

            return JsonSerializer.Serialize(new Response<object>());
        }


        /// <summary>
        /// This method updates the description of a task.
        /// </summary>
        /// <param name="email">Email of user. Must be logged in</param>
        /// <param name="boardName">The name of the board</param>
        /// <param name="columnOrdinal">The column ID. The first column is identified by 0, the ID increases by 1 for each column</param>
        /// <param name="taskId">The task to be updated identified task ID</param>
        /// <param name="description">New description for the task</param>
        /// <returns>An empty response, unless an error occurs (see <see cref="GradingService"/>)</returns>
        public string UpdateTaskDescription(string email, string boardName, int columnOrdinal, int taskId, string description)
        {
            if (columnOrdinal < 0 || columnOrdinal > 2)
            {
                return JsonSerializer.Serialize(new Response<object>("Invalid column ordinal"));
            }

            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            Response<long> res2 = JsonSerializer.Deserialize<Response<long>>(boardService.GetBoardId(boardName));
            if (res2.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res2.ErrorMessage));
            }

            string jsonRes3 = taskService.GetTask(res.ReturnValue, res2.ReturnValue, taskId);
            Response<TaskSL> res3 = JsonSerializer.Deserialize<Response<TaskSL>>(jsonRes3);
            if (res3.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res3.ErrorMessage));
            }
            if (res3.ReturnValue == null)
            {
                return JsonSerializer.Serialize(new Response<object>("There was an erorr in get task"));
            }

            string jsonRes4 = taskService.EditTask(res.ReturnValue, res2.ReturnValue, taskId, res3.ReturnValue.Title, description, res3.ReturnValue.DueDate);
            Response<TaskSL> res4 = JsonSerializer.Deserialize<Response<TaskSL>>(jsonRes4);
            if (res4.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res4.ErrorMessage));
            }
            if (res4.ReturnValue == null)
            {
                return JsonSerializer.Serialize(new Response<object>("There was an erorr in update task description"));
            }

            return JsonSerializer.Serialize(new Response<object>());
        }


        /// <summary>
        /// This method advances a task to the next column
        /// </summary>
        /// <param name="email">Email of user. Must be logged in</param>
        /// <param name="boardName">The name of the board</param>
        /// <param name="columnOrdinal">The column ID. The first column is identified by 0, the ID increases by 1 for each column</param>
        /// <param name="taskId">The task to be updated identified task ID</param>
        /// <returns>An empty response, unless an error occurs (see <see cref="GradingService"/>)</returns>
        public string AdvanceTask(string email, string boardName, int columnOrdinal, int taskId)
        {

            if (columnOrdinal < 0 || columnOrdinal > 2)
            {
                return JsonSerializer.Serialize(new Response<object>("Invalid column ordinal"));
            }

            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            Response<long> res2 = JsonSerializer.Deserialize<Response<long>>(boardService.GetBoardId(boardName));
            if (res2.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res2.ErrorMessage));
            }

            string jsonRes3 = taskService.GetTask(res.ReturnValue, res2.ReturnValue, taskId);
            Response<TaskSL> res3 = JsonSerializer.Deserialize<Response<TaskSL>>(jsonRes3);
            if (res3.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res3.ErrorMessage));
            }
            if (res3.ReturnValue == null)
            {
                return JsonSerializer.Serialize(new Response<object>("There was an erorr in get task"));
            }

            return taskService.ProgressTask(res.ReturnValue, res2.ReturnValue, taskId);
        }


        /// <summary>
        /// This method returns a column given it's name
        /// </summary>
        /// <param name="email">Email of the user, must be logged in</param>
        /// <param name="boardName">The name of the board</param>
        /// <param name="columnOrdinal">The column ID. The first column is identified by 0, the ID increases by 1 for each column</param>
        /// <returns>A response with a list of the column's tasks, unless an error occurs (see <see cref="GradingService"/>)</returns>
        public string GetColumn(string email, string boardName, int columnOrdinal)
        {
            if (columnOrdinal < 0 || columnOrdinal > 2)
            {
                return JsonSerializer.Serialize(new Response<object>("Invalid column ordinal"));
            }

            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            Response<long> res2 = JsonSerializer.Deserialize<Response<long>>(boardService.GetBoardId(boardName));
            if (res2.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res2.ErrorMessage));
            }

            string jsonRes3 = boardService.ListBoardCol(res.ReturnValue, res2.ReturnValue, columnOrdinal);
            Response<Dictionary<long, TaskSL>> res3 = JsonSerializer.Deserialize<Response<Dictionary<long, TaskSL>>>(jsonRes3);
            if (res3.ErrorMessage != null || res3.ReturnValue == null)
            {
                return JsonSerializer.Serialize(new Response<object>(res3.ErrorMessage, res3.ReturnValue));
            }

            Dictionary<long, TaskSL> tasks = res3.ReturnValue;
            TaskSL[] tasksArray = new TaskSL[tasks.Count];

            int i = 0;
            foreach (TaskSL task in tasks.Values)
            {
                tasksArray[i] = task;
                i++;
            }

            return JsonSerializer.Serialize(new Response<object>(tasksArray));
        }


        /// <summary>
        /// This method creates a board for the given user.
        /// </summary>
        /// <param name="email">Email of the user, must be logged in</param>
        /// <param name="name">The name of the new board</param>
        /// <returns>An empty response, unless an error occurs (see <see cref="GradingService"/>)</returns>
        public string CreateBoard(string email, string name)
        {
            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            string jsonRes2 = boardService.AddBoard(res.ReturnValue, name);
            Response<BoardSL> res2 = JsonSerializer.Deserialize<Response<BoardSL>>(jsonRes2);
            if (res2.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res2.ErrorMessage));
            }
            if (res2.ReturnValue == null)
            {
                return JsonSerializer.Serialize(new Response<object>("There was an erorr in creating a board"));
            }

            return JsonSerializer.Serialize(new Response<object>());
        }


        /// <summary>
        /// This method deletes a board.
        /// </summary>
        /// <param name="email">Email of the user. Must be logged in and an owner of the board.</param>
        /// <param name="name">The name of the board</param>
        /// <returns>An empty response, unless an error occurs (see <see cref="GradingService"/>)</returns>
        public string DeleteBoard(string email, string name)
        {
            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            Response<long> res2 = JsonSerializer.Deserialize<Response<long>>(boardService.GetBoardId(name));
            if (res2.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res2.ErrorMessage));
            }

            return boardService.DelBoard(res.ReturnValue, res2.ReturnValue);
        }


        /// <summary>
        /// This method returns all in-progress tasks of a user.
        /// </summary>
        /// <param name="email">Email of the user. Must be logged in</param>
        /// <returns>A response with a list of the in-progress tasks of the user, unless an error occurs (see <see cref="GradingService"/>)</returns>
        public string InProgressTasks(string email)
        {
            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            string jsonRes2 = taskService.GetAllInProgress(res.ReturnValue);
            Response<LinkedList<TaskSL>> res2 = JsonSerializer.Deserialize<Response<LinkedList<TaskSL>>>(jsonRes2);
            if (res2.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res2.ErrorMessage));
            }
            if (res2.ReturnValue == null)
            {
                return JsonSerializer.Serialize(new Response<object>("There was an erorr in get all in progress tasks"));
            }

            LinkedList<TaskSL> tasks = res2.ReturnValue;
            TaskSL[] tasksArray = new TaskSL[tasks.Count];

            int i = 0;
            foreach (TaskSL task in tasks)
            {
                tasksArray[i] = task;
                i++;
            }

            return JsonSerializer.Serialize(new Response<object>(tasksArray));
        }

        /* FROM HERE: NEW METHODS FOR MILESTONE 2-3 */

        /// <summary>		 
        /// This method returns a list of IDs of all user's boards.		 
        /// </summary>		 
        /// <param name="email">Email of the user. Must be logged in</param>		 
        /// <returns>A response with a list of IDs of all user's boards, unless an error occurs (see <see cref="GradingService"/>)</returns>		 
        public string GetUserBoards(string email)
        {
            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            string jsonRes2 = boardService.GetUserBoards(res.ReturnValue);
            Response<List<long>> res2 = JsonSerializer.Deserialize<Response<List<long>>>(jsonRes2);
            if (res2.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res2.ErrorMessage));
            }
            if (res2.ReturnValue == null)
            {
                return JsonSerializer.Serialize(new Response<object>("There was an error in getting user boards"));
            }

            List<long> boardIds = res2.ReturnValue;
            return JsonSerializer.Serialize(new Response<object>(boardIds.ToArray()));
        }

        /// <summary>		 
        /// This method adds a user as member to an existing board.		 
        /// </summary>		 
        /// <param name="email">The email of the user that joins the board. Must be logged in</param>		 
        /// <param name="boardID">The board's ID</param>		 
        /// <returns>An empty response, unless an error occurs (see <see cref="GradingService"/>)</returns>		 
        public string JoinBoard(string email, int boardID)
        {
            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            return boardService.JoinBoard(res.ReturnValue, boardID);
        }

        /// <summary>		 
        /// This method removes a user from the members list of a board.		 
        /// </summary>		 
        /// <param name="email">The email of the user. Must be logged in</param>		 
        /// <param name="boardID">The board's ID</param>		 
        /// <returns>An empty response, unless an error occurs (see <see cref="GradingService"/>)</returns>		 
        public string LeaveBoard(string email, int boardID)
        {
            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            return boardService.LeaveBoard(res.ReturnValue, boardID);
        }

        /// <summary>		 
        /// This method assigns a task to a user		 
        /// </summary>		 
        /// <param name="email">Email of the user. Must be logged in</param>		 
        /// <param name="boardName">The name of the board</param>		 
        /// <param name="columnOrdinal">The column number. The first column is 0, the number increases by 1 for each column</param>		 
        /// <param name="taskID">The task to be updated identified a task ID</param>        		 
        /// <param name="emailAssignee">Email of the asignee user</param>		 
        /// <returns>An empty response, unless an error occurs (see <see cref="GradingService"/>)</returns>		 
        public string AssignTask(string email, string boardName, int columnOrdinal, int taskID, string emailAssignee)
        {
            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            Response<long> res2 = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(emailAssignee));
            if (res2.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res2.ErrorMessage));
            }

            Response<long> res3 = JsonSerializer.Deserialize<Response<long>>(boardService.GetBoardId(boardName));
            if (res3.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res3.ErrorMessage));
            }

            return taskService.AssignTask(res.ReturnValue, res2.ReturnValue, res3.ReturnValue, taskID);
        }

        /// <summary>		 
        /// This method returns a board's name		 
        /// </summary>		 
        /// <param name="boardId">The board's ID</param>		 
        /// <returns>A response with the board's name, unless an error occurs (see <see cref="GradingService"/>)</returns>		 
        public string GetBoardName(int boardId)
        {
            Response<BoardSL> res = JsonSerializer.Deserialize<Response<BoardSL>>(boardService.GetBoard(boardId));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }
            if (res.ReturnValue == null)
            {
                return JsonSerializer.Serialize(new Response<object>("There was an error in getting board"));
            }

            return JsonSerializer.Serialize(new Response<object>(null, res.ReturnValue.Name));
        }

        /// <summary>		 
        /// This method transfers a board ownership.		 
        /// </summary>		 
        /// <param name="currentOwnerEmail">Email of the current owner. Must be logged in</param>		 
        /// <param name="newOwnerEmail">Email of the new owner</param>		 
        /// <param name="boardName">The name of the board</param>		 
        /// <returns>An empty response, unless an error occurs (see <see cref="GradingService"/>)</returns>		 
        public string TransferOwnership(string currentOwnerEmail, string newOwnerEmail, string boardName)
        {
            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(currentOwnerEmail));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            Response<long> res2 = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(newOwnerEmail));
            if (res2.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res2.ErrorMessage));
            }

            Response<long> res3 = JsonSerializer.Deserialize<Response<long>>(boardService.GetBoardId(boardName));
            if (res3.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res3.ErrorMessage));
            }

            return boardService.TransferBoard(res.ReturnValue, res2.ReturnValue, res3.ReturnValue);

        }

        ///<summary>This method loads all persisted data.		 
        ///<para>		 
        ///<b>IMPORTANT:</b> When starting the system via the GradingService - do not load the data automatically, only through this method.		 
        ///In some cases we will call LoadData when the program starts and in other cases we will call DeleteData. Make sure you support both options.		 
        ///</para>		 
        /// </summary>		 
        /// <returns>An empty response, unless an error occurs (see <see cref="GradingService"/>)</returns>		 
        public string LoadData()
        {
            try
            {
                ServiceFactory serviceFactory = new ServiceFactory();
            }
            catch (Exception e)
            {
                return JsonSerializer.Serialize(new Response<object>(e.Message));
            }
            return JsonSerializer.Serialize(new Response<object>());
        }

        ///<summary>This method deletes all persisted data.		 
        ///<para>		 
        ///<b>IMPORTANT:</b>		 
        ///In some cases we will call LoadData when the program starts and in other cases we will call DeleteData. Make sure you support both options.		 
        ///</para>		 
        /// </summary>		 
        ///<returns>An empty response, unless an error occurs (see <see cref="GradingService"/>)</returns>		 
        public string DeleteData()
        {
            BoardController boardController = new BoardController();
            BoardMemberController boardMemberController = new BoardMemberController();
            TaskController taskController = new TaskController();
            UserController userController = new UserController();
            ColumnController columnController = new ColumnController();
            TaskColumnController taskColumnController = new TaskColumnController();

            try
            {
                boardController.DeleteAllData();
                boardMemberController.DeleteAllData();
                taskController.DeleteAllData();
                userController.DeleteAllData();
                columnController.DeleteAllData();
                taskColumnController.DeleteAllData();
            }
            catch (Exception e)
            {
                return JsonSerializer.Serialize(new Response<object>(e.Message));
            }

            return JsonSerializer.Serialize(new Response<object>());
        }
    }
}

