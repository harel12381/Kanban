using IntroSE.Kanban.Backend.ServiceLayer;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Frontend.Models
{
    /// <summary>
    /// Represents a single board in the UI list. It includes properties for data binding.
    /// Implements INotifyPropertyChanged to allow the UI to update automatically.
    /// </summary>
    public class BoardListModel : INotifyPropertyChanged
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
        public BoardListModel() { }

        /// <summary>
        /// Constructs a BoardListModel from a backend service object.
        /// </summary>
        /// <param name="boardSL">The backend board object.</param>
        /// <param name="currentUserId">The ID of the currently logged-in user.</param>
        public BoardListModel(BoardSL board, long currentUserId)
        {
            Id = (int)board.Id; // Cast from long, assumes IDs are within int range.
            OwnerId = board.OwnerId;
            Name = board.Name;

            // Display owner ID since email is not available from the service.
            Owner = $"Owner ID: {board.OwnerId}";

            // Set the IsOwner flag for UI logic (e.g., enabling the delete button).
            IsOwner = OwnerId == currentUserId;
        }

        protected void RaisePropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
