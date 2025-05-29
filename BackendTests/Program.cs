using IntroSE.Kanban.Backend.ServiceLayer;
using System.Text.Json;
using System.Threading.Tasks;
using System.Reflection;
using log4net;
using log4net.Config;

namespace BackendTests
{
    internal class Program
    {

        static void Main(string[] args)
        {
            var logReposetory = LogManager.GetRepository(Assembly.GetEntryAssembly());
            XmlConfigurator.Configure(logReposetory, new FileInfo(Path.GetFullPath(Path.Combine(Directory.GetParent(Directory.GetCurrentDirectory()).Parent.Parent.Parent.FullName, "Backend\\log4net.config"))));

            ServiceFactory sv = new ServiceFactory();
            UserService user = sv.UserService;
            BoardService board = sv.BoardService;
            TaskService task = sv.TaskService;


            //userService 
            Console.WriteLine("Testing UserService:");
            UserServiceTesting(user);

            //boardService
            Console.WriteLine();
            Console.WriteLine("testing board Service:");
            BoardSreviceTesting(task,board,user);

            //taskService
            Console.WriteLine();
            Console.WriteLine("Testing TaskService:");
            TaskServiceTesting(task, board, user);

            GradingService gradingService = new GradingService();
            gradingService.DeleteData();

        }
        static void UserServiceTesting(UserService us) 
        {
            Console.Write("Valid Registration: ");
            Console.WriteLine(UserSvTests.ValidRegisration(us));

            Console.Write("Invalid Registration: ");
            Console.WriteLine(UserSvTests.InvalidRegisration(us));

            Console.Write("Repeating Registration: ");
            Console.WriteLine(UserSvTests.RepeatingRegisration(us));

            Console.Write("Uniue email Registration: ");
            Console.WriteLine(UserSvTests.UniqueEmailRegistration(us));

            Console.Write("Logout successfully: ");
            Console.WriteLine(UserSvTests.LogoutSucessfull(us));
            
            Console.Write("Logout Unsuccessful: ");
            Console.WriteLine(UserSvTests.LogoutUnsucessfull(us));

            Console.Write("Login successfully: ");
            Console.WriteLine(UserSvTests.LoginSuccessfull(us));

            Console.Write("Login Unsuccessfully: ");
            Console.WriteLine(UserSvTests.LoginUnsuccessfull(us));


        }

        static void TaskServiceTesting(TaskService ts,BoardService bs, UserService us) 
        {
            Console.Write("Test Editing Done Task: ");
            Console.WriteLine(TaskSvTests.TestEditingDoneTask(ts, us, bs));
            Console.Write("Test Editing Task Successfull: ");
            Console.WriteLine(TaskSvTests.TestEditingTaskSuccessfull(ts, us, bs));
            Console.Write("Test Editing Task Unsuccessfull: ");
            Console.WriteLine(TaskSvTests.TestEditingTaskUnsuccessfull(ts, us, bs));
            Console.Write("Test Pull All In Progress: ");
            Console.WriteLine(TaskSvTests.TestPullAllInProgress(ts, us, bs));
            Console.Write("Test Add Task Successfully: ");
            Console.WriteLine(TaskSvTests.TestAddTaskSucessful(ts, us, bs));
            Console.Write("Test Add Task Unsuccessfully: ");
            Console.WriteLine(TaskSvTests.TestAddTaskUnsucessful(ts, us, bs));
            Console.Write("Test Get Task Successfully: ");
            Console.WriteLine(TaskSvTests.TestGetTaskSucessful(ts, us, bs));
            Console.Write("Test Assign Task Assignee Not Board Member: ");
            Console.WriteLine(TaskSvTests.TestAssignTaskAssigneeNotBoardMember(ts, us, bs));
            Console.Write("Test Assign Task Invalid Board: ");
            Console.WriteLine(TaskSvTests.TestAssignTaskInvalidBoard(ts, us, bs));
            Console.Write("Test Assign Task Invalid Task: ");
            Console.WriteLine(TaskSvTests.TestAssignTaskInvalidTask(ts, us, bs));
            Console.Write("Test Assign Task Invalid Assignee: ");
            Console.WriteLine(TaskSvTests.TestAssignTaskInvalidAssignee(ts, us, bs));
            Console.Write("Test Assign Task Successful: ");
            Console.WriteLine(TaskSvTests.TestAssignTaskSuccessful(ts, us, bs));
        }

        static void BoardSreviceTesting(TaskService ts, BoardService bs, UserService us)
        {
            Console.Write("Test repeating board name: ");
            Console.WriteLine(BoardSvTests.RepeatingBoardNameTest(us, bs));
            Console.Write("Test column limit: ");
            Console.WriteLine(BoardSvTests.SetLimitColTest(us, bs, ts));
            Console.Write("test Column Limit default: ");
            Console.WriteLine(BoardSvTests.ColumnLimitDefaultTest(us, bs));
            Console.Write("Test Get User Boards: ");
            Console.WriteLine(BoardSvTests.GetUserBoardsTest(us, bs));
            Console.Write("test Succsessful Join Board: ");
            Console.WriteLine(BoardSvTests.SuccsessfulJoinBoardTest(us, bs));
            Console.Write("test Unsuccsessful Join Board: ");
            Console.WriteLine(BoardSvTests.UnsuccsessfulJoinBoardTest(us, bs));
            Console.Write("test Succesful Leave Board: ");
            Console.WriteLine(BoardSvTests.SuccesfulLeaveBoardTest(us, bs));
            Console.Write("test Unsuccessful Leave Board: ");
            Console.WriteLine(BoardSvTests.UnsuccessfulLeaveBoardTest(us, bs));
            Console.Write("test Successfull Transfer Board: ");
            Console.WriteLine(BoardSvTests.SuccessfullTransferBoard(us, bs));
            Console.Write("test Unsuccessful TransferBoard: ");
            Console.WriteLine(BoardSvTests.UnsuccessfulTransferBoardTest(us, bs));
        }

    }
}
