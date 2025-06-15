using Frontend.Model;
using Frontend.ViewModel;
using System.Windows;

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
    }
}
