using IntroSE.Kanban.Backend.ServiceLayer;
using System.Text.Json;
using System.Threading.Tasks;
namespace BackendTests
{
    internal class Program
    {

        static void Main(string[] args)
        {
            ServiceFactory sv = new ServiceFactory();
            UserService user = sv.UserService;
            BoardService board = sv.BoardService;
            TaskService task = sv.TaskService;


            //userService 
            Console.WriteLine("Testing UserService:");
            UserServiceTesting(user);
            
            //Console.WriteLine();
            ////taskService
            //Console.WriteLine("Testing TaskService:");
            //TaskServiceTesting(task,board,user);
            
            Console.WriteLine();
            Console.WriteLine("testing board Service:");
            BoardSreviceTesting(task,board,user);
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
            Console.Write("Test Get Task Unsuccessfully: ");
            Console.WriteLine(TaskSvTests.TestGetTaskUnsucessful(ts, us, bs));
        }

        static void BoardSreviceTesting(TaskService ts, BoardService bs, UserService us)
        {
            Console.WriteLine("Test repeating board name:");
            Console.WriteLine(BoardSvTests.RepeatingBoardNameTest(us, bs));
            Console.WriteLine("Test column limit");
            Console.WriteLine(BoardSvTests.SetLimitColTest(us, bs, ts));
            Console.WriteLine("test Column Limit default");
            Console.WriteLine(BoardSvTests.ColumnLimitDefaultTest(us, bs));
        }

    }
}
