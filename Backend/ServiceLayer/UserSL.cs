using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.User;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class UserSL
    {
        private readonly long _id;
        private string _email;
        
        internal UserSL(UserBL user) 
        {
            _id = user.Id;
            _email = user.Email;
        }
        public long Id { get; }
        public string Email { get; }
    }
}
