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
            Log.Info("Creating UserFacade instance.");
            nextID = 0;
            this.authFacade = authFacade;
            users = new Dictionary<string, UserBL>();
        }
        
        public UserBL Login(string email, string password)
        {
            if (!users.ContainsKey(email))
                throw new InvalidOperationException("User does not exist");
            bool loggedIn = false;
            try
            {
                loggedIn = authFacade.IsLoggedIn(users[email].Id);
            }
            catch
            {
                throw new ArgumentException("email or password is incorrect");
            }
            
            if (loggedIn)
                throw new InvalidOperationException("user already logged in");

            if (users[email].Login(password))
            {
                authFacade.Login(users[email].Id);
                return users[email];
            }
            else
                throw new ArgumentException("email or password is incorrect");
        }

        public UserBL Register(string email, string password) 
        {
            if (users.ContainsKey(email))
                throw new InvalidOperationException("user already exist");
            UserBL newUser = new UserBL(nextID, email, password);
            users[email] = newUser;
            authFacade.Login(newUser.Id);
            nextID++;
            return newUser;
        }

        public void Logout(string email) 
        {
            if (!users.ContainsKey(email))
                throw new InvalidOperationException("user does not exist");
            authFacade.Logout(users[email].Id);
        }
    }
}
