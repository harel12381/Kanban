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
        public long Id
        {
            get;
            set;
        }

        private string _title;
        public string Title
        {
            get => _title;
            set
            {
                _title = value;
            }
        }

        private DateTime _creationTime;
        public DateTime CreationTime
        {
            get => _creationTime;
            set
            {
                _creationTime = value;
            }
        }

        private DateTime _dueDate;
        public DateTime DueDate
        {
            get => _dueDate;
            set
            {
                _dueDate = value;
            }
        }

        public long Assignee
        {
            get; set;
        }

        /// <summary>
        /// Default constructor.
        /// </summary>
        public TaskModel() { }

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
            Assignee = task.AssigneeId; 
        }
    }
}