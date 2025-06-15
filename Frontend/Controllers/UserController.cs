using Frontend.Model;
using IntroSE.Kanban.Backend.ServiceLayer;
using System.Text.Json;
namespace Frontend.Controllers
{
    internal class UserController
    {
        private UserService us;
        public UserController(UserService us)
        {
            this.us = us;
        }

        /// <summary>
        /// Attempts to log in a user with the provided email and password.
        /// Throws an exception if login fails or the response is invalid.
        /// </summary>
        /// <param name="email">The user's email address.</param>
        /// <param name="password">The user's password.</param>
        /// <returns>A UserModel representing the logged-in user.</returns>
        /// <exception cref="Exception">Thrown if login fails or the response is invalid.</exception>
        public UserModel Login(string email, string password)
        {
            Response<UserSL> response = JsonSerializer.Deserialize<Response<UserSL>>(us.Login(email, password));
            if (response.ErrorMessage != null)
            {
                throw new Exception(response.ErrorMessage);
            }
            if (response.ReturnValue == null)
            {
                throw new Exception("An unkown error occured.");
            }
            return new UserModel(response.ReturnValue);
        }
        /// <summary>
        /// Registers a new user with the provided email and password.
        /// Throws an exception if registration fails or the response is invalid.
        /// </summary>
        /// <param name="email">The user's email address.</param>
        /// <param name="password">The user's password.</param>
        /// <returns>A UserModel representing the newly registered user.</returns>
        /// <exception cref="Exception">Thrown if registration fails or the response is invalid.</exception>
        public UserModel Register(string email, string password)
        {
            Response<UserSL> response = JsonSerializer.Deserialize<Response<UserSL>>(us.Register(email, password));
            if (response.ErrorMessage != null)
            {
                throw new Exception(response.ErrorMessage);
            }
            if (response.ReturnValue == null)
            {
                throw new Exception("An unkown error occured.");
            }
            return new UserModel(response.ReturnValue);
        }

        /// <summary>
        /// logout a user with the provided email.
        /// <paramref name="email"/>    
        /// <exception cref="Exception">Thrown if logout fails or the response is invalid.</exception>"
        public void Logout(string email)
        {
            Response<object> response = JsonSerializer.Deserialize<Response<object>>(us.Logout(email));
            if (response.ErrorMessage != null)
            {
                throw new Exception(response.ErrorMessage);
            }
        }

        ///<summary>
        /// Retrieves the email address of a user by their unique user ID.
        /// Throws an exception if the operation fails or the response is invalid.
        /// </summary>
        /// <param name="uid">The unique identifier of the user.</param>
        /// <returns>The email address associated with the specified user ID.</returns>
        /// <exception cref="Exception">Thrown if the operation fails or the response is invalid.</exception>
        public string GetUserEmail(long uid)
        {
            Response<string> response = JsonSerializer.Deserialize<Response<string>>(us.GetUserEmail(uid));
            if (response.ErrorMessage != null)
            {
                throw new Exception(response.ErrorMessage);
            }
            if (response.ReturnValue == null)
            {
                throw new Exception("An unkown error occured.");
            }
            return response.ReturnValue;
        }

    }
}
