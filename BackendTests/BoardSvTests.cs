using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.ServiceLayer;

namespace BackendTests
{
    internal class BoardSvTests
    {
        /// <summary>
        /// The function checks if a board was added succesfully or not.
        /// </summary>
        /// <param name="bs"> BoardService instance </param>
        /// <param name="uid"> long representing the user's id </param>
        /// <param name="name"> string representing the board name  </param>
        /// <returns> Success\Failed message as a string </returns>
        internal static string AddBoardTest(BoardService bs, long uid, string name) 
        {
            string jsonRes = bs.AddBoard(uid, name);
            Response<BoardSL> res = JsonSerializer.Deserialize<Response<BoardSL>>(jsonRes);
            if (res.errorMsg != null)
            {
                return $"AddBoard for userID: {uid} and name: {name} Failed with return value {res.returnVal}";
            }
            else
            {
                return $"AddBoard for userID: {uid} and name: {name} Succeeded with return value {res.returnVal}";
            }
        }

        /// <summary>
        /// The function checks if a board was deleted succesfully or not.
        /// </summary>
        /// <param name="bs"> BoardService instance </param>
        /// <param name="uid"> long representing the user's id  </param>
        /// <param name="bid"> long representing the board's id  </param>
        /// <returns> Success\Failed message as a string </returns>
        internal static string DelBoardTest(BoardService bs, long uid, long bid) 
        {
            string jsonRes = bs.DelBoard(uid, bid);
            Response<object> res = JsonSerializer.Deserialize<Response<object>>(jsonRes);
            if (res.errorMsg != null)
            {
                return $"DelBoard for userID: {uid} and boardID: {bid} Failed with return value {res.returnVal}";
            }
            else
            {
                return $"DelBoard for userID: {uid} and name: {bid} Succeeded with return value {res.returnVal}";
            }
        }

        /// <summary>
        /// The function tests if the limitation on the column was applied properly or not.
        /// </summary>
        /// <param name="bs"> BoardService instance </param>
        /// <param name="uid"> long representing the user's id </param>
        /// <param name="bid"> long representing the board's id </param>
        /// <param name="col"> int representing the colomn to be limited: 0 for 'Backlog', 1 for 'In progress' and 2 for 'Done'. </param>
        /// <param name="limit"> int representing the max number of tasks in the column </param>
        /// <returns> Success\Failed message as a string  </returns>
        internal static string LimitColTest(BoardService bs, long uid, long bid, int col, int limit) 
        {
            string jsonRes = bs.LimitCol(uid, bid, col, limit);
            Response<object> res = JsonSerializer.Deserialize<Response<object>>(jsonRes);
            if (res.errorMsg != null)
            {
                return $"LimitCol for userID:{uid}, boardID: {bid}, col: {col} and limit: {limit} Failed with return value {res.returnVal}";
            }
            else 
            {
                return $"LimitCol for userID:{uid}, boardID: {bid}, col: {col} and limit: {limit} Succeeded with return value {res.returnVal}";
            }
        }

        /// <summary>
        /// The function test whether all the tasks on the specified column were returned.
        /// </summary>
        /// <param name="bs"> BoardService instance </param>
        /// <param name="uid"> long representing the user's id </param>
        /// <param name="col"> int representing the relevant column </param>
        /// <returns> Returns a list of the tasks in the specified column. </returns>
        internal string GetBoardTest(BoardService bs, long uid, long bid)

        {
            string jsonRes = bs.GetBoard(uid, bid);
            Response<LinkedList<TaskSL>> res = JsonSerializer.Deserialize<Response<LinkedList<TaskSL>>>(jsonRes);
            if (res.errorMsg != null)
                return $"GetBoard for userID:{uid} and boardID:{bid} Failed with return value {res.returnVal}";
            else
                return $"GetBoard for userID:{uid} and boardID:{bid} Succeeded with return value {res.returnVal}";
        }

        /// <summary>
        /// The function tests if all the user's boards were successfully listed.
        /// </summary>
        /// <param name="bs">BoardService instance</param>
        /// <param name="uid">long representing the user's id</param>
        /// <returns>Success/Failed message as a string</returns>
        internal string ListBoardsTest(BoardService bs, long uid)
        {

            string jsonRes = bs.ListBoards(uid);
            Response<LinkedList<TaskSL>> res = JsonSerializer.Deserialize<Response<LinkedList<TaskSL>>>(jsonRes);
            if (res.errorMsg != null)
                return $"ListBoards for userID:{uid} Failed with return value {res.returnVal}";
            else
                return $"ListBoards for userID:{uid} Succeeded with return value {res.returnVal}";
        }

        /// <summary>
        /// The function tests whether all the tasks in a specific column were returned.
        /// </summary>
        /// <param name="bs">BoardService instance</param>
        /// <param name="uid">long representing the user's id</param>
        /// <param name="bid">long representing the board's id</param>
        /// <param name="col">int representing the relevant column</param>
        /// <returns>Success/Failed message as a string</returns>
        internal static string ListColTest(BoardService bs, long uid, long bid, int col) 
        {
            string jsonRes = bs.ListBoardCol(uid, bid, col);
            Response<LinkedList<TaskSL>> res = JsonSerializer.Deserialize<Response<LinkedList<TaskSL>>>(jsonRes);
            if (res.errorMsg != null)
                return $"ListBoardCol for userID:{uid} boardID:{bid} and col: {col} Failed with return value {res.returnVal}";
            else
                return $"ListBoardCol for userID:{uid} boardID:{bid} and col: {col} Succeeded with return value {res.returnVal}";
        }

        static string name = "ariel";
        static long id = 123456789;
        static string pass = "ImApassword123";
        static string email = "me@me.com";
        static string title = "Title";
        static string description = "Description";
        static DateOnly dueDate = new DateOnly(2027,1,1);

        /// <summary>
        /// The function tests whether adding a board with a duplicate name fails as expected.
        /// </summary>
        /// <param name="us">UserService instance</param>
        /// <param name="bs">BoardService instance</param>
        /// <returns>Success/Failed message as a string</returns>
        public static string RepeatingBoardNameTest(UserService us, BoardService bs)
        {
            try
            {
                //this will throw an exception because it is not yet implemented.
                UserSL u = JsonSerializer.Deserialize<Response<UserSL>>(us.Register(email ,pass)).returnVal;
                bs.AddBoard(u.Id, "BoardName");

                return AddBoardTest(bs, u.Id, "BoardName");
            }
            catch (Exception ex)
            {
                //making up ID values cause the above will throw exception
                AddBoardTest(bs, id, "BoardName");
                return AddBoardTest(bs, id, "BoardName");
            }
        }

        /// <summary>
        /// The function tests whether the column limit is enforced correctly
        /// when the number of tasks reaches the defined limit.
        /// </summary>
        /// <param name="us">UserService instance</param>
        /// <param name="bs">BoardService instance</param>
        /// <param name="ts">TaskService instance</param>
        /// <returns>Success/Failed message as a string</returns>
        public static string ColumnLimitTest(UserService us, BoardService bs, TaskService ts)
        {
            try
            {
                //this will throw an exception because it is not yet implemented.
                UserSL u = JsonSerializer.Deserialize<Response<UserSL>>(us.Register(email, pass)).returnVal;
                BoardSL b = JsonSerializer.Deserialize<Response<BoardSL>>(bs.AddBoard(u.Id, "BoardName")).returnVal;

                bs.LimitCol(u.Id, b.Id, 0, 5);
                
                for (int i = 0; i < 5; i++) {
                    ts.AddTask(b.Id, title + i, description + i, dueDate);
                }

                return TaskSvTests.AddTaskTest(ts, b.Id, dueDate , description + "a", title + "a");
            }
            catch (Exception ex)
            {
                //making up ID values cause the above will throw exception
                return TaskSvTests.AddTaskTest(ts, id, dueDate, description, title);
            }
        }

        /// <summary>
        /// The function checks if by default there is no limit on number of task in column
        /// </summary>
        /// <param name="us">  UserService instance</param>
        /// <param name="usbs"> BoardService instance  </param>
        /// <returns> Success\Failed message as a string </returns>
        public static string ColumnLimitTestDefault(UserService us, BoardService bs)
        {
            try
            {
                //this will throw an exception because it is not yet implemented.
                UserSL u = JsonSerializer.Deserialize<Response<UserSL>>(us.Register(email, pass)).returnVal;
                BoardSL b = JsonSerializer.Deserialize<Response<BoardSL>>(bs.AddBoard(u.Id, "BoardName")).returnVal;

                if (b.colLimit[0] == -1 && b.colLimit[1] == -1 && b.colLimit[2] == -1)
                    return "ColumnLimitTestDefault was successfull";

                return "ColumnLimitTestDefault was unsuccessfull";
            }
            catch (Exception ex)
            {
                //making up cause the above will throw exception
                return "ColumnLimitTestDefault was unsuccessfull";

            }
        }
    }
}
