using Frontend.Controllers;
using IntroSE.Kanban.Backend.ServiceLayer;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Frontend.Model
{
    /// <summary>
    /// Represents a single task for display in the UI.
    /// It includes the task's details, except for its description.
    /// Implements INotifyPropertyChanged to support data binding.
    /// </summary>
    public class TaskModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        private DateTime _creationTime;
        public DateTime CreationTime { get => _creationTime; set { _creationTime = value; CreationTimePreview = "Creation Time: " + _creationTime.ToString("dd/MM/yyyy"); } }
        private DateTime _dueDate;
        public DateTime DueDate { get => _dueDate; set { _dueDate = value; DueDatePreview = "Due Date: "+_dueDate.ToString("dd/MM/yyyy"); } }

        private string _assignee;
        public string Assignee { get => _assignee; set { _assignee = value; AssingeePreview = "Assignee: " + value; } }

        public string AssingeePreview { get; set; }
        public string DueDatePreview { get; set; }
        public string CreationTimePreview { get; set; }


        /// <summary>
        /// Constructs a TaskModel from a backend service object.
        /// </summary>
        /// <param name="task">The backend task object.</param>
        public TaskModel(TaskSL task)
        {
            Id = task.Id;
            Title = task.Title;
            CreationTime = task.CreationTime;
            DueDate = task.DueDate;
            Assignee = (task.AssigneeId == -1) ? "Unassigned" : GetUserName(ControllerFactory.Instance.userController.GetUserEmail(task.AssigneeId));
        }

        private string GetUserName(string email)
        {
            var at = email.IndexOf('@');
            return at >= 0 ? email[..at] : email;
        }

    }
}