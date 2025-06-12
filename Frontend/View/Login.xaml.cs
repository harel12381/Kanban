using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Frontend.Model;
using Frontend.ViewModel;

namespace Frontend.View
{
    /// <summary>
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        private LoginVM loginVM;    
        public Login()
        {
            InitializeComponent();
            this.DataContext = loginVM = new LoginVM();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            UserModel? user = loginVM.Login();
            if (user != null)
            {
                // Open the next window and close this one
                /* NewWindow.Show();
                 * this.Close();
                 */
            }
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            UserModel? user = loginVM.Register();
            if (user != null)
            {
                // Open the next window and close this one
                /* NewWindow.Show();
                 * this.Close(); */

            }

        }

    }
}
