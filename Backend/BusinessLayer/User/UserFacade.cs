using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Cross_Cutting;
using log4net;

namespace IntroSE.Kanban.Backend.BusinessLayer.User
{
    internal class UserFacade
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private long nextID;
        private Dictionary<string, UserBL> users;
        private AuthFacade authFacade;

        public UserFacade(AuthFacade authFacade)
        {
            nextID = 0;
            this.authFacade = authFacade;
            users = new Dictionary<string, UserBL>();
            Log.Info("UserFacade initialized.");
        }

        public UserBL Login(string email, string password)
        {
            Log.Info($"Attempting to log in user with email: {email}");
            if (!users.ContainsKey(email))
            {
                Log.Error($"Critical error: Login failed: User with email {email} does not exist.");
                throw new InvalidOperationException("User does not exist");
            }

            bool loggedIn = false;
            try
            {
                loggedIn = authFacade.IsLoggedIn(users[email].Id);
            }
            catch (Exception ex)
            {
                Log.Error($"Critical error: Login failed for email {email}: {ex.Message}");
                throw new ArgumentException("email or password is incorrect");
            }

            if (loggedIn)
            {
                Log.Error($"Critical error: Login failed: User with email {email} is already logged in.");
                throw new InvalidOperationException("user already logged in");
            }

            if (users[email].Login(password))
            {
                authFacade.Login(users[email].Id);
                Log.Info($"User with email {email} successfully logged in.");
                return users[email];
            }
            else
            {
                Log.Error($"Critical error: Login failed: Incorrect email or password for email {email}.");
                throw new ArgumentException("email or password is incorrect");
            }
        }

        public UserBL Register(string email, string password)
        {
            Log.Info($"Attempting to register user with email: {email}");
            if (users.ContainsKey(email))
            {
                Log.Error($"Critical error: Registration failed: User with email {email} already exists.");
                throw new InvalidOperationException("user already exist");
            }

            UserBL newUser = new UserBL(nextID, email, password);
            users[email] = newUser;
            authFacade.Login(newUser.Id);
            nextID++;
            Log.Info($"User with email {email} successfully registered with ID {newUser.Id}.");
            return newUser;
        }

        public void Logout(string email)
        {
            Log.Info($"Attempting to log out user with email: {email}");
            if (!users.ContainsKey(email))
            {
                Log.Error($"Critical error: Logout failed: User with email {email} does not exist.");
                throw new InvalidOperationException("user does not exist");
            }

            authFacade.Logout(users[email].Id);
            Log.Info($"User with email {email} successfully logged out.");
        }
        public long GetUserId(string email)
        {
            return users.ContainsKey(email) ? users[email].Id : throw new InvalidOperationException("user does not exist");
        }
    }
}
