using Frontend.Controllers;
using IntroSE.Kanban.Backend.ServiceLayer;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Frontend.Model
{
    /// <summary>
    /// Represents a single board in the UI list. It includes properties for data binding.
    /// Implements INotifyPropertyChanged to allow the UI to update automatically.
    /// </summary>
    public class BoardModel
    {
        public long Id { get; set; }
        public long OwnerId { get; set; }
        public string Name { get; set; }
        public string Owner { get; set; }
        public bool IsOwner { get; set; }

        public ObservableCollection<string> Members { get; set; } = new ObservableCollection<string>();
        public ObservableCollection<TaskModel> Backlog { get; set; }
        public ObservableCollection<TaskModel> InProgress { get; set; }
        public ObservableCollection<TaskModel> Done { get; set; }

        /// <summary>
        /// Constructs a BoardListModel from a backend service object.
        /// </summary>
        /// <param name="boardSL">The backend board object.</param>
        /// <param name="currentUserId">The ID of the currently logged-in user.</param>
        public BoardModel(BoardSL board, long currentUserId)
        {
            Id = board.Id; 
            OwnerId = board.OwnerId;
            Name = board.Name;
            IsOwner = OwnerId == currentUserId;
            Backlog = new ObservableCollection<TaskModel>(ControllerFactory.Instance.taskController.GetTasks(currentUserId,Id,0));
            InProgress = new ObservableCollection<TaskModel>(ControllerFactory.Instance.taskController.GetTasks(currentUserId,Id,1));
            Done = new ObservableCollection<TaskModel>(ControllerFactory.Instance.taskController.GetTasks(currentUserId,Id,2));
            foreach (long id in board.Members)
            {
                Members.Add(GetUserName(ControllerFactory.Instance.userController.GetUserEmail(id)));
            }
            
            Owner = IsOwner ? "Owner: you" : $"Owner: {GetUserName(ControllerFactory.Instance.userController.GetUserEmail(OwnerId))}";

        }

        private string GetUserName(string email)
        {
            var at = email.IndexOf('@');
            return at >= 0 ? email[..at] : email;
        }

    }
}
