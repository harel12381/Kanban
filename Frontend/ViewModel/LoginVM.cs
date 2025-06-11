using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Frontend.ViewModel
{
    class LoginVM : Notifiable
    {
        private string email;
        private string password;
        private string errorMessage;
        /// <summary>
        /// Represents the email address of the user trying to log in.
        /// </summary>
        public string Email
        {
            get { return email; }
            set
            {
                email = value;
                RaisePropertyChanged("Email");
            }
        }

        /// <summary>
        /// The password for the user.
        /// </summary>
        public string Password
        {
            get { return password; }
            set
            {
                password = value;
                RaisePropertyChanged("Password");
            }
        }
        /// <summary>
        /// Error message to display if login fails.
        /// </summary>
        public string ErrorMessage
        {
            get { return errorMessage; }
            set
            {
                errorMessage = value;
                RaisePropertyChanged("ErrorMessage");
            }
        }
    }
}
