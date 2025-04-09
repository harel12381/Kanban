using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.BusinessLayer.Board
{
    internal class TaskBL
    {
        private string _title;
        private string _description;
        private readonly long _id;
        private readonly DateOnly _creationTime;
        private DateOnly _dueDate;

        public TaskBL(string title, string description, long id, DateOnly dueDate)
        {
            _title = title;
            _description = description;
            _id = id;
            _creationTime = DateOnly.FromDateTime(DateTime.Now);
            _dueDate = dueDate;
        }

        public string Title { get { return _title; } }
        public string Description { get { return _description; } }
        public DateOnly DueDate { get { return _dueDate; } }
        public DateOnly CreationTime { get { return _creationTime; } }
        public long Id { get { return _id; } }


        public bool editTitle(string title)
        {
            if (title.Length >= 1 && title.Length <= 50)
            {
                _title = title;
                return true;
            }
            
            return false;
        }
        public bool editDescription(string description)
        {
            if (description.Length <= 300)
            {
                _description = description;
                return true;
            }

            return false;
        }

        public bool editDueDate(DateOnly dueDate)
        {
            if (dueDate.CompareTo(DateOnly.FromDateTime(DateTime.Now)) >= 1)
            {
                _dueDate = dueDate;
                return true;
            }

            return false;
        }
    }
}
