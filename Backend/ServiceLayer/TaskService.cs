using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Board;
using IntroSE.Kanban.Backend.BusinessLayer.Task;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    internal class TaskService
    {
        private BoardFacade boards;

        public TaskService(BoardFacade boards)
        {
            this.boards = boards;
        }

        public Response<TaskSL> addTask(long boardID, DateOnly dueDate, string title, string descripition)
        {
            return null;
        }

        public Response<TaskSL> editTitle(long taskID, string title)
        {
            return null;
        }

        public Response<TaskSL> editDescripition(long taskID, string descripition)
        {
            return null;
        }

        public Response<TaskSL> editDueDate(long taskID, DateOnly dueDate)
        {
            return null;
        }

        public Response<Boolean> removeTask(long taskID)
        {
            return null;
        }

        public Response<TaskSL> changeStatus(long taskID, int currentStatus, int destinaitionStatus)
        {
            return null;
        }

        public LinkedList<TaskSL> listCol(int col, LinkedList<long> boardID)
        {
            return null;
        }
    }
}
