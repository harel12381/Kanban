using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using Frontend.Controllers;
using Frontend.Model;
using Frontend.Models;

namespace Frontend.ViewModel
{
    public class BoardListVM : INotifyPropertyChanged
    {
        private readonly BoardController service = new();
        private readonly string currentUser;

        public ObservableCollection<BoardListModel> Boards { get; } = new();
        public ICommand OpenCreateDialogCommand { get; }
        public ICommand CancelCreateCommand { get; }
        public ICommand ConfirmCreateCommand { get; }
        public ICommand DeleteBoardCommand { get; }

        public string GreetingMessage { get; }
        public bool IsDialogOpen { get; private set; }
        public string NewBoardName { get; set; } = string.Empty;
        public string ErrorMessage { get; private set; } = string.Empty;
        public bool IsCreateEnabled => !string.IsNullOrWhiteSpace(NewBoardName);

        public BoardListVM(string userEmail)
        {
            currentUser = userEmail;
            GreetingMessage = $"Hello {GetDomain(userEmail)}";

            OpenCreateDialogCommand = new RelayCommand(_ => OpenDialog());
            CancelCreateCommand = new RelayCommand(_ => CloseDialog());
            ConfirmCreateCommand = new RelayCommand(_ => ConfirmCreate());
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
            var list = service.GetBoards(currentUser);
            Boards.Clear();
            foreach (var b in list)
                Boards.Add(b);
        }

        private void OpenDialog()
        {
            NewBoardName = string.Empty;
            ErrorMessage = string.Empty;
            SetDialog(true);
        }

        private void CloseDialog()
        {
            ErrorMessage = string.Empty;
            SetDialog(false);
        }

        private void SetDialog(bool isOpen)
        {
            IsDialogOpen = isOpen;
            OnPropertyChanged(nameof(IsDialogOpen));
            OnPropertyChanged(nameof(IsCreateEnabled));
            OnPropertyChanged(nameof(NewBoardName));
        }

        private void ConfirmCreate()
        {
            if (string.IsNullOrWhiteSpace(NewBoardName))
            {
                ErrorMessage = "Board name is required.";
                OnPropertyChanged(nameof(ErrorMessage));
                return;
            }

            try
            {
                var board = service.CreateBoard(currentUser, NewBoardName);
                Boards.Add(board);
                CloseDialog();
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error creating board: " + ex.Message;
                OnPropertyChanged(nameof(ErrorMessage));
            }
        }

        private void DeleteBoard(BoardListModel board)
        {
            if (board == null) return;
            service.DeleteBoard(currentUser, board.Id);
            Boards.Remove(board);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        class RelayCommand : ICommand
        {
            private readonly Action<object?> _execute;
            private readonly Func<object?, bool>? _canExecute;
            public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
                => (_execute, _canExecute) = (execute, canExecute);
            public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
            public void Execute(object? parameter) => _execute(parameter);
            public event EventHandler? CanExecuteChanged
            {
                add => CommandManager.RequerySuggested += value;
                remove => CommandManager.RequerySuggested -= value;
            }
        }
    }
}