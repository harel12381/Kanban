using System.Windows;
using Frontend.Model;
using Frontend.ViewModel;

namespace Frontend.View
{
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
    }
}