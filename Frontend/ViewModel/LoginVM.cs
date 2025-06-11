using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Frontend.ViewModel
{
    class LoginVM
    {
        private string email;
        private string password;
        private string errorMessage;
        public string Email
        {
            get { return email; }
            set
            {
                email = value;
                // NotifyPropertyChanged("Email"); // Uncomment if using INotifyPropertyChanged
            }
        }

    }
}
