using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace IntroSE.Kanban.Backend.BusinessLayer.Board
{
    internal class TaskBL
    {
        private string title;
        private string description;
        private readonly long id;
        private readonly DateOnly creationTime;
        private DateOnly dueDate;

        public TaskBL(long id, string title, string description, DateOnly dueDate)
        {
            Title = title;
            Description = description;
            this.id = id;
            creationTime = DateOnly.FromDateTime(DateTime.Now);
            DueDate = dueDate;
        }

        public string Title
        {
            get => title;

            set
            {
                if (value.Length < 1 || value.Length > 50)
                    throw new ArgumentException("Title not valid");

                title = value;
            }
        }

        public string Description {
            get => description;

            set
            {
                if (value.Length > 300)
                    throw new ArgumentException("Description not valid");
                
                description = value;
            }
        }

        public long Id { get => id; }

        public DateOnly CreationTime { get => creationTime; }

        public DateOnly DueDate { 
            get => dueDate; 
            
            set
            {
                if (value.CompareTo(DateOnly.FromDateTime(DateTime.Now)) < 0)
                    throw new ArgumentException("You cannot select a date in the past");

                dueDate = value;
            }
        }

        public void EditTask(string title, string description, DateOnly dueDate)
        {
            EditTitle(title);
            EditDescription(description);
            EditDueDate(dueDate);
        }

        public void EditTitle(string title)
        {
           Title = title;
        }

        public void EditDescription(string description)
        {
            Description = description;
        }

        public void EditDueDate(DateOnly dueDate)
        {
            DueDate = dueDate;
        }
    }
}
