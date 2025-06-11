using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Frontend.Controllers;
using Frontend.Models;

namespace Frontend.ViewModel
{
    public class BoardListVM : INotifyPropertyChanged
    {
        private readonly BoardController _controller = new();
        public ObservableCollection<BoardListModel> Boards { get; } = new();
        public ICommand CreateBoardCommand { get; }
        public ICommand DeleteBoardCommand { get; }
        public string GreetingMessage { get; }

        public BoardListVM(string userEmail)
        {
            GreetingMessage = $"Hello {GetDomain(userEmail)}";
            CreateBoardCommand = new DelegateCommand(async _ => await CreateBoardAsync());
            DeleteBoardCommand = new DelegateCommand(async param => await DeleteBoardAsync(param as BoardListModel));
            _ = LoadBoardsAsync();
        }

        private string GetDomain(string email)
        {
            var at = email.IndexOf('@');
            return at >= 0 ? email[(at + 1)..] : "User";
        }

        private async Task LoadBoardsAsync()
        {
            var list = await _controller.GetBoardsAsync();
            foreach (var b in list)
                Boards.Add(b);
        }

        private async Task CreateBoardAsync()
        {
            var board = await _controller.CreateBoardAsync("New Board", "owner@domain.com");
            Boards.Add(board);
        }

        private async Task DeleteBoardAsync(BoardListModel board)
        {
            if (board == null) return;
            await _controller.DeleteBoardAsync(board.Id);
            Boards.Remove(board);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    // Simple ICommand
    internal class DelegateCommand : ICommand
    {
        private readonly Func<object?, Task> _execute;
        private readonly Func<object?, bool>? _canExecute;

        public DelegateCommand(Func<object?, Task> execute, Func<object?, bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) =>
            _canExecute?.Invoke(parameter) ?? true;

        public async void Execute(object? parameter) =>
            await _execute(parameter);

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}