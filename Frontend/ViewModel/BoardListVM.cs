using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Xml.Linq;
using Frontend.Controllers;
using Frontend.Model;
using Frontend.Models;

namespace Frontend.ViewModel
{
    public class BoardListVM : INotifyPropertyChanged
    {
        private readonly BoardController _controller = new();
        private readonly string _currentUser;

        public ObservableCollection<BoardListModel> Boards { get; } = new();
        public ICommand CreateBoardCommand { get; }
        public ICommand DeleteBoardCommand { get; }
        public string GreetingMessage { get; }

        public BoardListVM(string userEmail)
        {
            _currentUser = userEmail;
            GreetingMessage = $"Hello {GetDomain(userEmail)}";

            CreateBoardCommand = new AsyncCommand(_ => CreateBoardAsync());
            DeleteBoardCommand = new AsyncCommand(param => DeleteBoardAsync(param as BoardListModel));

            _ = LoadBoardsAsync();
        }

        private string GetDomain(string email)
        {
            int at = email.IndexOf('@');
            return at >= 0 ? email[(at + 1)..] : "User";
        }

        private async Task LoadBoardsAsync()
        {
            var list = await _controller.GetBoardsAsync(_currentUser);
            Boards.Clear();
            foreach (var b in list)
                Boards.Add(b);
        }

        private async Task CreateBoardAsync()
        {
            // TODO: replace fixed name with dialog input
            var newBoard = await _controller.CreateBoardAsync(_currentUser, "New Board");
            Boards.Add(newBoard);
        }

        private async Task DeleteBoardAsync(BoardListModel? board)
        {
            if (board == null) return;
            await _controller.DeleteBoardAsync(_currentUser, board.Id);
            Boards.Remove(board);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private class AsyncCommand : ICommand
        {
            private readonly Func<object?, Task> _execute;
            private readonly Func<object?, bool>? _canExecute;

            public AsyncCommand(Func<object?, Task> execute, Func<object?, bool>? canExecute = null)
            {
                _execute = execute;
                _canExecute = canExecute;
            }

            public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
            public async void Execute(object? parameter) => await _execute(parameter);
            public event EventHandler? CanExecuteChanged
            {
                add => CommandManager.RequerySuggested += value;
                remove => CommandManager.RequerySuggested -= value;
            }
        }
    }
}