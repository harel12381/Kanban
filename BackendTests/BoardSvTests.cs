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
        public static string AddBoardTest(BoardService bs, long uid, string name) 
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
        public static string DelBoardTest(BoardService bs, long uid, long bid) 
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
        public static string LimitColTest(BoardService bs, long uid, long bid, int col, int limit) 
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

        public string GetBoardTest(BoardService bs, long uid, long bid)
        /// <summary>
        /// The function test whether all the tasks on the specified column were returned.
        /// </summary>
        /// <param name="bs"> BoardService instance </param>
        /// <param name="uid"> long representing the user's id </param>
        /// <param name="col"> int representing the relevant column </param>
        /// <returns> Returns a list of the tasks in the specified column. </returns>
        {
            string jsonRes = bs.GetBoard(uid, bid);
            Response<LinkedList<TaskSL>> res = JsonSerializer.Deserialize<Response<LinkedList<TaskSL>>>(jsonRes);
            if (res.errorMsg != null)
                return $"GetBoard for userID:{uid} and boardID:{bid} Failed with return value {res.returnVal}";
            else
                return $"GetBoard for userID:{uid} and boardID:{bid} Succeeded with return value {res.returnVal}";
        }

        public string ListBoardsTest(BoardService bs, long uid)
        {

            string jsonRes = bs.ListBoards(uid);
            Response<LinkedList<TaskSL>> res = JsonSerializer.Deserialize<Response<LinkedList<TaskSL>>>(jsonRes);
            if (res.errorMsg != null)
                return $"ListBoards for userID:{uid} Failed with return value {res.returnVal}";
            else
                return $"ListBoards for userID:{uid} Succeeded with return value {res.returnVal}";
        }

        public static string ListColTest(BoardService bs, long uid, long bid, int col) 
        {
            string jsonRes = bs.ListBoardCol(uid, bid, col);
            Response<LinkedList<TaskSL>> res = JsonSerializer.Deserialize<Response<LinkedList<TaskSL>>>(jsonRes);
            if (res.errorMsg != null)
                return $"ListBoardCol for userID:{uid} boardID:{bid} and col: {col} Failed with return value {res.returnVal}";
            else
                return $"ListBoardCol for userID:{uid} boardID:{bid} and col: {col} Succeeded with return value {res.returnVal}";
        }
       
    }
}
