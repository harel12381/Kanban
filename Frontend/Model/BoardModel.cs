using Frontend.Controllers;
using IntroSE.Kanban.Backend.ServiceLayer;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Frontend.Models
{
    /// <summary>
    /// Represents a single board in the UI list. It includes properties for data binding.
    /// Implements INotifyPropertyChanged to allow the UI to update automatically.
    /// </summary>
    public class BoardModel : INotifyPropertyChanged
    {
        private int _id;
        public int Id { get => _id; set { _id = value; RaisePropertyChanged(); } }

        private long _ownerId;
        public long OwnerId { get => _ownerId; set { _ownerId = value; RaisePropertyChanged(); } }

        private string _name = string.Empty;
        public string Name { get => _name; set { _name = value; RaisePropertyChanged(); } }

        private string _owner = string.Empty;
        public string Owner { get => _owner; set { _owner = value; RaisePropertyChanged(); } }

        private bool _isOwner;
        public bool IsOwner { get => _isOwner; set { _isOwner = value; RaisePropertyChanged(); } }

        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Default constructor.
        /// </summary>
        public BoardModel() { }

        /// <summary>
        /// Constructs a BoardListModel from a backend service object.
        /// </summary>
        /// <param name="boardSL">The backend board object.</param>
        /// <param name="currentUserId">The ID of the currently logged-in user.</param>
        public BoardModel(BoardSL board, long currentUserId)
        {
            Id = (int)board.Id; 
            OwnerId = board.OwnerId;
            Name = board.Name;
            IsOwner = OwnerId == currentUserId;

            Owner = IsOwner ? "Owner: you" : $"Owner: {GetUserName(ControllerFactory.Instance.userController.GetUserEmail(OwnerId))}";

        }

        private string GetUserName(string email)
        {
            var at = email.IndexOf('@');
            return at >= 0 ? email[..at] : email;
        }

        protected void RaisePropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
