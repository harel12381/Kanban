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

        public string Title { get => _title;
            set { if (value.Length >= 1 && value.Length <= 50) { throw new ArgumentException("not valid"); } _title = value; }
        }
        public TaskBL(string title, string description, long id, DateOnly dueDate)
        {
            _title = title;
            _description = description;
            _id = id;
            _creationTime = DateOnly.FromDateTime(DateTime.Now);
            _dueDate = dueDate;
        }

        public string Description { get { return _description; } }
        public DateOnly DueDate { get { return _dueDate; } }
        public DateOnly CreationTime { get { return _creationTime; } }
        public long Id { get { return _id; } }


        public void editTitle(string title)
        {
           Title = title;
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
