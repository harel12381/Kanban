using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using IntroSE.Kanban.Backend.BusinessLayer.Board;
using Microsoft.VisualBasic;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class TaskService
    {
        private BoardFacade boards;

        internal TaskService(BoardFacade boards)
        {
            this.boards = boards;
        }

        public string AddTask(long boardID,string title, string descripition, DateOnly dueDate)
        {
            return JsonSerializer.Serialize(new Response<TaskSL>());
        }

        public string DelTask(long boardID, long taskID)
        {
            return JsonSerializer.Serialize(new Response<object>());
        }
        public string GetTask(long boardID, long taskID)
        {
            return JsonSerializer.Serialize(new Response<TaskSL>());
        }

        public string ProgressTask(long boardID,long taskID)
        {
            return JsonSerializer.Serialize(new Response<object>());
        }

        public string GetAllInProgress(long userID) 
        {
            return JsonSerializer.Serialize(new Response<LinkedList<TaskSL>>());
        }

        public string EditTask(long boardID, long taskID, string title, string desc, DateOnly dueDate) 
        {
            return JsonSerializer.Serialize(new Response<TaskSL>());
        }
    }
}
