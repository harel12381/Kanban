using System.Windows;
using Frontend.ViewModel;

namespace Frontend.View
{
    public partial class BoardList : Window
    {
        public BoardList(string userEmail)
        {
            InitializeComponent();
            DataContext = new BoardListVM(userEmail);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}