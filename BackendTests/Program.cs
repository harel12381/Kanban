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
            
            Console.WriteLine();
            //taskService
            Console.WriteLine("Testing TaskService:");
            TaskServiceTesting(task,board,user);
        }
        static void UserServiceTesting(UserService us) 
        {
            Console.Write("Valid Registration: ");
            Console.WriteLine(UserSvTests.ValidRegisration(us));

            Console.WriteLine("Invalid Registration: ");
            Console.WriteLine(UserSvTests.InvalidRegisration(us));

            Console.WriteLine("Repeating Registration: ");
            Console.WriteLine(UserSvTests.RepeatingRegisration(us));

            Console.WriteLine("Uniue email Registration: ");
            Console.WriteLine(UserSvTests.UniqueEmailRegistration(us));

            Console.WriteLine("Logout successfully: ");
            Console.WriteLine(UserSvTests.LogoutSucessfull(us));

        }

        static void TaskServiceTesting(TaskService ts,BoardService bs, UserService us) 
        {
            Console.WriteLine(TaskSvTests.TestEditingDoneTask(ts, us, bs));
            Console.WriteLine(TaskSvTests.TestEditingTaskSuccessfull(ts, us, bs));

        }
    }
}
