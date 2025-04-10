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
        public static string AddTask(TaskService taskSV, long boardID, long taskID, DateOnly dueDate, string title, string description)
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
        /// Deletes a task from the specified board.
        /// </summary>
        /// <param name="taskSV">The TaskService instance.</param>
        /// <param name="boardID">The ID of the board from which the task will be deleted.</param>
        /// <param name="taskID">The ID of the task to be deleted.</param>
        /// <returns>A string indicating whether the task was deleted successfully.</returns>
        public static string DelTask(TaskService taskSV, long boardID, long taskID)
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
        /// Moves a task to the next column (progresses it) in the specified board.
        /// </summary>
        /// <param name="taskSV">The TaskService instance.</param>
        /// <param name="boardID">The ID of the board.</param>
        /// <param name="taskID">The ID of the task to be progressed.</param>
        /// <returns>A string indicating whether the task was progressed successfully.</returns>
        public static string ProgressTask(TaskService taskSV, long boardID, long taskID)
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
        /// Edits the properties of an existing task in the specified board.
        /// </summary>
        /// <param name="taskSV">The TaskService instance.</param>
        /// <param name="boardID">The ID of the board that contains the task.</param>
        /// <param name="taskID">The ID of the task to be edited.</param>
        /// <param name="dueDate">The new due date for the task.</param>
        /// <param name="title">The new title for the task.</param>
        /// <param name="description">The new description for the task.</param>
        /// <returns>A string indicating whether the task was edited successfully.</returns>
        public static string EditTask(TaskService taskSV, long boardID, long taskID, DateOnly dueDate, string title, string description)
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
    }
}
