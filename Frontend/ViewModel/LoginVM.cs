using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Frontend.Controllers;
using Frontend.Model;

namespace Frontend.ViewModel
{
    class LoginVM : Notifiable
    {
        private string email;
        private string password;
        private string errorMessage;
        private UserController controller = ControllerFactory.Instance.userController;


        public LoginVM()
        {
            email = string.Empty;
            password = string.Empty;
            errorMessage = string.Empty;
        }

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
                Password = String.Empty;
                RaisePropertyChanged("ErrorMessage");
            }
        }

        /// <summary>
        /// Attempts to log in the user with the provided email and password.
        /// </summary>
        /// <returns></returns>
        public UserModel? Login()
        {
            if(string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "Email or password cannot be empty.";
                return null;
            }
            try
            {
                return controller.Login(Email, Password); 
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                return null;
            }
        }

        public UserModel? Register()
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "Email or password cannot be empty.";
                return null;
            }
            try
            {
                return controller.Register(Email, Password);
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                return null;
            }
        }
    }
}
