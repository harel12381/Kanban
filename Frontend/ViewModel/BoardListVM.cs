using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Frontend.Controllers;
using Frontend.Model;

namespace Frontend.ViewModel
{
    /// <summary>
    /// ViewModel for the BoardList view. Handles the UI logic and data binding for the board list.
    /// </summary>
    class BoardListVM : Notifiable
    {
        private readonly BoardController _controller = ControllerFactory.Instance.boardController;
        private readonly UserController _userController = ControllerFactory.Instance.userController;
        private readonly UserModel _currentUser;
        public UserModel CurrentUser { get { return _currentUser; } }

        private ObservableCollection<BoardModel> _boards = new();
        public ObservableCollection<BoardModel> Boards
        {
            get => _boards;
            set { _boards = value; RaisePropertyChanged(nameof(Boards)); }
        }

        private string _greetingMessage;
        public string GreetingMessage
        {
            get => _greetingMessage;
            set { _greetingMessage = value; RaisePropertyChanged(nameof(GreetingMessage)); }
        }

        private bool _isDialogOpen = false;
        public bool IsDialogOpen
        {
            get => _isDialogOpen;
            set { _isDialogOpen = value; RaisePropertyChanged(nameof(IsDialogOpen)); }
        }

        private string _newBoardName = string.Empty;
        public string NewBoardName
        {
            get => _newBoardName;
            set { _newBoardName = value; RaisePropertyChanged(nameof(NewBoardName)); RaisePropertyChanged(nameof(IsCreateEnabled)); }
        }

        private string _errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; RaisePropertyChanged(nameof(ErrorMessage)); }
        }

        public bool IsCreateEnabled => !string.IsNullOrWhiteSpace(NewBoardName);

        public ICommand OpenCreateDialogCommand { get; }
        public ICommand CancelCreateCommand { get; }
        public ICommand ConfirmCreateCommand { get; }
        public ICommand DeleteBoardCommand { get; }

        public BoardListVM(UserModel user)
        {
            _currentUser = user;
            GreetingMessage = $"Hello {GetUserName(user.Email)}";

            OpenCreateDialogCommand = new RelayCommand(_ => OpenDialog());
            CancelCreateCommand = new RelayCommand(_ => CloseDialog());
            ConfirmCreateCommand = new RelayCommand(_ => ConfirmCreate(), _ => IsCreateEnabled);
            DeleteBoardCommand = new RelayCommand(param => DeleteBoard(param as BoardModel));

            LoadBoards();
        }

        private string GetUserName(string email)
        {
            var at = email.IndexOf('@');
            return at >= 0 ? email[..at] : email;
        }

        /// <summary>
        /// Loads the user's boards from the backend.
        /// </summary>
        private void LoadBoards()
        {
            try
            {
                var list = _controller.GetBoards(_currentUser.id);
                Boards = new ObservableCollection<BoardModel>(list);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load boards: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// logs out the current user.
        public void Logout()
        {
            _userController.Logout(_currentUser.Email);
        }

        private void OpenDialog()
        {
            NewBoardName = string.Empty;
            ErrorMessage = string.Empty;
            IsDialogOpen = true;
        }

        private void CloseDialog()
        {
            ErrorMessage = string.Empty;
            IsDialogOpen = false;
        }

        /// <summary>
        /// Handles the logic to confirm and create a new board.
        /// </summary>
        private void ConfirmCreate()
        {
            if (string.IsNullOrWhiteSpace(NewBoardName))
            {
                ErrorMessage = "Board name is required.";
                return;
            }

            try
            {
                var board = _controller.CreateBoard(_currentUser, NewBoardName);
                Boards.Add(board);
                CloseDialog();
            }
            catch (Exception ex)
            {
                ErrorMessage =  ex.Message;
            }
        }

        /// <summary>
        /// Handles the logic to delete a selected board.
        /// </summary>
        private void DeleteBoard(BoardModel board)
        {
            if (board == null) return;

            if (!board.IsOwner)
            {
                MessageBox.Show("You can only delete boards that you own.", "Permission Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var result = MessageBox.Show($"Are you sure you want to delete the board '{board.Name}'?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    _controller.DeleteBoard(_currentUser, board.Id);
                    Boards.Remove(board);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete board: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Func<object, bool> _canExecute;

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        public void Execute(object parameter)
        {
            _execute(parameter);
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}
