using System.Collections.ObjectModel;
using System.Windows.Input;
using Frontend.Controllers;
using Frontend.Model;
using Frontend.Models;

namespace Frontend.ViewModel
{
    class BoardListVM : Notifiable
    {
        private readonly BoardController controller = new BoardController();
        private readonly UserModel currentUser;

        private ObservableCollection<BoardListModel> boards = new();
        public ObservableCollection<BoardListModel> Boards
        {
            get => boards;
            set { boards = value; RaisePropertyChanged(nameof(Boards)); }
        }

        private string greetingMessage;
        public string GreetingMessage
        {
            get => greetingMessage;
            set { greetingMessage = value; RaisePropertyChanged(nameof(GreetingMessage)); }
        }

        private bool isDialogOpen = false;
        public bool IsDialogOpen
        {
            get => isDialogOpen;
            set { isDialogOpen = value; RaisePropertyChanged(nameof(IsDialogOpen)); }
        }

        private string newBoardName = string.Empty;
        public string NewBoardName
        {
            get => newBoardName;
            set { newBoardName = value; RaisePropertyChanged(nameof(NewBoardName)); RaisePropertyChanged(nameof(IsCreateEnabled)); }
        }

        private string errorMessage = string.Empty;
        public string ErrorMessage
        {
            get => errorMessage;
            set { errorMessage = value; RaisePropertyChanged(nameof(ErrorMessage)); }
        }

        public bool IsCreateEnabled => !string.IsNullOrWhiteSpace(NewBoardName);

        public ICommand OpenCreateDialogCommand { get; }
        public ICommand CancelCreateCommand { get; }
        public ICommand ConfirmCreateCommand { get; }
        public ICommand DeleteBoardCommand { get; }

        public BoardListVM(UserModel user)
        {
            currentUser = user;
            GreetingMessage = $"Hello {GetUserName(user.Email)}";

            OpenCreateDialogCommand = new RelayCommand(_ => OpenDialog());
            CancelCreateCommand = new RelayCommand(_ => CloseDialog());
            ConfirmCreateCommand = new RelayCommand(_ => ConfirmCreate(), _ => IsCreateEnabled);
            DeleteBoardCommand = new RelayCommand(param => DeleteBoard(param as BoardListModel));

            LoadBoards();
        }

        private string GetUserName(string email)
        {
            var at = email.IndexOf('@');
            return at >= 0 ? email[..at] : email;
        }

        private void LoadBoards()
        {
            var list = controller.GetBoards(currentUser);
            Boards = new ObservableCollection<BoardListModel>(list);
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

        private void ConfirmCreate()
        {
            if (string.IsNullOrWhiteSpace(NewBoardName))
            {
                ErrorMessage = "Board name is required.";
                return;
            }

            try
            {
                var board = controller.CreateBoard(currentUser, NewBoardName);
                Boards.Add(board);
                CloseDialog();
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error creating board: " + ex.Message;
            }
        }

        private void DeleteBoard(BoardListModel board)
        {
            if (board == null) return;
            controller.DeleteBoard(currentUser, board.Id);
            Boards.Remove(board);
        }
    }

    // Simple ICommand helper
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> execute;
        private readonly Func<object?, bool>? canExecute;

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            this.execute = execute ?? throw new ArgumentNullException(nameof(execute));
            this.canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => canExecute?.Invoke(parameter) ?? true;
        public void Execute(object? parameter) => execute(parameter);
        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}
