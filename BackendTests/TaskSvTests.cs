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
        internal static string AddTaskTest(TaskService taskSV,long userID, long boardID, string title, string description, DateTime dueDate)
        {
            string jsonRes = taskSV.AddTask(userID, boardID, title, description, dueDate);
            Response<TaskSL> res = JsonSerializer.Deserialize<Response<TaskSL>>(jsonRes);

            if (res.ErrorMessage != null)
                return $"FAIL - AddTask for boardID: {boardID} and title: {title} Failed with error message: {res.ErrorMessage} ,return value:{res.ReturnValue}";
            else
                return $"SUCCESS - AddTask for boardID: {boardID} and title: {title} Succeeded with the return value {res.ReturnValue}";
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

            if (res.ErrorMessage != null)
                return $"FAIL - DelTask for boardID: {boardID} and taskID: {taskID} Failed with error message: {res.ErrorMessage}, return value:{res.ReturnValue}";
            else
                return $"SUCCESS - DelTask for boardID: {boardID} and taskID: {taskID} Succeeded with the return value {res.ReturnValue}";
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

            if (res.ErrorMessage != null)
                return $"FAIL - GetTask for boardID: {boardID}, taskID: {taskID} Failed with error message: {res.ErrorMessage}, return value:{res.ReturnValue}";            
            else
                return $"SUCCESS - GetTask for boardID: {boardID}, taskID: {taskID} Succeeded with the return value {res.ReturnValue}";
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

            if (res.ErrorMessage != null)
                return $"FAIL - ProgressTask for boardID: {boardID} and taskID: {taskID} Failed with error message: {res.ErrorMessage}, return value:{res.ReturnValue}";
            else
                return $"SUCCESS - ProgressTask for boardID: {boardID} and taskID: {taskID} Succeeded with the return value {res.ReturnValue}";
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
            if (res.ErrorMessage != null)
                return $"FAIL - GetAllInProgress for userID: {userID} Failed with error message: {res.ErrorMessage}, return value:{res.ReturnValue}";
            else
                return $"SUCCESS - GetAllInProgress for userID: {userID} Succeeded with the return value {res.ReturnValue}";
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
        internal static string EditTaskTest(TaskService taskSV, long userID, long boardID, long taskID, string title, string description, DateTime dueDate)
        {
            string jsonRes = taskSV.EditTask(userID, boardID, taskID, title, description, dueDate);
            Response<TaskSL> res = JsonSerializer.Deserialize<Response<TaskSL>>(jsonRes);

            if (res.ErrorMessage != null)
                return $"FAIL - EditTask for boardID: {boardID}, taskID: {taskID} Failed with error message: {res.ErrorMessage}, return value:{res.ReturnValue}";
            else
                return $"SUCCESS - EditTask for boardID: {boardID}, taskID: {taskID} Succeeded with the return value {res.ReturnValue}";
        }

        /// <summary>
        /// Tests assigning a task to a specific user in the specified board.
        /// </summary>
        /// <param name="taskSV">Task Service instance.</param>
        /// <param name="assignerID">The ID of the assigner.</param>
        /// <param name="assigneeID">The ID of the assignee.</param>
        /// <param name="boardID">the ID of the board.</param>
        /// <param name="taskID">the ID of the task.</param>
        /// <returns></returns>
        internal static string AssignTaskTest(TaskService taskSV, long assignerID, long assigneeID, long boardID, long taskID)
        {
            string jsonRes = taskSV.AssignTask(assignerID, assigneeID, boardID, taskID);
            Response<TaskSL> res = JsonSerializer.Deserialize<Response<TaskSL>>(jsonRes);

            if (res.ErrorMessage != null)
                return $"FAIL - Failed to assign task (taskID: {taskID}) on board {boardID} from user {assignerID} to user {assigneeID}. Error: {res.ErrorMessage}. Return value: {{res.ReturnValue}}\r\n\r\n";
            else
                return $"SUCCESS - AssignTaskTest for assignerID: {assignerID}, assigneeID: {assigneeID} boardID: {boardID}, taskID: {taskID} Succeeded with the return value {res.ReturnValue}";
        }




        static string validTitle = "Im A title";
        static string validTitle2 = "Im A new title";
        static string invalidTitle = new string('A',51);
        static string validDesc = "Im A description";
        static string validDesc2 = "Im A description2";
        static string invalidDesc = new string('B', 301);
        static DateTime validDue = new DateTime(2029, 1, 1);
        static DateTime validDue2 = new DateTime(2028, 1, 1);
        static DateTime invalidDue = new DateTime(2020, 1, 1);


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
            if (u.ErrorMessage != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {u.ErrorMessage}";

            string addBoardJson = bs.AddBoard(u.ReturnValue.Id, "BoardName1");
            Response<BoardSL> b = JsonSerializer.Deserialize<Response<BoardSL>>(addBoardJson);
            if(b.ErrorMessage != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {b.ErrorMessage}";

            string addTaskJson = taskSV.AddTask(u.ReturnValue.Id, b.ReturnValue.Id, validTitle, validDesc, validDue);
            Response<TaskSL> t = JsonSerializer.Deserialize<Response<TaskSL>>(addTaskJson);
            if (t.ErrorMessage != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {t.ErrorMessage}";

            Response<object> assignRes = JsonSerializer.Deserialize<Response<object>>(taskSV.AssignTask(u.ReturnValue.Id, u.ReturnValue.Id, b.ReturnValue.Id, t.ReturnValue.Id));

            string progTaskJson = taskSV.ProgressTask(u.ReturnValue.Id, b.ReturnValue.Id, t.ReturnValue.Id);
            Response<object> res1 = JsonSerializer.Deserialize<Response<object>>(progTaskJson);
            if (res1.ErrorMessage != null)
                return $"On 'ProgressTask' function: Failed to progress to 'in progress' coloumn, with the error message: {res1.ErrorMessage}";

            string progTaskJson2 = taskSV.ProgressTask(u.ReturnValue.Id, b.ReturnValue.Id, t.ReturnValue.Id);
            Response<object> res2 = JsonSerializer.Deserialize<Response<object>>(progTaskJson2);
            if (res2.ErrorMessage != null)
                return $"On 'ProgressTask' function: Failed to progress to 'done' coloumn, with the error message: {res1.ErrorMessage}";
            
            string editStatus = EditTaskTest(taskSV, u.ReturnValue.Id, b.ReturnValue.Id, t.ReturnValue.Id, validTitle2, validDesc2, validDue2);
            return editStatus.Contains("Failed") ? "SUCCESS - EditTaskTest succeeded - didn't edit done task." : "FAIL - EditTaskTest failed - did edit a done task!";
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
            if (u.ErrorMessage != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {u.ErrorMessage}";

            string addBoardJson = bs.AddBoard(u.ReturnValue.Id, "BoardName2");
            Response<BoardSL> b = JsonSerializer.Deserialize<Response<BoardSL>>(addBoardJson);
            if (b.ErrorMessage != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {b.ErrorMessage}";

            string addTaskJson = taskSV.AddTask(u.ReturnValue.Id, b.ReturnValue.Id, validTitle, validDesc, validDue);
            Response<TaskSL> t = JsonSerializer.Deserialize<Response<TaskSL>>(addTaskJson);
            if (t.ErrorMessage != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {t.ErrorMessage}";
            return EditTaskTest(taskSV, u.ReturnValue.Id, b.ReturnValue.Id, t.ReturnValue.Id, validTitle2, validDesc2, validDue2);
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
            if (u.ErrorMessage != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {u.ErrorMessage}";

            string addBoardJson = bs.AddBoard(u.ReturnValue.Id, "BoardName3");
            Response<BoardSL> b = JsonSerializer.Deserialize<Response<BoardSL>>(addBoardJson);
            if (b.ErrorMessage != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {b.ErrorMessage}";

            string addTaskJson = taskSV.AddTask(u.ReturnValue.Id, b.ReturnValue.Id, validTitle, validDesc, validDue);
            Response<TaskSL> t = JsonSerializer.Deserialize<Response<TaskSL>>(addTaskJson);
            if (t.ErrorMessage != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {t.ErrorMessage}";

            string editStatus = EditTaskTest(taskSV, u.ReturnValue.Id, b.ReturnValue.Id, t.ReturnValue.Id, invalidTitle, invalidDesc, invalidDue);
            return editStatus.Contains("Failed") ? "SUCCESS - EditTaskTest succeeded - didn't edit task with wrong input." : "FAIL - EditTaskTest failed - did edit the task with the wrong input!";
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
            if (u.ErrorMessage != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {u.ErrorMessage}";

            // Boards creation & validation checks.
            string addBoard1Json = bs.AddBoard(u.ReturnValue.Id, "BoardName1");
            Response<BoardSL> b1 = JsonSerializer.Deserialize<Response<BoardSL>>(addBoard1Json);
            if (b1.ErrorMessage != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {b1.ErrorMessage}";

            string addBoard2Json = bs.AddBoard(u.ReturnValue.Id, "BoardName2");
            Response<BoardSL> b2 = JsonSerializer.Deserialize<Response<BoardSL>>(addBoard2Json);
            if (b2.ErrorMessage != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {b2.ErrorMessage}";

            string addBoard3Json = bs.AddBoard(u.ReturnValue.Id, "BoardName3");
            Response<BoardSL> b3 = JsonSerializer.Deserialize<Response<BoardSL>>(addBoard3Json);
            if (b3.ErrorMessage != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {b3.ErrorMessage}";

            // Tasks creation & validation checks.
            string addTaskJson, assignJson, progTaskJson;
            Response<TaskSL> t;
            Response<object> assignRes;
            Response<object> res;
            for(int i = 0; i < 9; i++)
            {

                if (i < 2) // Adding to the first Board
                {
                    addTaskJson = taskSV.AddTask(u.ReturnValue.Id, b1.ReturnValue.Id, "validTitle1", "validDesc1", validDue);
                    t = JsonSerializer.Deserialize<Response<TaskSL>>(addTaskJson);
                    if (t.ErrorMessage != null)
                        return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {t.ErrorMessage}";

                    assignJson = taskSV.AssignTask(u.ReturnValue.Id, u.ReturnValue.Id, b1.ReturnValue.Id, t.ReturnValue.Id);
                    assignRes = JsonSerializer.Deserialize<Response<object>>(assignJson);
                    if (assignRes.ErrorMessage != null)
                        return $"On 'AssignTask' function: There was a problem in the assignment of the task, with the error message: {assignRes.ErrorMessage}";


                    progTaskJson = taskSV.ProgressTask(u.ReturnValue.Id, b1.ReturnValue.Id, t.ReturnValue.Id);
                    res = JsonSerializer.Deserialize<Response<object>>(progTaskJson);
                    if (res.ErrorMessage != null)
                        return $"On 'ProgressTask' function: Failed to progress to 'in progress' coloumn, with the erroe message: {res.ErrorMessage}";
                    continue;
                }

                if (i >= 3 && i < 5) // Adding to the second Board
                {
                    addTaskJson = taskSV.AddTask(u.ReturnValue.Id, b2.ReturnValue.Id, "validTitle2", "validDesc2", validDue);
                    t = JsonSerializer.Deserialize<Response<TaskSL>>(addTaskJson);
                    if (t.ErrorMessage != null)
                        return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {t.ErrorMessage}";
                    
                    assignJson = taskSV.AssignTask(u.ReturnValue.Id, u.ReturnValue.Id, b2.ReturnValue.Id, t.ReturnValue.Id);
                    assignRes = JsonSerializer.Deserialize<Response<object>>(assignJson);
                    if (assignRes.ErrorMessage != null)
                        return $"On 'AssignTask' function: There was a problem in the assignment of the task, with the error message: {assignRes.ErrorMessage}";

                    progTaskJson = taskSV.ProgressTask(u.ReturnValue.Id, b2.ReturnValue.Id, t.ReturnValue.Id);
                    res = JsonSerializer.Deserialize<Response<object>>(progTaskJson);
                    if (res.ErrorMessage != null)
                        return $"On 'ProgressTask' function: Failed to progress to 'in progress' coloumn, with the erroe message: {res.ErrorMessage}";
                    continue;
                }
                // Adding to the third Board
               addTaskJson = taskSV.AddTask(u.ReturnValue.Id, b3.ReturnValue.Id, "validTitle3", "validDesc3", validDue);
                t = JsonSerializer.Deserialize<Response<TaskSL>>(addTaskJson);
                if (t.ErrorMessage != null)
                    return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {t.ErrorMessage}";

                assignJson = taskSV.AssignTask(u.ReturnValue.Id, u.ReturnValue.Id, b3.ReturnValue.Id, t.ReturnValue.Id);
                assignRes = JsonSerializer.Deserialize<Response<object>>(assignJson);
                if (assignRes.ErrorMessage != null)
                    return $"On 'AssignTask' function: There was a problem in the assignment of the task, with the error message: {assignRes.ErrorMessage}";

                if (i == 8) continue; // Won't progress the final task

                progTaskJson = taskSV.ProgressTask(u.ReturnValue.Id, b3.ReturnValue.Id, t.ReturnValue.Id);
                res = JsonSerializer.Deserialize<Response<object>>(progTaskJson);
                if (res.ErrorMessage != null)
                    return $"On 'ProgressTask' function: Failed to progress to 'in progress' coloumn, with the erroe message: {res.ErrorMessage}";
            }
            return GetAllInProgressTest(taskSV, u.ReturnValue.Id);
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
            if (u.ErrorMessage != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {u.ErrorMessage}";

            string addBoardJson = bs.AddBoard(u.ReturnValue.Id, "BoardName");
            Response<BoardSL> b = JsonSerializer.Deserialize<Response<BoardSL>>(addBoardJson);
            if (b.ErrorMessage != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {b.ErrorMessage}";
            return AddTaskTest(taskSV, u.ReturnValue.Id, b.ReturnValue.Id, validTitle, validDesc, validDue);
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
            string registerJson = us.Register("bla_5b@gmail.com", "Ee555555");
            Response<UserSL> u = JsonSerializer.Deserialize<Response<UserSL>>(registerJson);
            if (u.ErrorMessage != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {u.ErrorMessage}";

            string addBoardJson = bs.AddBoard(u.ReturnValue.Id, "BoardName");
            Response<BoardSL> b = JsonSerializer.Deserialize<Response<BoardSL>>(addBoardJson);
            if (b.ErrorMessage != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {b.ErrorMessage}";
            
            string addStatus = AddTaskTest(taskSV, u.ReturnValue.Id, b.ReturnValue.Id, invalidTitle, invalidDesc, invalidDue);
            return addStatus.Contains("Failed") ? "SUCCESS - AddTaskTest succeeded - didn't add the task." : "FAIL - AddTaskTest failed - did edit the task!";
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
            if (u.ErrorMessage != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {u.ErrorMessage}";

            string addBoardJson = bs.AddBoard(u.ReturnValue.Id, "BoardName");
            Response<BoardSL> b = JsonSerializer.Deserialize<Response<BoardSL>>(addBoardJson);
            if (b.ErrorMessage != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {b.ErrorMessage}";

            string addTaskJson = taskSV.AddTask(u.ReturnValue.Id, b.ReturnValue.Id, validTitle, validDesc, validDue);
            Response<TaskSL> t = JsonSerializer.Deserialize<Response<TaskSL>>(addTaskJson);
            if (t.ErrorMessage != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {t.ErrorMessage}";
            return GetTaskTest(taskSV, u.ReturnValue.Id, b.ReturnValue.Id,t.ReturnValue.Id);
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
            string registerJson = us.Register("bla_6b@gmail.com", "Ff666666");
            Response<UserSL> u = JsonSerializer.Deserialize<Response<UserSL>>(registerJson);
            if (u.ErrorMessage != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {u.ErrorMessage}";

            string addBoardJson = bs.AddBoard(u.ReturnValue.Id, "BoardName");
            Response<BoardSL> b = JsonSerializer.Deserialize<Response<BoardSL>>(addBoardJson);
            if (b.ErrorMessage != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {b.ErrorMessage}";

            string addTaskJson = taskSV.AddTask(u.ReturnValue.Id, b.ReturnValue.Id, validTitle, validDesc, validDue);
            Response<TaskSL> t = JsonSerializer.Deserialize<Response<TaskSL>>(addTaskJson);
            if (t.ErrorMessage != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {t.ErrorMessage}";

            string getStatus = GetTaskTest(taskSV, u.ReturnValue.Id, b.ReturnValue.Id, t.ReturnValue.Id - 1);
            return getStatus.Contains("Failed") ? "SUCCESS - GetTaskTest succeeded - wasn't able to get a task." : "FAIL - GetTaskTest failed - did get a task!";
        }

        /// <summary>
        /// Tests that a task can be successfully assigned from one user (the assigner) to another (the assignee).
        /// It registers two users, creates a board and a task under the assigner, join the other user to the board then calls AssignTaskTest
        /// and verifies that the assignment succeeds with no error message.
        /// </summary>
        /// <param name="taskSV">Instance of TaskService.</param>
        /// <param name="us">Instance of UserService.</param>
        /// <param name="bs">Instance of BoardService.</param>
        /// <returns>
        /// A string beginning with "SUCCESS" if the assignment succeeded as expected,
        /// or "FAIL" with detailed error information otherwise.
        /// </returns>
        public static string TestAssignTaskSuccessful(TaskService taskSV, UserService us, BoardService bs)
        {
            string assignerJson = us.Register("assigner@gmail.com", "Xx123456");
            Response<UserSL> assignerRes = JsonSerializer.Deserialize<Response<UserSL>>(assignerJson);
            if (assignerRes.ErrorMessage != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {assignerRes.ErrorMessage}";

            string assigneeJson = us.Register("assignee@gmail.com", "Yy123456");
            Response<UserSL> assigneeRes = JsonSerializer.Deserialize<Response<UserSL>>(assigneeJson);
            if (assigneeRes.ErrorMessage != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {assigneeRes.ErrorMessage}";

            string addBoardJson = bs.AddBoard(assignerRes.ReturnValue.Id, "AssignmentBoard");
            Response<BoardSL> boardRes = JsonSerializer.Deserialize<Response<BoardSL>>(addBoardJson);
            if (boardRes.ErrorMessage != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {boardRes.ErrorMessage}";

            string addTaskJson = taskSV.AddTask(assignerRes.ReturnValue.Id, boardRes.ReturnValue.Id, validTitle, validDesc, validDue);
            Response<TaskSL> taskRes = JsonSerializer.Deserialize<Response<TaskSL>>(addTaskJson);
            if (taskRes.ErrorMessage != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {taskRes.ErrorMessage}";

            string joinBoardJson = bs.JoinBoard(assigneeRes.ReturnValue.Id, boardRes.ReturnValue.Id);
            Response<object> joinBoardRes = JsonSerializer.Deserialize<Response<object>>(joinBoardJson);
            if (joinBoardRes.ErrorMessage != null)
                return $"On 'JoinBoard' function: There was a problem in joining the board, with the error message: {joinBoardRes.ErrorMessage}";

            string assignResult = AssignTaskTest(taskSV, assignerRes.ReturnValue.Id, assigneeRes.ReturnValue.Id, boardRes.ReturnValue.Id, taskRes.ReturnValue.Id);

            return assignResult.Contains("Failed") ? $"FAIL - AssignTaskTest failed" : $"SUCCESS - AssignTaskTest succeeded";
        }

        /// <summary>
        /// Tests that attempting to assign a task to an invalid (non-existent) user is correctly rejected.
        /// It registers an assigner, creates a board and a task, then calls AssignTaskTest with assigneeID = -1
        /// and verifies that the service returns a failure with an appropriate error message.
        /// </summary>
        /// <param name="taskSV">Instance of TaskService.</param>
        /// <param name="us">Instance of UserService.</param>
        /// <param name="bs">Instance of BoardService.</param>
        /// <returns>
        /// A string beginning with "SUCCESS" if the assignment was rejected as expected,
        /// or "FAIL" with detailed information if the assignment unexpectedly succeeded.
        /// </returns>
        public static string TestAssignTaskInvalidAssignee(TaskService taskSV, UserService us, BoardService bs)
        {
            string assignerJson = us.Register("assigner2@gmail.com", "Xx123456");
            Response<UserSL> assignerRes = JsonSerializer.Deserialize<Response<UserSL>>(assignerJson);
            if (assignerRes.ErrorMessage != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {assignerRes.ErrorMessage}";

            string addBoardJson = bs.AddBoard(assignerRes.ReturnValue.Id, "AssignmentBoard");
            Response<BoardSL> boardRes = JsonSerializer.Deserialize<Response<BoardSL>>(addBoardJson);
            if (boardRes.ErrorMessage != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {boardRes.ErrorMessage}";

            string addTaskJson = taskSV.AddTask(assignerRes.ReturnValue.Id, boardRes.ReturnValue.Id, validTitle, validDesc, validDue);
            Response<TaskSL> taskRes = JsonSerializer.Deserialize<Response<TaskSL>>(addTaskJson);
            if (taskRes.ErrorMessage != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {taskRes.ErrorMessage}";

            long invalidAssigneeId = -1;
            string assignResult = AssignTaskTest(taskSV, assignerRes.ReturnValue.Id, invalidAssigneeId, boardRes.ReturnValue.Id, taskRes.ReturnValue.Id);

            return assignResult.Contains("Failed") ? $"SUCCESS - AssignTaskTest rejected invalid assignee as expected" : $"FAIL - AssignTaskTest unexpectedly succeeded with invalid assignee";
        }

        /// <summary>
        /// Tests that assigning with an invalid task ID is rejected.
        /// It registers an assigner and an assignee, creates a board and a task,
        /// then calls AssignTaskTest with taskID = -1 and verifies failure.
        /// </summary>
        /// <param name="taskSV">Instance of TaskService.</param>
        /// <param name="us">Instance of UserService.</param>
        /// <param name="bs">Instance of BoardService.</param>
        /// <returns>
        /// A string beginning with "SUCCESS" if the invalid-task assignment was rejected,
        /// or "FAIL" if it unexpectedly succeeded.
        /// </returns>
        public static string TestAssignTaskInvalidTask(TaskService taskSV, UserService us, BoardService bs)
        {
            string assignerJson = us.Register("assigner3@gmail.com", "Aa777777");
            Response<UserSL> assignerRes = JsonSerializer.Deserialize<Response<UserSL>>(assignerJson);
            if (assignerRes.ErrorMessage != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {assignerRes.ErrorMessage}";

            string assigneeJson = us.Register("assignee3@gmail.com", "Bb888888");
            Response<UserSL> assigneeRes = JsonSerializer.Deserialize<Response<UserSL>>(assigneeJson);
            if (assigneeRes.ErrorMessage != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {assigneeRes.ErrorMessage}";

            string addBoardJson = bs.AddBoard(assignerRes.ReturnValue.Id, "InvalidTaskBoard");
            Response<BoardSL> boardRes = JsonSerializer.Deserialize<Response<BoardSL>>(addBoardJson);
            if (boardRes.ErrorMessage != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {boardRes.ErrorMessage}";

            string addTaskJson = taskSV.AddTask(assignerRes.ReturnValue.Id, boardRes.ReturnValue.Id, validTitle, validDesc, validDue);
            Response<TaskSL> taskRes = JsonSerializer.Deserialize<Response<TaskSL>>(addTaskJson);
            if (taskRes.ErrorMessage != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {taskRes.ErrorMessage}";

            string joinBoardJson = bs.JoinBoard(assigneeRes.ReturnValue.Id, boardRes.ReturnValue.Id);
            Response<object> joinBoardRes = JsonSerializer.Deserialize<Response<object>>(joinBoardJson);
            if (joinBoardRes.ErrorMessage != null)
                return $"On 'JoinBoard' function: There was a problem in joining the board, with the error message: {joinBoardRes.ErrorMessage}";

            long invalidTaskId = -1;
            string assignResult = AssignTaskTest(taskSV, assignerRes.ReturnValue.Id, assigneeRes.ReturnValue.Id, boardRes.ReturnValue.Id, invalidTaskId);
            return assignResult.Contains("Failed") ? $"SUCCESS - AssignTaskTest rejected invalid taskID as expected" : $"FAIL - AssignTaskTest unexpectedly assigned invalid taskID";
        }

        /// <summary>
        /// Tests that assigning with an invalid board ID is rejected.
        /// It registers an assigner and an assignee, creates a board and a task,
        /// then calls AssignTaskTest with boardID = -1 and verifies failure.
        /// </summary>
        /// <param name="taskSV">Instance of TaskService.</param>
        /// <param name="us">Instance of UserService.</param>
        /// <param name="bs">Instance of BoardService.</param>
        /// <returns>
        /// A string beginning with "SUCCESS" if the invalid-board assignment was rejected,
        /// or "FAIL" if it unexpectedly succeeded.
        /// </returns>
        public static string TestAssignTaskInvalidBoard(TaskService taskSV, UserService us, BoardService bs)
        {
            string assignerJson = us.Register("assigner4@gmail.com", "Aa999999");
            Response<UserSL> assignerRes = JsonSerializer.Deserialize<Response<UserSL>>(assignerJson);
            if (assignerRes.ErrorMessage != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {assignerRes.ErrorMessage}";

            string assigneeJson = us.Register("assignee4@gmail.com", "Cc000000");
            Response<UserSL> assigneeRes = JsonSerializer.Deserialize<Response<UserSL>>(assigneeJson);
            if (assigneeRes.ErrorMessage != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {assigneeRes.ErrorMessage}";

            string addBoardJson = bs.AddBoard(assignerRes.ReturnValue.Id, "InvalidBoardBoard");
            Response<BoardSL> boardRes = JsonSerializer.Deserialize<Response<BoardSL>>(addBoardJson);
            if (boardRes.ErrorMessage != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {boardRes.ErrorMessage}";

            string addTaskJson = taskSV.AddTask(assignerRes.ReturnValue.Id, boardRes.ReturnValue.Id, validTitle, validDesc, validDue);
            Response<TaskSL> taskRes = JsonSerializer.Deserialize<Response<TaskSL>>(addTaskJson);
            if (taskRes.ErrorMessage != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {taskRes.ErrorMessage}";

            string joinBoardJson = bs.JoinBoard(assigneeRes.ReturnValue.Id, boardRes.ReturnValue.Id);
            Response<object> joinBoardRes = JsonSerializer.Deserialize<Response<object>>(joinBoardJson);
            if (joinBoardRes.ErrorMessage != null)
                return $"On 'JoinBoard' function: There was a problem in joining the board, with the error message: {joinBoardRes.ErrorMessage}";

            long invalidBoardId = -1;
            string assignResult = AssignTaskTest(taskSV, assignerRes.ReturnValue.Id, assigneeRes.ReturnValue.Id, invalidBoardId, taskRes.ReturnValue.Id);
            return assignResult.Contains("Failed") ? $"SUCCESS - AssignTaskTest rejected invalid boardID as expected" : $"FAIL - AssignTaskTest unexpectedly assigned invalid boardID";
        }

        /// <summary>
        /// Tests that assigning a task to a user who is not a member of the board is rejected.
        /// It registers an assigner and an assignee, creates a board and a task under the assigner,
        /// but does not add the assignee to the board. Then it attempts to assign the task to the assignee.
        /// The test verifies that the assignment fails appropriately.
        /// </summary>
        /// <param name="taskSV">Instance of TaskService.</param>
        /// <param name="us">Instance of UserService.</param>
        /// <param name="bs">Instance of BoardService.</param>
        /// <returns>
        /// A string beginning with "SUCCESS" if the assignment was rejected as expected,
        /// or "FAIL" if it unexpectedly succeeded.
        /// </returns>
        public static string TestAssignTaskAssigneeNotBoardMember(TaskService taskSV, UserService us, BoardService bs)
        {
            string assignerJson = us.Register("assigner5@gmail.com", "Dd123456");
            Response<UserSL> assignerRes = JsonSerializer.Deserialize<Response<UserSL>>(assignerJson);
            if (assignerRes.ErrorMessage != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {assignerRes.ErrorMessage}";

            string assigneeJson = us.Register("assignee5@gmail.com", "Ee654321");
            Response<UserSL> assigneeRes = JsonSerializer.Deserialize<Response<UserSL>>(assigneeJson);
            if (assigneeRes.ErrorMessage != null)
                return $"On 'Register' function: There was a problem in the creation of a new user, with the error message: {assigneeRes.ErrorMessage}";

            string addBoardJson = bs.AddBoard(assignerRes.ReturnValue.Id, "BoardWithoutJoin");
            Response<BoardSL> boardRes = JsonSerializer.Deserialize<Response<BoardSL>>(addBoardJson);
            if (boardRes.ErrorMessage != null)
                return $"On 'AddBoard' function: There was a problem in the creation of a new board, with the error message: {boardRes.ErrorMessage}";

            string addTaskJson = taskSV.AddTask(assignerRes.ReturnValue.Id, boardRes.ReturnValue.Id, validTitle, validDesc, validDue);
            Response<TaskSL> taskRes = JsonSerializer.Deserialize<Response<TaskSL>>(addTaskJson);
            if (taskRes.ErrorMessage != null)
                return $"On 'AddTask' function: There was a problem in the creation of a new task, with the error message: {taskRes.ErrorMessage}";

            string assignResult = AssignTaskTest(taskSV, assignerRes.ReturnValue.Id, assigneeRes.ReturnValue.Id, boardRes.ReturnValue.Id, taskRes.ReturnValue.Id);
            return assignResult.Contains("Failed") ?
                "SUCCESS - AssignTaskTest correctly rejected assignee not part of the board" :
                "FAIL - AssignTaskTest unexpectedly allowed assignment to non-board member";
        }

    }
}
