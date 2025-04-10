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
        /// <param name="taskID">The ID of the task.</param>
        /// <param name="dueDate">The due date of the task.</param>
        /// <param name="title">The title of the task.</param>
        /// <param name="description">The description of the task.</param>
        /// <returns>A string indicating whether the task was added successfully.</returns>
        private static string AddTaskTest(TaskService taskSV, long boardID, long taskID, DateOnly dueDate, string title, string description)
        {
            string jsonRes = taskSV.AddTask(boardID, title, description, dueDate);
            Response<TaskSL> res = JsonSerializer.Deserialize<Response<TaskSL>>(jsonRes);

            if (res.errorMsg != null)
            {
                return $"AddTask for baordID: {boardID} and title: {title} Failed with the return value {res.returnVal}";
            }
            else
            {
                return $"AddTask for baordID: {boardID} and title: {title} Succeeded with the return value {res.returnVal}";
            }
        }

        /// <summary>
        /// Tests deletig a task from the specified board.
        /// </summary>
        /// <param name="taskSV">The TaskService instance.</param>
        /// <param name="boardID">The ID of the board from which the task will be deleted.</param>
        /// <param name="taskID">The ID of the task to be deleted.</param>
        /// <returns>A string indicating whether the task was deleted successfully.</returns>
        private static string DelTaskTest(TaskService taskSV, long boardID, long taskID)
        {
            string jsonRes = taskSV.DelTask(boardID, taskID);
            Response<TaskSL> res = JsonSerializer.Deserialize<Response<TaskSL>>(jsonRes);

            if (res.errorMsg != null)
            {
                return $"DelTask for boardID: {boardID} and taskID: {taskID} Failed with the return value {res.returnVal}";
            }
            else
            {
                return $"DelTask for boardID: {boardID} and taskID: {taskID} Succeeded with the return value {res.returnVal}";
            }
        }

        /// <summary>
        /// Test moving a task to the next column (progresses it) in the specified board.
        /// </summary>
        /// <param name="taskSV">The TaskService instance.</param>
        /// <param name="boardID">The ID of the board.</param>
        /// <param name="taskID">The ID of the task to be progressed.</param>
        /// <returns>A string indicating whether the task was progressed successfully.</returns>
        private static string ProgressTaskTest(TaskService taskSV, long boardID, long taskID)
        {
            string jsonRes = taskSV.ProgressTask(boardID, taskID);
            Response<object> res = JsonSerializer.Deserialize<Response<object>>(jsonRes);

            if (res.errorMsg != null)
            {
                return $"ProgressTask for boardID: {boardID} and taskID: {taskID} Failed with the return value {res.returnVal}";
            }
            else
            {
                return $"ProgressTask for boardID: {boardID} and taskID: {taskID} Succeeded with the return value {res.returnVal}";
            }
        }

        /// <summary>
        /// Tests editing the properties of an existing task in the specified board.
        /// </summary>
        /// <param name="taskSV">The TaskService instance.</param>
        /// <param name="boardID">The ID of the board that contains the task.</param>
        /// <param name="taskID">The ID of the task to be edited.</param>
        /// <param name="dueDate">The new due date for the task.</param>
        /// <param name="title">The new title for the task.</param>
        /// <param name="description">The new description for the task.</param>
        /// <returns>A string indicating whether the task was edited successfully.</returns>
        private static string EditTaskTest(TaskService taskSV, long boardID, long taskID, DateOnly dueDate, string title, string description)
        {
            string jsonRes = taskSV.EditTask(boardID, taskID, title, description, dueDate);
            Response<TaskSL> res = JsonSerializer.Deserialize<Response<TaskSL>>(jsonRes);

            if (res.errorMsg != null)
            {
                return $"EditTask for boardID: {boardID}, taskID: {taskID} Failed with the return value {res.returnVal}";
            }
            else
            {
                return $"EditTask for boardID: {boardID}, taskID: {taskID} Succeeded with the return value {res.returnVal}";
            }
        }


        /// <summary>
        /// Test getting a task from a specific board. 
        /// </summary>
        /// <param name="taskSV">The TaskService instance</param>
        /// <param name="boardID">The ID of the board that contains the task</param>
        /// <param name="taskID">The ID of the task</param>
        /// <returns>A string indicating whether the task was returned successfully</returns>
        private string GetTaskTest(TaskService taskSV,long boardID, long taskID)
        {
            string jsonRes = taskSV.GetTask(boardID, taskID);
            Response<TaskSL> res = JsonSerializer.Deserialize<Response<TaskSL>>(jsonRes);

            if (res.errorMsg != null)
            {
                return $"GetTask for boardID: {boardID}, taskID: {taskID} Failed with the return value {res.returnVal}";
            }
            else
            {
                return $"GetTask for boardID: {boardID}, taskID: {taskID} Succeeded with the return value {res.returnVal}";
            }
        }

        /// <summary>
        /// Test getting all the In progress tasks of a specific user. 
        /// </summary>
        /// <param name="taskSV">The TaskService instance</param>
        /// <param name="userID">The ID of the user</param>
        /// <returns>A string indicating whether the task list was returned successfully</returns>
        public string GetAllInProgressTest(TaskService taskSV, long userID) 
        {
            string jsonRes = taskSV.GetAllInProgress(userID);
            Response<LinkedList<TaskSL>> res = JsonSerializer.Deserialize<Response<LinkedList<TaskSL>>>(jsonRes);
            if (res.errorMsg != null)
            {
                return $"GetAllInProgress for userID: {userID} Failed with the return value {res.returnVal}";
            }
            else
            {
                return $"GetAllInProgress for userID: {userID} Succeeded with the return value {res.returnVal}";
            }

        }

        static string validTitle = "Im A title";
        static string validTitle2 = "Im A new title";
        static string invalidTitle = new string('A',51);
        static string invalidTitle2 = "";
        static string validDesc = "Im A description";
        static string validDesc2 = "Im A description2";
        static string invalidDesc = new string('B', 301);
        static DateOnly validDue = new DateOnly(2029, 1, 1);
        static DateOnly validDue2 = new DateOnly(2028, 1, 1);
        static DateOnly invalidDue = new DateOnly(2020, 1, 1);

        
        
        public static string TestEditingDoneTask(TaskService taskSV,UserService us,BoardService bs)
        {
            try
            {
                //this will throw an exception because it is not yet implemented.
                UserSL u = JsonSerializer.Deserialize<Response<UserSL>>(us.Register("me@me.com", "ImApassword123")).returnVal;
                BoardSL b = JsonSerializer.Deserialize<Response<BoardSL>>(bs.AddBoard(u.Id, "BoardName")).returnVal;
                TaskSL t = JsonSerializer.Deserialize<Response<TaskSL>>(taskSV.AddTask(b.Id, validTitle, validDesc, validDue)).returnVal;
                taskSV.ProgressTask(b.Id, t.Id);
                taskSV.ProgressTask(b.Id, t.Id);
                return EditTaskTest(taskSV, b.Id, t.Id, validDue2, validTitle2, validDesc2);
            }
            catch (Exception ex)
            {
                //making up ID values cause the above will throw exception
                return EditTaskTest(taskSV, 213, 12, validDue2, validTitle2, validDesc2);
            }

        }

        public static string TestEditingTaskSuccessfull(TaskService taskSV, UserService us, BoardService bs)
        {
            try
            {
                //this will throw an exception because it is not yet implemented.
                UserSL u = JsonSerializer.Deserialize<Response<UserSL>>(us.Register("me@me.com", "ImApassword123")).returnVal;
                BoardSL b = JsonSerializer.Deserialize<Response<BoardSL>>(bs.AddBoard(u.Id, "BoardName")).returnVal;
                TaskSL t = JsonSerializer.Deserialize<Response<TaskSL>>(taskSV.AddTask(b.Id, validTitle, validDesc, validDue)).returnVal;
                return EditTaskTest(taskSV, b.Id, t.Id, validDue2, validTitle2, validDesc2);
            }
            catch (Exception ex)
            {
                //making up ID values cause the above will throw exception
                return EditTaskTest(taskSV, 213, 12, validDue2, validTitle2, validDesc2);
            }

        }
    }
}
