using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Cross_Cutting;

namespace IntroSE.Kanban.Backend.BusinessLayer.Task
{
    internal class TaskFasade
    {
        private Dictionary<long, LinkedList<TaskBL>> _backlog;
        private Dictionary<long, LinkedList<TaskBL>> _inProgres;
        private Dictionary<long, LinkedList<TaskBL>> _done;
        private Dictionary<long, long[]> _tasksByID; 
        private AuthFacade authFacade;
        private long _nextID;
        
        public TaskFasade(AuthFacade AuthFacade)
        {
            _backlog = new Dictionary<long, LinkedList<TaskBL>>();
            _inProgres = new Dictionary<long, LinkedList<TaskBL>>();
            _done = new Dictionary<long, LinkedList<TaskBL>>();
            _tasksByID = new Dictionary<long, long[]>();
            authFacade = AuthFacade;
            _nextID = 0;
        }

        public TaskBL addTask(long boardID, DateOnly duoDate, string title, string description)
        {
            TaskBL newTask = new TaskBL(title, description, _nextID, duoDate);
            _backlog[boardID].AddLast(newTask);

            _nextID++;

            return newTask;
        }

        public TaskBL editTitle(long taskID, string title)
        {
            return null;
        }
        
        public TaskBL editDescription(long taskID, string description)
        {
            return null;
        }

        public TaskBL editDuoDate(long taskID, DateOnly duoDate)
        {
            return null;
        }

        public bool removeTask(long taskID, DateOnly duoDate)
        {
            return false;
        }

        public LinkedList<TaskBL> listCol(int col, LinkedList<long> bIDs)
        {
            return null;
        }
    }
}
