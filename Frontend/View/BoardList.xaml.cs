using Frontend.Model;
using Frontend.ViewModel;
using System.Windows;

namespace Frontend.View
{
    /// <summary>
    /// Interaction logic for BoardListView.xaml.
    /// The class was renamed to BoardListView to resolve a compilation error.
    /// </summary>
    public partial class BoardListView : Window
    {
        public BoardListView()
        {
            InitializeComponent();
        }

        internal BoardListView(UserModel user)
        {
            InitializeComponent();
            // The DataContext is set to the ViewModel, which drives the view's logic.
            DataContext = new BoardListVM(user);
        }
    }
}
