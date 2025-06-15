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

        public readonly UserController userController;
        public readonly BoardController boardController;
        public readonly TaskController taskController;

        private ControllerFactory() 
        { 
            ServiceFactory sv = new ServiceFactory();
            sv.LoadData();
            this.userController = new UserController(sv.UserService);
            this.boardController = new BoardController(sv.BoardService);
            this.taskController = new TaskController(sv.BoardService);
        }
    }
}
