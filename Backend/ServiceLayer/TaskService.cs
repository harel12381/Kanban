using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using IntroSE.Kanban.Backend.BusinessLayer.Board;
using Microsoft.VisualBasic;
using IntroSE.Kanban.Backend.BusinessLayer.User;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class TaskService
    {
        private BoardFacade boards;

        internal TaskService(BoardFacade boards)
        {
            this.boards = boards;
        }

        public string AddTask(long userID, long boardID, string title, string descripition, DateOnly dueDate)
        {
            TaskSL newTask;
            try
            {
                newTask = new TaskSL(boards.AddTask(userID, boardID, title, descripition, dueDate));
            }
            catch(Exception e)
            {
                return JsonSerializer.Serialize(new Response<TaskSL>(e.Message));
            }

            return JsonSerializer.Serialize(new Response<TaskSL>(newTask));
        }

        public string DelTask(long userID,long boardID, long taskID)
        {
            try
            {
                boards.DelTask(userID, boardID, taskID);
            }
            catch (Exception e)
            {
                return JsonSerializer.Serialize(new Response<object>(e.Message));
            }

            return JsonSerializer.Serialize(new Response<object>());
        }

        public string GetTask(long userID, long boardID, long taskID)
        {
            TaskSL newTask;
            try
            {
                newTask = new TaskSL(boards.GetTask(userID, boardID, taskID));
            }
            catch (Exception e)
            {
                return JsonSerializer.Serialize(new Response<TaskSL>(e.Message));
            }

            return JsonSerializer.Serialize(new Response<TaskSL>(newTask));
        }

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

        public string ListBoardCol(long userID, int col) 
        {
            LinkedList<TaskSL> list = new LinkedList<TaskSL>();
            try
            {
                foreach (TaskBL task in boards.ListBoardCol(userID, col))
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

        public string EditTask(long userID, long boardID, long taskID, string title, string desc, DateOnly dueDate) 
        {
            TaskSL newTask;
            try
            {
                newTask = new TaskSL(boards.EditTask(userID, boardID, taskID ,dueDate, title, desc));
            }
            catch (Exception e)
            {
                return JsonSerializer.Serialize(new Response<TaskSL>(e.Message));
            }

            return JsonSerializer.Serialize(new Response<TaskSL>(newTask));
        }
    }
}
