using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.ServiceLayer;
using Microsoft.VisualBasic;

namespace BackendTests
{
    internal class TaskSvTests
    {
        /// <summary>
        /// Tests adding a task to the specified board.
        /// </summary>
        /// <param name="taskSV">The TaskService instance.</param>
        /// <param name="boardID">The ID of the board to which the task will be added.</param>
        /// <param name="userID">The ID of the user.</param>
        /// <param name="dueDate">The due date of the task.</param>
        /// <param name="title">The title of the task.</param>
        /// <param name="description">The description of the task.</param>
        /// <returns> A string indicating whether the task was added successfully. </returns>
        internal static string AddTaskTest(TaskService taskSV,long userID, long boardID, string title, string description, DateOnly dueDate)
        {
            string jsonRes = taskSV.AddTask(userID, boardID, title, description, dueDate);
            Response<TaskSL> res = JsonSerializer.Deserialize<Response<TaskSL>>(jsonRes);

            if (res.errorMsg != null)
            {
                return $"AddTask for boardID: {boardID} and title: {title} Failed with error message: {res.errorMsg} ,return value:{res.returnVal}";
            }
            else
            {
                return $"AddTask for boardID: {boardID} and title: {title} Succeeded with the return value {res.returnVal}";
            }
        }

        /// <summary>
        /// Tests deletig a task from the specified board.
        /// </summary>
        /// <param name="taskSV">The TaskService instance.</param>
        /// <param name="userID">The ID of the user.</param>
        /// <param name="boardID">The ID of the board from which the task will be deleted.</param>
        /// <param name="taskID">The ID of the task to be deleted.</param>
        /// <returns>A string indicating whether the task was deleted successfully.</returns>
        internal static string DelTaskTest(TaskService taskSV, long userID, long boardID, long taskID)
        {
            string jsonRes = taskSV.DelTask(userID,boardID, taskID);
            Response<TaskSL> res = JsonSerializer.Deserialize<Response<TaskSL>>(jsonRes);

            if (res.errorMsg != null)
            {
                return $"DelTask for boardID: {boardID} and taskID: {taskID} Failed with error message: {res.errorMsg}, return value:{res.returnVal}";
            }
            else
            {
                return $"DelTask for boardID: {boardID} and taskID: {taskID} Succeeded with the return value {res.returnVal}";
            }
        }

        /// <summary>
        /// Test getting a task from a specific board. 
        /// </summary>
        /// <param name="taskSV">The TaskService instance</param>
        /// <param name="userID">The ID of the user.</param>
        /// <param name="boardID">The ID of the board that contains the task</param>
        /// <param name="taskID">The ID of the task</param>
        /// <returns>A string indicating whether the task was returned successfully</returns>
        internal static string GetTaskTest(TaskService taskSV, long userID, long boardID, long taskID)
        {
            string jsonRes = taskSV.GetTask(userID, boardID, taskID);
            Response<TaskSL> res = JsonSerializer.Deserialize<Response<TaskSL>>(jsonRes);

            if (res.errorMsg != null)
            {
                return $"GetTask for boardID: {boardID}, taskID: {taskID} Failed with error message: {res.errorMsg}, return value:{res.returnVal}";
            }
            else
            {
                return $"GetTask for boardID: {boardID}, taskID: {taskID} Succeeded with the return value {res.returnVal}";
            }
        }


        /// <summary>
        /// Test moving a task to the next column (progresses it) in the specified board.
        /// </summary>
        /// <param name="taskSV">The TaskService instance.</param>
        /// <param name="userID">The ID of the user.</param>
        /// <param name="boardID">The ID of the board.</param>
        /// <param name="taskID">The ID of the task to be progressed.</param>
        /// <returns>A string indicating whether the task was progressed successfully.</returns>
        internal static string ProgressTaskTest(TaskService taskSV, long userID, long boardID, long taskID)
        {
            string jsonRes = taskSV.ProgressTask(userID, boardID, taskID);
            Response<object> res = JsonSerializer.Deserialize<Response<object>>(jsonRes);

            if (res.errorMsg != null)
            {
                return $"ProgressTask for boardID: {boardID} and taskID: {taskID} Failed with error message: {res.errorMsg}, return value:{res.returnVal}";
            }
            else
            {
                return $"ProgressTask for boardID: {boardID} and taskID: {taskID} Succeeded with the return value {res.returnVal}";
            }
        }


        /// <summary>
        /// Test getting all the In progress tasks of a specific user. 
        /// </summary>
        /// <param name="taskSV">The TaskService instance</param>
        /// <param name="userID">The ID of the user</param>
        /// <returns>A string indicating whether the task list was returned successfully</returns>
        private static string GetAllInProgressTest(TaskService taskSV, long userID)
        {
            string jsonRes = taskSV.GetAllInProgress(userID);
            Response<LinkedList<TaskSL>> res = JsonSerializer.Deserialize<Response<LinkedList<TaskSL>>>(jsonRes);
            if (res.errorMsg != null)
            {
                return $"GetAllInProgress for userID: {userID} Failed with error message: {res.errorMsg}, return value:{res.returnVal}";
            }
            else
            {
                return $"GetAllInProgress for userID: {userID} Succeeded with the return value {res.returnVal}";
            }

        }

        /// <summary>
        /// Tests editing the properties of an existing task in the specified board.
        /// </summary>
        /// <param name="taskSV">The TaskService instance.</param>
        /// <param name="userID">The ID of the user.</param>
        /// <param name="boardID">The ID of the board that contains the task.</param>
        /// <param name="taskID">The ID of the task to be edited.</param>
        /// <param name="dueDate">The new due date for the task.</param>
        /// <param name="title">The new title for the task.</param>
        /// <param name="description">The new description for the task.</param>
        /// <returns>A string indicating whether the task was edited successfully.</returns>
        internal static string EditTaskTest(TaskService taskSV, long userID, long boardID, long taskID, string title, string description, DateOnly dueDate)
        {
            string jsonRes = taskSV.EditTask(userID, boardID, taskID, title, description, dueDate);
            Response<TaskSL> res = JsonSerializer.Deserialize<Response<TaskSL>>(jsonRes);

            if (res.errorMsg != null)
            {
                return $"EditTask for boardID: {boardID}, taskID: {taskID} Failed with error message: {res.errorMsg}, return value:{res.returnVal}";
            }
            else
            {
                return $"EditTask for boardID: {boardID}, taskID: {taskID} Succeeded with the return value {res.returnVal}";
            }
        }


        

        

        static string validTitle = "Im A title";
        static string validTitle2 = "Im A new title";
        static string invalidTitle = new string('A',51);
        static string validDesc = "Im A description";
        static string validDesc2 = "Im A description2";
        static string invalidDesc = new string('B', 301);
        static DateOnly validDue = new DateOnly(2029, 1, 1);
        static DateOnly validDue2 = new DateOnly(2028, 1, 1);
        static DateOnly invalidDue = new DateOnly(2020, 1, 1);


        /// <summary>
        /// The function tests whether editing a task that has already reached the 'Done' column is restricted as expected.
        /// It creates a new user, board, and task, progresses the task to the 'Done' coloumn and then attempts to edit it.
        /// </summary>
        /// <param name="taskSV">TaskService instance</param>
        /// <param name="us">UserService instance</param>
        /// <param name="bs">BoardService instance</param>
        /// <returns>Success/Failed message as a string</returns>
        public static string TestEditingDoneTask(TaskService taskSV,UserService us,BoardService bs)
        {
            string registerJson = us.Register("bla_1@gmail.com", "Aa111111");
            Response<UserSL> u = JsonSerializer.Deserialize<Response<UserSL>>(registerJson);
            if (u.errorMsg != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {u.errorMsg}";

            string addBoardJson = bs.AddBoard(u.returnVal.Id, "BoardName1");
            Response<BoardSL> b = JsonSerializer.Deserialize<Response<BoardSL>>(addBoardJson);
            if(b.errorMsg != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {b.errorMsg}";

            string addTaskJson = taskSV.AddTask(u.returnVal.Id, b.returnVal.Id, validTitle, validDesc, validDue);
            Response<TaskSL> t = JsonSerializer.Deserialize<Response<TaskSL>>(addTaskJson);
            if (t.errorMsg != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {t.errorMsg}";

            string progTaskJson = taskSV.ProgressTask(u.returnVal.Id, b.returnVal.Id, t.returnVal.Id);
            Response<object> res1 = JsonSerializer.Deserialize<Response<object>>(progTaskJson);
            if (res1.errorMsg != null)
                return $"On 'ProgressTask' function: Failed to progress to 'in progress' coloumn, with the error message: {res1.errorMsg}";

            string progTaskJson2 = taskSV.ProgressTask(u.returnVal.Id, b.returnVal.Id, t.returnVal.Id);
            Response<object> res2 = JsonSerializer.Deserialize<Response<object>>(progTaskJson2);
            if (res2.errorMsg != null)
                return $"On 'ProgressTask' function: Failed to progress to 'done' coloumn, with the error message: {res1.errorMsg}";
            return EditTaskTest(taskSV, u.returnVal.Id,b.returnVal.Id, t.returnVal.Id,validTitle2, validDesc2, validDue2);
        }


        /// <summary>
        /// The function checks if a task can be edited or not.
        /// </summary>
        /// <param name="taskSV">  TaskService instance </param>
        /// <param name="us"> UserService instance  </param>
        /// <param name="bs">  BoardService instance </param>
        /// <returns> Success\Failed message as a string </returns>
        public static string TestEditingTaskSuccessfull(TaskService taskSV, UserService us, BoardService bs)
        {
            string registerJson = us.Register("bla_2@gmail.com", "Bb222222");
            Response<UserSL> u = JsonSerializer.Deserialize<Response<UserSL>>(registerJson);
            if (u.errorMsg != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {u.errorMsg}";

            string addBoardJson = bs.AddBoard(u.returnVal.Id, "BoardName2");
            Response<BoardSL> b = JsonSerializer.Deserialize<Response<BoardSL>>(addBoardJson);
            if (b.errorMsg != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {b.errorMsg}";

            string addTaskJson = taskSV.AddTask(u.returnVal.Id, b.returnVal.Id, validTitle, validDesc, validDue);
            Response<TaskSL> t = JsonSerializer.Deserialize<Response<TaskSL>>(addTaskJson);
            if (t.errorMsg != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {t.errorMsg}";
            return EditTaskTest(taskSV, u.returnVal.Id, b.returnVal.Id, t.returnVal.Id, validTitle2, validDesc2, validDue2);
        }

        /// <summary>
        /// Test editing task with invalid values.
        /// </summary>
        /// <param name="taskSV">TaskService instance</param>
        /// <param name="us">UserService instance</param>
        /// <param name="bs">BoardService instance</param>
        /// <returns>Success\Failed message as a string</returns>
        public static string TestEditingTaskUnsuccessfull(TaskService taskSV, UserService us, BoardService bs)
        {
            string registerJson = us.Register("bla_3@gmail.com", "Cc333333");
            Response<UserSL> u = JsonSerializer.Deserialize<Response<UserSL>>(registerJson);
            if (u.errorMsg != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {u.errorMsg}";

            string addBoardJson = bs.AddBoard(u.returnVal.Id, "BoardName3");
            Response<BoardSL> b = JsonSerializer.Deserialize<Response<BoardSL>>(addBoardJson);
            if (b.errorMsg != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {b.errorMsg}";

            string addTaskJson = taskSV.AddTask(u.returnVal.Id, b.returnVal.Id, validTitle, validDesc, validDue);
            Response<TaskSL> t = JsonSerializer.Deserialize<Response<TaskSL>>(addTaskJson);
            if (t.errorMsg != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {t.errorMsg}";
            return EditTaskTest(taskSV, u.returnVal.Id, b.returnVal.Id, t.returnVal.Id, invalidTitle, invalidDesc, invalidDue);
        }

        /// <summary>
        /// Test the pulling of all the 'In Progress' tasks of a certian user.
        /// Creating a user, a board and a few tasks, then progressing some tasks to 'in progress' coloumn and test the function.
        /// </summary>
        /// <param name="taskSV">TaskService instance</param>
        /// <param name="us">UserService instance</param>
        /// <param name="bs">BoardService instance</param>
        /// <returns>Success\Failed message as a string</returns>
        public static string TestPullAllInProgress(TaskService taskSV, UserService us, BoardService bs) 
        {
            // User creation & validation check. 
            string registerJson = us.Register("bla_4@gmail.com", "Dd444444");
            Response<UserSL> u = JsonSerializer.Deserialize<Response<UserSL>>(registerJson);
            if (u.errorMsg != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {u.errorMsg}";

            // Boards creation & validation checks.
            string addBoard1Json = bs.AddBoard(u.returnVal.Id, "BoardName1");
            Response<BoardSL> b1 = JsonSerializer.Deserialize<Response<BoardSL>>(addBoard1Json);
            if (b1.errorMsg != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {b1.errorMsg}";

            string addBoard2Json = bs.AddBoard(u.returnVal.Id, "BoardName2");
            Response<BoardSL> b2 = JsonSerializer.Deserialize<Response<BoardSL>>(addBoard2Json);
            if (b2.errorMsg != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {b2.errorMsg}";

            string addBoard3Json = bs.AddBoard(u.returnVal.Id, "BoardName3");
            Response<BoardSL> b3 = JsonSerializer.Deserialize<Response<BoardSL>>(addBoard3Json);
            if (b3.errorMsg != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {b3.errorMsg}";

            // Tasks creation & validation checks.
            string addTask11Json = taskSV.AddTask(u.returnVal.Id, b1.returnVal.Id, "validTitle11", "validDesc1", validDue);
            Response<TaskSL> t11 = JsonSerializer.Deserialize<Response<TaskSL>>(addTask11Json);
            if (t11.errorMsg != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {t11.errorMsg}";
            string progTask11Json = taskSV.ProgressTask(u.returnVal.Id, b1.returnVal.Id, t11.returnVal.Id);
            Response<object> res1 = JsonSerializer.Deserialize<Response<object>>(progTask11Json);
            if (res1.errorMsg != null)
                return $"On 'ProgressTask' function: Failed to progress to 'in progress' coloumn, with the erroe message: {res1.errorMsg}";


            string addTask12Json = taskSV.AddTask(u.returnVal.Id, b1.returnVal.Id, "validTitle12", "validDesc12", validDue);
            Response<TaskSL> t12 = JsonSerializer.Deserialize<Response<TaskSL>>(addTask12Json);
            if (t12.errorMsg != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {t12.errorMsg}";
            string progTask12Json = taskSV.ProgressTask(u.returnVal.Id, b1.returnVal.Id, t12.returnVal.Id);
            Response<object> res2 = JsonSerializer.Deserialize<Response<object>>(progTask12Json);
            if (res2.errorMsg != null)
                return $"On 'ProgressTask' function: Failed to progress to 'in progress' coloumn, with the erroe message: {res2.errorMsg}";


            string addTask21Json = taskSV.AddTask(u.returnVal.Id, b2.returnVal.Id, "validTitle21", "validDesc21", validDue);
            Response<TaskSL> t21 = JsonSerializer.Deserialize<Response<TaskSL>>(addTask21Json);
            if (t21.errorMsg != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {t21.errorMsg}";
            string progTask21Json = taskSV.ProgressTask(u.returnVal.Id, b2.returnVal.Id, t21.returnVal.Id);
            Response<object> res3 = JsonSerializer.Deserialize<Response<object>>(progTask21Json);
            if (res3.errorMsg != null)
                return $"On 'ProgressTask' function: Failed to progress to 'in progress' coloumn, with the erroe message: {res3.errorMsg}";


            string addTask22Json = taskSV.AddTask(u.returnVal.Id, b2.returnVal.Id, "validTitle22", "validDesc22", validDue);
            Response<TaskSL> t22 = JsonSerializer.Deserialize<Response<TaskSL>>(addTask22Json);
            if (t22.errorMsg != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {t22.errorMsg}";
            string progTask22Json = taskSV.ProgressTask(u.returnVal.Id, b2.returnVal.Id, t22.returnVal.Id);
            Response<object> res4 = JsonSerializer.Deserialize<Response<object>>(progTask22Json);
            if (res4.errorMsg != null)
                return $"On 'ProgressTask' function: Failed to progress to 'in progress' coloumn, with the erroe message: {res4.errorMsg}";


            //intentionaly not progressed
            string addTask23Json = taskSV.AddTask(u.returnVal.Id, b2.returnVal.Id, "validTitle23", "validDesc23", validDue);
            Response<TaskSL> t23 = JsonSerializer.Deserialize<Response<TaskSL>>(addTask23Json);
            if (t23.errorMsg != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {t23.errorMsg}";

            string addTask31Json = taskSV.AddTask(u.returnVal.Id, b3.returnVal.Id, "validTitle31", "validDesc31", validDue);
            Response<TaskSL> t31 = JsonSerializer.Deserialize<Response<TaskSL>>(addTask31Json);
            if (t31.errorMsg != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {t31.errorMsg}";
            string progTask31Json = taskSV.ProgressTask(u.returnVal.Id, b3.returnVal.Id, t31.returnVal.Id);
            Response<object> res5 = JsonSerializer.Deserialize<Response<object>>(progTask31Json);
            if (res5.errorMsg != null)
                return $"On 'ProgressTask' function: Failed to progress to 'in progress' coloumn, with the erroe message: {res5.errorMsg}";


            string addTask32Json = taskSV.AddTask(u.returnVal.Id, b3.returnVal.Id, "validTitle32", "validDesc32", validDue);
            Response<TaskSL> t32 = JsonSerializer.Deserialize<Response<TaskSL>>(addTask32Json);
            if (t32.errorMsg != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {t32.errorMsg}";
            string progTask32Json = taskSV.ProgressTask(u.returnVal.Id, b3.returnVal.Id, t32.returnVal.Id);
            Response<object> res6 = JsonSerializer.Deserialize<Response<object>>(progTask32Json);
            if (res6.errorMsg != null)
                return $"On 'ProgressTask' function: Failed to progress to 'in progress' coloumn, with the erroe message: {res6.errorMsg}";


            //intentionaly not progressed
            string addTask33Json = taskSV.AddTask(u.returnVal.Id, b3.returnVal.Id, "validTitle33", "validDesc33", validDue);
            Response<TaskSL> t33 = JsonSerializer.Deserialize<Response<TaskSL>>(addTask33Json);
            if (t33.errorMsg != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {t33.errorMsg}";

            return GetAllInProgressTest(taskSV, u.returnVal.Id);
        }

        /// <summary>
        /// The function checks if a task was added successfully to the column.
        /// </summary>
        /// <param name="taskSV">  TaskService instance</param>
        /// <param name="us"> UserService instance  </param>
        /// <param name="bs">  BoardService instance </param>
        /// <returns> Success\Failed message as a string </returns>
        public static string TestAddTaskSucessful(TaskService taskSV, UserService us, BoardService bs) 
        {
            string registerJson = us.Register("bla_5@gmail.com", "Ee555555");
            Response<UserSL> u = JsonSerializer.Deserialize<Response<UserSL>>(registerJson);
            if (u.errorMsg != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {u.errorMsg}";

            string addBoardJson = bs.AddBoard(u.returnVal.Id, "BoardName");
            Response<BoardSL> b = JsonSerializer.Deserialize<Response<BoardSL>>(addBoardJson);
            if (b.errorMsg != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {b.errorMsg}";
            return AddTaskTest(taskSV, u.returnVal.Id, b.returnVal.Id, validTitle, validDesc, validDue);
        }


        /// <summary>
        /// The function checks if a task with invalid input was added to the column.
        /// </summary>
        /// <param name="taskSV">  TaskService instance</param>
        /// <param name="us"> UserService instance  </param>
        /// <param name="bs">  BoardService instance </param>
        /// <returns> Success\Failed message as a string </returns>
        public static string TestAddTaskUnsucessful(TaskService taskSV, UserService us, BoardService bs)
        {
            string registerJson = us.Register("bla_5@gmail.com", "Ee555555");
            Response<UserSL> u = JsonSerializer.Deserialize<Response<UserSL>>(registerJson);
            if (u.errorMsg != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {u.errorMsg}";

            string addBoardJson = bs.AddBoard(u.returnVal.Id, "BoardName");
            Response<BoardSL> b = JsonSerializer.Deserialize<Response<BoardSL>>(addBoardJson);
            if (b.errorMsg != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {b.errorMsg}";
            return AddTaskTest(taskSV, u.returnVal.Id, b.returnVal.Id, invalidTitle, validDesc, validDue);
        }


        /// <summary>
        /// The function tests whether a task can be successfully retrieved using its ID.
        /// It registers a new user, creates a board and a task, then attempts to retrieve the task by ID.
        /// </summary>
        /// <param name="taskSV">TaskService instance</param>
        /// <param name="us">UserService instance</param>
        /// <param name="bs">BoardService instance</param>
        /// <returns>Success/Failed message as a string</returns>
        public static string TestGetTaskSucessful(TaskService taskSV, UserService us, BoardService bs) 
        {
            string registerJson = us.Register("bla_6@gmail.com", "Ff666666");
            Response<UserSL> u = JsonSerializer.Deserialize<Response<UserSL>>(registerJson);
            if (u.errorMsg != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {u.errorMsg}";

            string addBoardJson = bs.AddBoard(u.returnVal.Id, "BoardName");
            Response<BoardSL> b = JsonSerializer.Deserialize<Response<BoardSL>>(addBoardJson);
            if (b.errorMsg != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {b.errorMsg}";

            string addTaskJson = taskSV.AddTask(u.returnVal.Id, b.returnVal.Id, validTitle, validDesc, validDue);
            Response<TaskSL> t = JsonSerializer.Deserialize<Response<TaskSL>>(addTaskJson);
            if (t.errorMsg != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {t.errorMsg}";
            return GetTaskTest(taskSV, u.returnVal.Id, b.returnVal.Id,t.returnVal.Id);
        }


        /// <summary>
        /// The function tests if the function GetTask fails when receives a wrong TaskId.
        /// It registers a new user, creates a board and a task, then attempts to retrieve the task by ID.
        /// </summary>
        /// <param name="taskSV">TaskService instance</param>
        /// <param name="us">UserService instance</param>
        /// <param name="bs">BoardService instance</param>
        /// <returns>Success/Failed message as a string</returns>
        public static string TestGetTaskUnsucessful(TaskService taskSV, UserService us, BoardService bs)
        {
            string registerJson = us.Register("bla_6@gmail.com", "Ff666666");
            Response<UserSL> u = JsonSerializer.Deserialize<Response<UserSL>>(registerJson);
            if (u.errorMsg != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {u.errorMsg}";

            string addBoardJson = bs.AddBoard(u.returnVal.Id, "BoardName");
            Response<BoardSL> b = JsonSerializer.Deserialize<Response<BoardSL>>(addBoardJson);
            if (b.errorMsg != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {b.errorMsg}";

            string addTaskJson = taskSV.AddTask(u.returnVal.Id, b.returnVal.Id, validTitle, validDesc, validDue);
            Response<TaskSL> t = JsonSerializer.Deserialize<Response<TaskSL>>(addTaskJson);
            if (t.errorMsg != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {t.errorMsg}";
            return GetTaskTest(taskSV, u.returnVal.Id, b.returnVal.Id, t.returnVal.Id - 1);
        }

    }
}
