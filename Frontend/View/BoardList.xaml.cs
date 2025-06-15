using Frontend.Model;
using Frontend.ViewModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Frontend.View
{
    /// <summary>
    /// Interaction logic for BoardListView.xaml.
    /// The class was renamed to BoardListView to resolve a compilation error.
    /// </summary>
    public partial class BoardList : Window
    {
        public BoardList()
        {
            InitializeComponent();
        }

        internal BoardList(UserModel user)
        {
            InitializeComponent();
            DataContext = new BoardListVM(user);
        }
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            if (this.DataContext is BoardListVM vm)
            {
                try
                {
                    vm.Logout(); 

                    Login loginWindow = new Login();
                    loginWindow.Show();
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Logout failed: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Board_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is ListBox listBox && listBox.SelectedItem is BoardModel selectedBoard)
            {
                if (this.DataContext is BoardListVM vm)
                {
                    var boardView = new BoardView(vm.CurrentUser, selectedBoard);
                    boardView.Show();
                }
            }
        }

        private void Butten_OpenBoard(object sender, RoutedEventArgs e)
        {
            var btn = (Button)sender;
            var selectedBoard = btn.DataContext as BoardModel;
            if (selectedBoard == null) return;

            if (this.DataContext is BoardListVM vm)
            {
                var boardView = new BoardView(vm.CurrentUser, selectedBoard);
                boardView.Show();
            }
        }
    }
}
