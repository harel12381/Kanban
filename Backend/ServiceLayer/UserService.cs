using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Board;
using IntroSE.Kanban.Backend.BusinessLayer.User;
namespace IntroSE.Kanban.Backend.ServiceLayer
{
    internal class UserService
    {
        private UserFacade userFacade;
        public UserService(UserFacade userFacade)
        {
            this.userFacade = userFacade;
        }
        public Response<UserSL> Register(string email, string pass) 
        {
            UserSL res = new UserSL(userFacade.Register(email, pass));
            return new Response<UserSL>(res);
        }
        public Response<UserSL> login(string email, string pass)
        {
            return new Response<UserSL>( new UserSL(userFacade.Login(email, pass)));
           
        }
        public Response<Boolean> logout(long id) 
        {
            return new Response<Boolean>(userFacade.logout(id));
        }

    }
}
