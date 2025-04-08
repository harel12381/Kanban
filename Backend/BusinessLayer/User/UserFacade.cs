using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Cross_Cutting;

namespace IntroSE.Kanban.Backend.BusinessLayer.User
{
    internal class UserFacade
    {
        private Dictionary<string, UserBL> users;
        private AuthFacade authFacade;
        public UserFacade(AuthFacade authFacade) 
        {
            this.authFacade = authFacade;
        }
        
        public UserBL Login(string email, string password)
        {
            return null;
        }
        public UserBL Register(string email, string password) 
        {
            return null;
        }
        public bool logout(long id) 
        {
            return false;
        }
    }
}
