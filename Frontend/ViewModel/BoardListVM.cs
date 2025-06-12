using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Frontend.Controllers;
using Frontend.Model;
using Frontend.Models;

namespace Frontend.ViewModel
{
    class BoardListVM : Notifiable
    {
        private readonly BoardController controller = new BoardController();
        private readonly string currentUser;

        private ObservableCollection<BoardListModel> boards = new ObservableCollection<BoardListModel>();
        private string greetingMessage;
        private bool isDialogOpen;
        private string newBoardName = string.Empty;
        private string errorMessage = string.Empty;

        public ObservableCollection<BoardListModel> Boards
        {
            get => boards;
            set
            {
                boards = value;
                RaisePropertyChanged(nameof(Boards));
            }
        }

        public string GreetingMessage
        {
            get => greetingMessage;
            set
            {
                greetingMessage = value;
                RaisePropertyChanged(nameof(GreetingMessage));
            }
        }

        public bool IsDialogOpen
        {
            get => isDialogOpen;
            set
            {
                isDialogOpen = value;
                RaisePropertyChanged(nameof(IsDialogOpen));
            }
        }

        public string NewBoardName
        {
            get => newBoardName;
            set
            {
                newBoardName = value;
                RaisePropertyChanged(nameof(NewBoardName));
                RaisePropertyChanged(nameof(IsCreateEnabled));
            }
        }

        public string ErrorMessage
        {
            get => errorMessage;
            set
            {
                errorMessage = value;
                RaisePropertyChanged(nameof(ErrorMessage));
            }
        }

        public bool IsCreateEnabled => !string.IsNullOrWhiteSpace(NewBoardName);

        public ICommand OpenCreateDialogCommand { get; }
        public ICommand CancelCreateCommand { get; }
        public ICommand ConfirmCreateCommand { get; }
        public ICommand DeleteBoardCommand { get; }

        public BoardListVM(string userEmail)
        {
            currentUser = userEmail;
            GreetingMessage = $"Hello {GetDomain(userEmail)}";

            OpenCreateDialogCommand = new RelayCommand(_ => OpenDialog());
            CancelCreateCommand = new RelayCommand(_ => CloseDialog());
            ConfirmCreateCommand = new RelayCommand(_ => ConfirmCreate(), _ => IsCreateEnabled);
            DeleteBoardCommand = new RelayCommand(param => DeleteBoard(param as BoardListModel));

            LoadBoards();
        }

        private string GetDomain(string email)
        {
            var at = email.IndexOf('@');
            return at >= 0 ? email[(at + 1)..] : "User";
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

    /// <summary>
    /// Basic ICommand implementation to relay actions.
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> execute;
        private readonly Func<object?, bool>? canExecute;

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            execute = execute ?? throw new ArgumentNullException(nameof(execute));
            canExecute = canExecute;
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