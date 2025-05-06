using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using log4net;
using Microsoft.VisualBasic;

namespace IntroSE.Kanban.Backend.BusinessLayer.Board
{
    internal class TaskBL
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private string title;
        private string description;
        private readonly long id;
        private readonly DateTime creationTime;
        private DateTime dueDate;

        public TaskBL(long id, string title, string description, DateTime dueDate)
        {
            Title = title;
            Description = description;
            this.id = id;
            creationTime = DateTime.Now;
            DueDate = dueDate;
            Log.Info($"Task with title {title} id {id} created successfully.");
        }

        public string Title
        {
            get => title;

            set
            {
                if (value.Length < 1 || value.Length > 50)
                {
                    Log.Error($"Critical error: Creation/Edit of task failed, title {value} is invalid.");
                    throw new ArgumentException("Title not valid");
                }

                title = value;
                Log.Info($"Task with id {id} title changed to {title}.");
            }
        }

        public string Description {
            get => description;

            set
            {
                if (value.Length > 300)
                {
                    Log.Error($"Critical error: Creation/Edit of task failed, description {value} is invalid.");
                    throw new ArgumentException("Description not valid");
                }
                
                description = value;
                Log.Info($"Task with id {id} description changed to {description}.");
            }
        }

        public long Id { get => id; }

        public DateTime CreationTime { get => creationTime; }

        public DateTime DueDate { 
            get => dueDate; 
            
            set
            {
                if (value.CompareTo(DateTime.Now) < 0)
                {
                    Log.Error($"Critical error: Creation/Edit of task failed, due date {value} is invalid.");
                    throw new ArgumentException("You cannot select a date in the past");
                }

                dueDate = value;
                Log.Info($"Task with id {id} due date changed to {dueDate}.");
            }
        }

        public void EditTask(string title, string description, DateTime dueDate)
        {
            EditTitle(title);
            EditDescription(description);
            EditDueDate(dueDate);
            Log.Info($"Task with id {id} edited successfully.");
        }

        private void EditTitle(string title)
        {
           Title = title;
        }

        private void EditDescription(string description)
        {
            Description = description;
        }

        private void EditDueDate(DateTime dueDate)
        {
            DueDate = dueDate;
        }
    }
}
