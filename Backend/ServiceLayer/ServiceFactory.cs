using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Board;
using IntroSE.Kanban.Backend.BusinessLayer.Cross_Cutting;
using IntroSE.Kanban.Backend.BusinessLayer.User;
using IntroSE.Kanban.Backend.DataAccessLayer;
using log4net;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    /// <summary>
    /// Dependency‑injection helper that wires together all facades (<see cref="AuthFacade"/>,
    /// <see cref="UserFacade"/>, <see cref="BoardFacade"/>) and their corresponding service‑layer
    /// wrappers (<see cref="UserService"/>, <see cref="BoardService"/>, <see cref="TaskService"/>).
    /// Consumer code obtains an instance of this factory and accesses the strongly‑typed Service
    /// properties to interact with the backend.
    /// </summary>
    public class ServiceFactory
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private AuthFacade authFacade;
        private UserFacade userFacade;
        private BoardFacade boardFacade;

        private TaskService taskService;
        private UserService userService;
        private BoardService boardService;

        /// <summary>
        /// Initializes the full object graph of facades and services.
        /// </summary>
        public ServiceFactory()
        {
            authFacade = new AuthFacade();
            userFacade = new UserFacade(authFacade);
            boardFacade = new BoardFacade(authFacade);

            taskService = new TaskService(boardFacade);
            userService = new UserService(userFacade);
            boardService = new BoardService(boardFacade);
            Log.Info("ServiceFactory initilized");
        }

        /// <summary>
        /// Loads all data from the database into the in‑memory structures of the facades.
        /// </summary>
        public void LoadData()
        {
            try
            {
                Log.Info("Loading data from database");
                userFacade.LoadAllUser();
                boardFacade.LoadAllBoards();
                Log.Info("Data loaded successfully");
            }
            catch (Exception ex)
            {
                Log.Error("Failed to load data from database", ex);
                throw new InvalidOperationException("Failed to load data from database", ex);
            }
        }
        
        /// <summary>
        /// Deletes all data from the database and clears the in‑memory structures of the facades.
        /// </summary>
        /// <exception cref="InvalidOperationException"></exception>
        public void DeleteData()
        {
            BoardController boardController = new BoardController();
            BoardMemberController boardMemberController = new BoardMemberController();
            TaskController taskController = new TaskController();
            UserController userController = new UserController();
            ColumnController columnController = new ColumnController();
            TaskColumnController taskColumnController = new TaskColumnController();
            try
            {
                boardController.DeletAllData();
                boardMemberController.DeletAllData();
                taskController.DeletAllData();
                userController.DeletAllData();
                columnController.DeletAllData();
                taskColumnController.DeletAllData();
            }
            
            catch (Exception ex)
            {
                Log.Error("Failed to delete data from database", ex);
                throw new InvalidOperationException("Failed to delete data from database", ex);
            }

        }

        /// <summary>
        /// Provides access to task‑related service operations.
        /// </summary>
        public TaskService TaskService
        {
            get => taskService;
        }
        /// <summary>
        /// Provides access to user‑related service operations.
        /// </summary>
        public UserService UserService
        {
            get => userService; 
        }

        /// <summary>
        /// Provides access to board‑related service operations.
        /// </summary>
        public BoardService BoardService
        {
            get => boardService;
        }
    }
}
