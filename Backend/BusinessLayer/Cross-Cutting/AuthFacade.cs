using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using log4net;
using log4net.Config;

namespace IntroSE.Kanban.Backend.BusinessLayer.Cross_Cutting
{
    internal class AuthFacade
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private Dictionary<long, bool> userStatus;

        public AuthFacade()
        {
            userStatus = new Dictionary<long, bool>();
        }

        public bool IsLoggedIn(long userId)
        {
            if (!userStatus.ContainsKey(userId)) // userId is not in the system
            {
                Log.Error("Critical error: User does not exist in the system.");
                throw new InvalidOperationException("User does not exist in the system.");
            }
            return userStatus[userId];
        }

        public void Login(long userId)
        {
            Log.Info($"Attempting login for user {userId}.");
            bool loggedIn = false;
            try
            {
                loggedIn = userStatus[userId];
            }
            catch (KeyNotFoundException ex) // registration
            {
                Log.Warn($"User {userId} not found during login attempt. Registering new user.");
                userStatus[userId] = true;
            }
            if (loggedIn)
            {
                Log.Error($"Critical error: Attempt to log in an already logged in user {userId}.");
                throw new InvalidOperationException("user already logged in");
            }
            userStatus[userId] = true;
            Log.Info($"User {userId} logged in successfully.");
        }

        public void Logout(long userId)
        {
            Log.Info($"Attempting logout for user {userId}.");
            if (!userStatus[userId]) // user is NOT logged in 
            {
                Log.Error($"Critical error: Attempt to log out user {userId} who is not logged in.");
                throw new InvalidOperationException("User must be logged in first!");
            }
            userStatus[userId] = false;
            Log.Info($"User {userId} logged out successfully.");
        }
    }
}
