using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Text.Json;
using System.Xml.Linq;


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

            Response<long> res2 = JsonSerializer.Deserialize<Response<long>>(boardService.GetBoardId(res.ReturnValue, boardName));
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
            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            Response<long> res2 = JsonSerializer.Deserialize<Response<long>>(boardService.GetBoardId(res.ReturnValue, boardName));
            if (res2.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res2.ErrorMessage));
            }

            if (columnOrdinal < 0 || columnOrdinal > 2)
            {
                return JsonSerializer.Serialize(new Response<object>("Invalid column ordinal"));
            }

            string jsonRes3 = boardService.GetBoard(res.ReturnValue, res2.ReturnValue);
            Response<BoardSL> res3 = JsonSerializer.Deserialize<Response<BoardSL>>(jsonRes3);
            if (res3.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res3.ErrorMessage));
            }
            if (res3.ReturnValue == null)
            {
                return JsonSerializer.Serialize(new Response<object>("There was an erorr in get column limit"));
            }

            return JsonSerializer.Serialize(new Response<object>(res3.ReturnValue.colLimit[columnOrdinal]));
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
            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            Response<long> res2 = JsonSerializer.Deserialize<Response<long>>(boardService.GetBoardId(res.ReturnValue, boardName));
            if (res2.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res2.ErrorMessage));
            }

            if (columnOrdinal < 0 || columnOrdinal > 2)
            {
                return JsonSerializer.Serialize(new Response<object>("Invalid column ordinal"));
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

            Response<long> res2 = JsonSerializer.Deserialize<Response<long>>(boardService.GetBoardId(res.ReturnValue, boardName));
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
            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            Response<long> res2 = JsonSerializer.Deserialize<Response<long>>(boardService.GetBoardId(res.ReturnValue, boardName));
            if (res2.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res2.ErrorMessage));
            }

            if (columnOrdinal < 0 || columnOrdinal > 2)
            {
                return JsonSerializer.Serialize(new Response<object>("Invalid column ordinal"));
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
            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            Response<long> res2 = JsonSerializer.Deserialize<Response<long>>(boardService.GetBoardId(res.ReturnValue, boardName));
            if (res2.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res2.ErrorMessage));
            }

            if (columnOrdinal < 0 || columnOrdinal > 2)
            {
                return JsonSerializer.Serialize(new Response<object>("Invalid column ordinal"));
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
            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            Response<long> res2 = JsonSerializer.Deserialize<Response<long>>(boardService.GetBoardId(res.ReturnValue, boardName));
            if (res2.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res2.ErrorMessage));
            }

            if (columnOrdinal < 0 || columnOrdinal > 2)
            {
                return JsonSerializer.Serialize(new Response<object>("Invalid column ordinal"));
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
            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            Response<long> res2 = JsonSerializer.Deserialize<Response<long>>(boardService.GetBoardId(res.ReturnValue, boardName));
            if (res2.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res2.ErrorMessage));
            }

            if (columnOrdinal < 0 || columnOrdinal > 2)
            {
                return JsonSerializer.Serialize(new Response<object>("Invalid column ordinal"));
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

            Response<long> res = JsonSerializer.Deserialize<Response<long>>(userService.GetUserId(email));
            if (res.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res.ErrorMessage));
            }

            Response<long> res2 = JsonSerializer.Deserialize<Response<long>>(boardService.GetBoardId(res.ReturnValue, boardName));
            if (res2.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res2.ErrorMessage));
            }

            if (columnOrdinal < 0 || columnOrdinal > 2)
            {
                return JsonSerializer.Serialize(new Response<object>("Invalid column ordinal"));
            }

            string jsonRes3 = boardService.ListBoardCol(res.ReturnValue, res2.ReturnValue, columnOrdinal);
            Response<LinkedList<TaskSL>> res3 = JsonSerializer.Deserialize<Response<LinkedList<TaskSL>>>(jsonRes3);
            if (res3.ErrorMessage != null)
            {
                return JsonSerializer.Serialize(new Response<object>(res3.ErrorMessage));
            }
            if (res3.ReturnValue == null)
            {
                return JsonSerializer.Serialize(new Response<object>("There was an erorr in get column"));
            }

            LinkedList<TaskSL> tasks = res3.ReturnValue;
            TaskSL[] tasksArray = new TaskSL[tasks.Count];

            int i = 0;
            foreach (TaskSL task in tasks)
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

            Response<long> res2 = JsonSerializer.Deserialize<Response<long>>(boardService.GetBoardId(res.ReturnValue, name));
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
    }
}
