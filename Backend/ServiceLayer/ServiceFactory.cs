using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Board;
using IntroSE.Kanban.Backend.BusinessLayer.Cross_Cutting;
using IntroSE.Kanban.Backend.BusinessLayer.User;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class ServiceFactory
    {
        private AuthFacade authFacade;
        private UserFacade userFacade;
        private BoardFacade boardFacade;

        private TaskService taskService;
        private UserService userService;
        private BoardService boardService;

        public ServiceFactory()
        {
            authFacade = new AuthFacade();
            userFacade = new UserFacade(authFacade);
            boardFacade = new BoardFacade(authFacade);

            taskService = new TaskService(boardFacade);
            userService = new UserService(userFacade);
            boardService = new BoardService(boardFacade);
        }

        public TaskService TaskService
        {
            get => taskService;
        }

        public UserService UserService
        {
            get => userService; 
        }

        public BoardService BoardService
        {
            get => boardService;
        }
    }
}
