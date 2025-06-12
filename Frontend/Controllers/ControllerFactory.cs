using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.ServiceLayer;

namespace Frontend.Controllers
{
    internal class ControllerFactory
    {
        public static ControllerFactory Instance { get; } = new ControllerFactory();

        private readonly UserController userController;
        //private readonly BoardController boardController;
        private ControllerFactory() 
        { 
            ServiceFactory sv = new ServiceFactory();
            this.userController = new UserController(sv.UserService);
            //this.boardController = new BoardController(sv.BoardService);
        }
    }
}
