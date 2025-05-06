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
    public class TaskService
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private BoardFacade boards;

        internal TaskService(BoardFacade boards)
        {
            this.boards = boards;
            Log.Info("TaskService initizied");
        }

        public string AddTask(long userID, long boardID, string title, string descripition, DateTime dueDate)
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

        public string EditTask(long userID, long boardID, long taskID, string title, string desc, DateTime dueDate) 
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
