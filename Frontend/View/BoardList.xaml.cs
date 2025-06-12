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
    }
}
