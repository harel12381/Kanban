using System;
using System.Collections.Generic;
using System.Linq;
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
            if (res.ErrorMessage != null)   
                return $"FAIL - AddBoard for userID: {uid} and name: {name} Failed with error message: {res.ErrorMessage} ,return value:{res.ReturnValue}";
            else
                return $"SUCCESS - AddBoard for userID: {uid} and name: {name} Succeeded with return value {res.ReturnValue}";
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
            if (res.ErrorMessage != null)
                return $"FAIL - DelBoard for userID: {uid} and boardID: {bid} Failed with error message: {res.ErrorMessage} ,return value:{res.ReturnValue}";
            else
                return $"SUCCESS - DelBoard for userID: {uid} and name: {bid} Succeeded with return value {res.ReturnValue}";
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
        internal static string SetLimitColTest(BoardService bs, long uid, long bid, int col, int limit) 
        {
            string jsonRes = bs.SetLimitCol(uid, bid, col, limit);
            Response<object> res = JsonSerializer.Deserialize<Response<object>>(jsonRes);
            if (res.ErrorMessage != null)
                return $"FAIL - LimitCol for userID:{uid}, boardID: {bid}, col: {col} and limit: {limit} Failed with error message: {res.ErrorMessage} ,return value:{res.ReturnValue}";
            else
                return $"SUCCESS - LimitCol for userID:{uid}, boardID: {bid}, col: {col} and limit: {limit} Succeeded with return value {res.ReturnValue}";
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
            Response<BoardSL> res = JsonSerializer.Deserialize<Response<BoardSL>>(jsonRes);
            if (res.ErrorMessage != null)
                return $"FAIL - GetBoard for userID:{uid} and boardID:{bid} Failed with error message: {res.ErrorMessage} ,return value:{res.ReturnValue}";
            else
                return $"SUCCESS - GetBoard for userID:{uid} and boardID:{bid} Succeeded with return value {res.ReturnValue}";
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
            Response<Dictionary<long, BoardSL>> res = JsonSerializer.Deserialize<Response<Dictionary<long, BoardSL>>>(jsonRes);
            if (res.ErrorMessage != null)
                return $"FAIL - ListBoards for userID:{uid} Failed with error message: {res.ErrorMessage} ,return value:{res.ReturnValue}";
            else
                return $"SUCCESS - ListBoards for userID:{uid} Succeeded with return value {res.ReturnValue}";
        }

        /// <summary>
        /// The function tests whether all the tasks in a specific column were returned.
        /// </summary>
        /// <param name="bs">BoardService instance</param>
        /// <param name="uid">long representing the user's id</param>
        /// <param name="bid">long representing the board's id</param>
        /// <param name="col">int representing the relevant column</param>
        /// <returns>Success/Failed message as a string</returns>
        internal static string ListBoardColTest(BoardService bs, long uid, long bid, int col) 
        {
            string jsonRes = bs.ListBoardCol(uid, bid, col);
            Response<Dictionary<long, TaskSL>> res = JsonSerializer.Deserialize<Response<Dictionary<long, TaskSL>>>(jsonRes);
            if (res.ErrorMessage != null)
                return $"FAIL - ListBoardCol for userID:{uid} boardID:{bid} and col: {col} Failed with error message: {res.ErrorMessage} ,return value:{res.ReturnValue}";
            else
                return $"SUCCESS - ListBoardCol for userID:{uid} boardID:{bid} and col: {col} Succeeded with return value {res.ReturnValue}";
        }


        static string pass = "ImApassword123";
        static string title = "Title";
        static string description = "Description";
        static DateTime dueDate = new DateTime(2027,1,1);

        /// <summary>
        /// The function tests whether adding a board with a duplicate name fails as expected.
        /// </summary>
        /// <param name="us">UserService instance</param>
        /// <param name="bs">BoardService instance</param>
        /// <returns>Success/Failed message as a string</returns>
        public static string RepeatingBoardNameTest(UserService us, BoardService bs)
        {
             Response<UserSL> userResp = JsonSerializer.Deserialize<Response<UserSL>>(us.Register("RepeatingBoardNameTest@email.com", pass));
             if (userResp.ErrorMessage != null) 
                 return $"Error in RepeatingBoardNameTest in Creation of UserSL with arttibutes RepeatingBoardNameTest@email.com, {pass}. with error message: {userResp.ErrorMessage}";
            
            Response<BoardSL> boardResp = JsonSerializer.Deserialize<Response<BoardSL>>(bs.AddBoard(userResp.ReturnValue.Id, "BoardName"));
            if (boardResp.ErrorMessage != null)
                return $"Error in RepeatingBoardNameTest in Creation of BoardSL with arttibutes {userResp.ReturnValue.Id}, BoardName. with error message: {boardResp.ErrorMessage}";

            return AddBoardTest(bs, userResp.ReturnValue.Id, "BoardName").Contains("Failed") ? "SUCCESS - RepeatingBoardNameTest Sucsess" : "FAIL - RepeatingBoardNameTest Failed";
        }

        /// <summary>
        /// The function tests whether the column limit is enforced correctly
        /// when the number of tasks reaches the defined limit.
        /// </summary>
        /// <param name="us">UserService instance</param>
        /// <param name="bs">BoardService instance</param>
        /// <param name="ts">TaskService instance</param>
        /// <returns>Success/Failed message as a string</returns>
        public static string SetLimitColTest(UserService us, BoardService bs, TaskService ts)
        {
            Response<UserSL> userResp = JsonSerializer.Deserialize<Response<UserSL>>(us.Register("SetLimitColTest@email.com", pass));
            if (userResp.ErrorMessage != null)
                return $"Error in SetLimitColTest in Creation of UserSL with attributes SetLimitColTest@email.com, {pass}. with error message: {userResp.ErrorMessage}";

            Response<BoardSL> boardResp = JsonSerializer.Deserialize<Response<BoardSL>>(bs.AddBoard(userResp.ReturnValue.Id, "BoardName"));
            if (boardResp.ErrorMessage != null)
                return $"Error in SetLimitColTest in Creation of BoardSL with attributes {userResp.ReturnValue.Id}, BoardName. with error message: {boardResp.ErrorMessage}";

            UserSL u = userResp.ReturnValue;
            BoardSL b = boardResp.ReturnValue;
            bs.SetLimitCol(u.Id, b.Id, 0, 5);
            for (int i = 0; i < 5; i++)
                ts.AddTask(u.Id, b.Id, title + i, description + i, dueDate);

            String result = TaskSvTests.AddTaskTest(ts, u.Id,b.Id, title + "a", description + "a", dueDate);
            return result.Contains("Failed") ? "SUCCESS - SetLimitColTest Sucsess" : "FAIL - SetLimitColTest Failed";
        }

        /// <summary>
        /// The function checks if by default there is no limit on number of task in column
        /// </summary>
        /// <param name="us">  UserService instance</param>
        /// <param name="usbs"> BoardService instance  </param>
        /// <returns> Success\Failed message as a string </returns>
        public static string ColumnLimitDefaultTest(UserService us, BoardService bs)
        {
            Response<UserSL> userResp = JsonSerializer.Deserialize<Response<UserSL>>(us.Register("ColumnLimitTestDefault@email.com", pass));
            if (userResp.ErrorMessage != null)
                return $"Error in ColumnLimitTestDefault in Creation of UserSL with attributes ColumnLimitTestDefault@email.com, {pass}. with error message: {userResp.ErrorMessage}";

            Response<BoardSL> boardResp = JsonSerializer.Deserialize<Response<BoardSL>>(bs.AddBoard(userResp.ReturnValue.Id, "BoardName"));
            if (boardResp.ErrorMessage != null)
                return $"Error in ColumnLimitTestDefault in Creation of BoardSL with attributes {userResp.ReturnValue.Id}, BoardName. with error message: {boardResp.ErrorMessage}";

            BoardSL b = boardResp.ReturnValue;
            bool passed = true;
            for (int i = 0; i < 3 && passed; i++)
            {
                Response<int> res = JsonSerializer.Deserialize<Response<int>>(bs.GetLimitCol(userResp.ReturnValue.Id,b.Id,i));
                if (res.ErrorMessage != null)
                    return $"Error in ColumnLimitTestDefault in Setting column limit with attributes {userResp.ReturnValue.Id}, {b.Id}, {i}, -1. with error message: {res.ErrorMessage}";
                if (res.ReturnValue != -1)
                    passed = false;
            }
            if (passed)
                return "SUCCESS - ColumnLimitTestDefault Sucsess";
            else
                return "FAIL - ColumnLimitTestDefault Failed";
        }



        /// <summary>
        /// Tests retrieval of boards for a newly registered user.
        /// It creates a user, adds five boards, retrieves the list of board IDs, and verifies the count is five.
        /// </summary>
        /// <param name="us">UserService instance used to register a new user.</param>
        /// <param name="bs">BoardService instance used to add and retrieve boards.</param>
        /// <returns>A string indicating success or failure of the test.</returns>
        public static string GetUserBoardsTest(UserService us, BoardService bs)
        {
            Response<UserSL> newUser = JsonSerializer.Deserialize<Response<UserSL>>(us.Register("GetUserBoardsTest@mail.com", pass));
            if (newUser.ErrorMessage != null)
                return $"Error in GetUserBoardsTest in Creation of UserSL with attributes GetUserBoardsTest@mail.com, {pass}. with error message: {newUser.ErrorMessage}";
           
            for (int i = 0; i < 5; i++)
            {
                Response<BoardSL> b = JsonSerializer.Deserialize<Response<BoardSL>>(bs.AddBoard(newUser.ReturnValue.Id, "BoardName" + i));
                if (b.ErrorMessage != null)
                    return $"Error in GetUserBoardsTest in Creation of BoardSL with attributes {newUser.ReturnValue.Id}, BoardName{i}. with error message: {b.ErrorMessage}";
            }

            Response<long[]> boardList = JsonSerializer.Deserialize<Response<long[]>>(bs.GetUserBoards(newUser.ReturnValue.Id));
            if (boardList.ErrorMessage != null)
                return $"Error in GetUserBoardsTest in retriving the user boardID list with attributes {newUser.ReturnValue.Id}. with error message: {boardList.ErrorMessage}";
            long[] boards = boardList.ReturnValue;
            if (boards.Length != 5)
                return $"FAIL - GetUserBoardsTest Failed, expected 5 boards, got {boards.Length}";
            
            return $"SUCCESS - GetUserBoardsTest Sucsess, expected 5 boards, got {boards.Length}";

        }



        /// <summary>
        /// Tests that a user can successfully join an existing board.
        /// It registers an owner and another user, creates a board by the owner, then has the user join it, and verifies membership.
        /// </summary>
        /// <param name="us">UserService instance used to register users.</param>
        /// <param name="bs">BoardService instance used to add and join boards.</param>
        /// <returns>A string indicating success or failure of the test.</returns> 
        public static string SuccsessfulJoinBoardTest(UserService us, BoardService bs)
        {
            Response<UserSL> owner = JsonSerializer.Deserialize<Response<UserSL>>(us.Register("SuccsessfulJoinBoardTestOwner@mail.com", pass));
            if (owner.ErrorMessage != null)
                return $"Error in SuccsessfulJoinBoardTest in Creation of owner UserSL with attributes SuccsessfulJoinBoardTestOwner@mail.com, {pass}. with error message: {owner.ErrorMessage}";
            
            Response<UserSL> user = JsonSerializer.Deserialize<Response<UserSL>>(us.Register("SuccsessfulJoinBoardTestUser@mail.com", pass));
            if (user.ErrorMessage != null)
                return $"Error in SuccsessfulJoinBoardTest in Creation of UserSL with attributes SuccsessfulJoinBoardTestUser@mail.com, {pass}. with error message: {user.ErrorMessage}";

            Response<BoardSL> ownerBoard = JsonSerializer.Deserialize<Response<BoardSL>>(bs.AddBoard(owner.ReturnValue.Id, "ValidBoardName"));
            if (ownerBoard.ErrorMessage != null)
                return $"Error in SuccsessfulJoinBoardTest in Creation of BoardSL with attributes {owner.ReturnValue.Id}, ValidBoardName. with error message: {ownerBoard.ErrorMessage}";

            Response<Object> joinRes = JsonSerializer.Deserialize<Response<Object>>(bs.JoinBoard(user.ReturnValue.Id, ownerBoard.ReturnValue.Id));
            if (joinRes.ErrorMessage != null)
                return $"FAIL - SuccsessfulJoinBoardTest Failed, Json rsponse was not null,null with errro message {joinRes.ErrorMessage}";

            ownerBoard = JsonSerializer.Deserialize<Response<BoardSL>>(bs.GetBoard(owner.ReturnValue.Id, ownerBoard.ReturnValue.Id));
            if (ownerBoard.ErrorMessage != null)
                return $"Error in SuccsessfulJoinBoardTest in retriving the board with attributes {owner.ReturnValue.Id}, {ownerBoard.ReturnValue.Id}. with error message: {ownerBoard.ErrorMessage}";

            if (!ownerBoard.ReturnValue.Members.Contains(user.ReturnValue.Id))
                return $"FAIL - SuccsessfulJoinBoardTest Failed, userId {user.ReturnValue.Id} is not in the member list of boardId {ownerBoard.ReturnValue.Id}";

            return $"SUCCESS - SuccsessfulJoinBoardTest Sucsess, userId {user.ReturnValue.Id} is in the member list of boardId {ownerBoard.ReturnValue.Id}";
        }



        /// <summary>
        /// Tests that joining a deleted board is unsuccessful.
        /// It registers an owner and a user, creates and deletes a board, then attempts to join it and expects failure.
        /// </summary>
        /// <param name="us">UserService instance used to register users.</param>
        /// <param name="bs">BoardService instance used to add, delete, and join boards.</param>
        /// <returns>A string indicating success or failure of the test.</returns>
        public static string UnsuccsessfulJoinBoardTest(UserService us, BoardService bs)
        {
            Response<UserSL> owner = JsonSerializer.Deserialize<Response<UserSL>>(us.Register("JoinBoardTestOwner@mail.com", pass));
            if (owner.ErrorMessage != null)
                return $"Error in UnsuccsessfulJoinBoardTest in Creation of owner UserSL with attributes JoinBoardTestOwner@mail.com, {pass}. with error message: {owner.ErrorMessage}";

            Response<UserSL> user = JsonSerializer.Deserialize<Response<UserSL>>(us.Register("JoinBoardTestUser@mail.com", pass));
            if (owner.ErrorMessage != null)
                return $"Error in UnsuccsessfulJoinBoardTest in Creation of UserSL with attributes JoinBoardTestUser@mail.com, {pass}. with error message: {owner.ErrorMessage}";

            Response<BoardSL> ownerBoard = JsonSerializer.Deserialize<Response<BoardSL>>(bs.AddBoard(owner.ReturnValue.Id, "ValidBoardName"));
            if (ownerBoard.ErrorMessage != null)
                return $"Error in UnsuccsessfulJoinBoardTest in Creation of BoardSL with attributes {owner.ReturnValue.Id}, ValidBoardName. with error message: {ownerBoard.ErrorMessage}";

            Response<Object> delRes = JsonSerializer.Deserialize<Response<Object>>(bs.DelBoard(owner.ReturnValue.Id, ownerBoard.ReturnValue.Id));
            if (delRes.ErrorMessage != null)
                return $"Error in UnsuccsessfulJoinBoardTest in deletion of boardId {ownerBoard.ReturnValue.Id} with error message: {delRes.ErrorMessage}";

            Response<Object> joinRes = JsonSerializer.Deserialize<Response<Object>>(bs.JoinBoard(user.ReturnValue.Id, ownerBoard.ReturnValue.Id));
            if (joinRes.ErrorMessage != null)
                return $"SUCCESS - UnsuccsessfulJoinBoardTest Sucsess, userId {user.ReturnValue.Id} failed to join boardId {ownerBoard.ReturnValue.Id}";

            return $"FAIL - UnsuccsessfulJoinBoardTest Failed, userId {user.ReturnValue.Id} managed to join boardId {ownerBoard.ReturnValue.Id}";
        }



        /// <summary>
        /// Tests that a user can leave a board they have joined successfully.
        /// It registers an owner and a user, creates a board, has the user join and then leave, expecting success.
        /// </summary>
        /// <param name="us">UserService instance used to register users.</param>
        /// <param name="bs">BoardService instance used to add, join, and leave boards.</param>
        /// <returns>A string indicating success or failure of the test.</returns>
        public static string SuccesfulLeaveBoardTest(UserService us, BoardService bs) 
        {
            Response<UserSL> owner = JsonSerializer.Deserialize<Response<UserSL>>(us.Register("SuccesfulLeaveBoardOwner@mail.com", pass));
            if (owner.ErrorMessage != null)
                return $"Error in SuccesfulLeaveBoardTest in Creation of owner UserSL with attributes SuccesfulLeaveBoardOwner@mail.com, {pass}. with error message: {owner.ErrorMessage}";

            Response<UserSL> user = JsonSerializer.Deserialize<Response<UserSL>>(us.Register("SuccesfulLeaveBoardUser@mail.com", pass));
            if (user.ErrorMessage != null)
                return $"Error in SuccesfulLeaveBoardTest in Creation of user UserSL with attributes SuccesfulLeaveBoardUser@mail.com, {pass}. with error message: {user.ErrorMessage}";

            Response<BoardSL> ownerBoard = JsonSerializer.Deserialize<Response<BoardSL>>(bs.AddBoard(owner.ReturnValue.Id, "ValidBoardName"));
            if (ownerBoard.ErrorMessage != null)
                return $"Error in SuccesfulLeaveBoardTest in Creation of BoardSL with attributes {owner.ReturnValue.Id}, ValidBoardName. with error message: {ownerBoard.ErrorMessage}";

            Response<Object> joinRes = JsonSerializer.Deserialize<Response<Object>>(bs.JoinBoard(user.ReturnValue.Id, ownerBoard.ReturnValue.Id));
            if (joinRes.ErrorMessage != null)
                return $"Error in SuccesfulLeaveBoardTest in Creation of BoardSL with attributes {user.ReturnValue.Id}, ValidBoardName. with error message: {joinRes.ErrorMessage}";

            Response<Object> leaveRes = JsonSerializer.Deserialize<Response<Object>>(bs.LeaveBoard(user.ReturnValue.Id, ownerBoard.ReturnValue.Id));
            if (leaveRes.ErrorMessage != null)
                return $"FAIL - SuccesfulLeaveBoardTest Failed, Json rsponse was not null,null with error message {leaveRes.ErrorMessage}";
            
            return $"SUCCESS - SuccesfulLeaveBoardTest succeded, Json rsponse was null,null for ownerId {owner.ReturnValue.Id}, userId {user.ReturnValue.Id} and boardId {ownerBoard.ReturnValue.Id}";
        }



        /// <summary>
        /// Tests that the board owner cannot leave their own board (unsuccessful leave).
        /// It registers an owner, creates a board, attempts to leave it, and expects failure.
        /// </summary>
        /// <param name="us">UserService instance used to register the owner.</param>
        /// <param name="bs">BoardService instance used to add and leave boards.</param>
        /// <returns>A string indicating success or failure of the test.</returns>
        public static string UnsuccessfulLeaveBoardTest(UserService us, BoardService bs)
        {
            Response<UserSL> owner = JsonSerializer.Deserialize<Response<UserSL>>(us.Register("UnsuccessfulLeaveBoardTest@mail.com", pass));
            if (owner.ErrorMessage != null)
                return $"Error in SuccesfulLeaveBoardTest in Creation of owner UserSL with attributes SuccesfulLeaveBoardOwner@mail.com, {pass}. with error message: {owner.ErrorMessage}";

            Response<BoardSL> board = JsonSerializer.Deserialize<Response<BoardSL>>(bs.AddBoard(owner.ReturnValue.Id, "ValidBoardName"));
            if (board.ErrorMessage != null)
                return $"Error in UnsuccessfulLeaveBoardTest in Creation of BoardSL with attributes {owner.ReturnValue.Id}, ValidBoardName. with error message: {board.ErrorMessage}";

            Response<Object> leaveRes = JsonSerializer.Deserialize<Response<Object>>(bs.LeaveBoard(owner.ReturnValue.Id, board.ReturnValue.Id));
            if (leaveRes.ErrorMessage != null)
                return $"SUCCESS - UnsuccessfulLeaveBoardTest Sucsess, Json rsponse was not null,null with error message {leaveRes.ErrorMessage}";

            return $"FAIL - UnsuccessfulLeaveBoardTest Failed, Json rsponse was null,null for ownerId {owner.ReturnValue.Id} and boardId {board.ReturnValue.Id}";
        }



        /// <summary>
        /// Tests successful transfer of board ownership to another user.
        /// It registers an owner and a user, creates a board, has the user join, transfers ownership, and expects success.
        /// </summary>
        /// <param name="us">UserService instance used to register users.</param>
        /// <param name="bs">BoardService instance used to add, join, and transfer boards.</param>
        /// <returns>A string indicating success or failure of the test.</returns>
        public static string SuccessfullTransferBoard(UserService us, BoardService bs)
        {
            Response<UserSL> owner = JsonSerializer.Deserialize<Response<UserSL>>(us.Register("SuccessfullTransferBoardOwner@mail.com", pass));
            if (owner.ErrorMessage != null)
                return $"Error in SuccessfullTransferBoard in Creation of owner UserSL with attributes SuccessfullTransferBoardOwner@mail.com, {pass}. with error message: {owner.ErrorMessage}";

            Response<UserSL> user = JsonSerializer.Deserialize<Response<UserSL>>(us.Register("SuccessfullTransferBoardUser@mail.com", pass));
            if (user.ErrorMessage != null)
                return $"Error in SuccessfullTransferBoard in Creation of UserSL with attributes SuccessfullTransferBoardUser@mail.com, {pass}. with error message: {user.ErrorMessage}";

            Response<BoardSL> ownerBoard = JsonSerializer.Deserialize<Response<BoardSL>>(bs.AddBoard(owner.ReturnValue.Id, "ValidBoardName"));
            if (ownerBoard.ErrorMessage != null)
                return $"Error in SuccessfullTransferBoard in Creation of BoardSL with attributes {owner.ReturnValue.Id}, ValidBoardName. with error message: {ownerBoard.ErrorMessage}";

            Response<Object> joinRes = JsonSerializer.Deserialize<Response<Object>>(bs.JoinBoard(user.ReturnValue.Id, ownerBoard.ReturnValue.Id));
            if (joinRes.ErrorMessage != null)
                return $"Error in SuccessfullTransferBoard in joining a board with attributes {user.ReturnValue.Id}, ValidBoardName. with error message: {joinRes.ErrorMessage}";

            Response<Object> transferRes = JsonSerializer.Deserialize<Response<Object>>(bs.TransferBoard(owner.ReturnValue.Id, user.ReturnValue.Id, ownerBoard.ReturnValue.Id));
            if (transferRes.ErrorMessage != null)
                return $"FAILED - SuccessfullTransferBoard Failed - with attributes {owner.ReturnValue.Id}, {user.ReturnValue.Id}, ValidBoardName. with error message: {transferRes.ErrorMessage}";

            return $"SUCCESS - SuccessfullTransferBoard Succsesseeded, Json response was not null, for ownerId {owner.ReturnValue.Id}, userId {user.ReturnValue.Id} and boardId {ownerBoard.ReturnValue.Id} ";

        }



        /// <summary>
        /// Tests that transferring board ownership without user membership is unsuccessful.
        /// It registers an owner and a non-member user, creates a board, attempts a transfer, and expects failure.
        /// </summary>
        /// <param name="us">UserService instance used to register users.</param>
        /// <param name="bs">BoardService instance used to add and transfer boards.</param>
        /// <returns>A string indicating success or failure of the test.</returns>
        public static string UnsuccessfulTransferBoardTest(UserService us, BoardService bs)
        {
            Response<UserSL> owner = JsonSerializer.Deserialize<Response<UserSL>>(us.Register("UnsuccessfulTransferBoardTestOwner@mail.com", pass));
            if (owner.ErrorMessage != null)
                return $"Error in UnsuccessfulTransferBoardTest in Creation of owner UserSL with attributes UnsuccessfulTransferBoardTestOwner@mail.com, {pass}. with error message: {owner.ErrorMessage}";

            Response<UserSL> user = JsonSerializer.Deserialize<Response<UserSL>>(us.Register("UnsuccessfulTransferBoardTestUser@mail.com", pass));
            if (user.ErrorMessage != null)
                return $"Error in UnsuccessfulTransferBoardTest in Creation of user UserSL with attributes UnsuccessfulTransferBoardTestUser@mail.com, {pass}. with error message: {user.ErrorMessage}";

            Response<BoardSL> board = JsonSerializer.Deserialize<Response<BoardSL>>(bs.AddBoard(owner.ReturnValue.Id, "ValidBoardName"));
            if (board.ErrorMessage != null)
                return $"Error in UnsuccessfulTransferBoardTest in Creation of BoardSL with attributes {owner.ReturnValue.Id}, ValidBoardName. with error message: {board.ErrorMessage}";

            Response<object> transferRes = JsonSerializer.Deserialize<Response<object>>(bs.TransferBoard(owner.ReturnValue.Id, user.ReturnValue.Id, board.ReturnValue.Id));
            if (transferRes.ErrorMessage != null)
                return $"SUCCESS - UnsuccessfulTransferBoardTest Sucsess, userId {user.ReturnValue.Id} failed to take ownership of boardId {board.ReturnValue.Id}, with error message {transferRes.ErrorMessage}";

            return $"FAIL - UnsuccessfulTransferBoardTest Failed, userId {user.ReturnValue.Id} managed to take ownership of boardId {board.ReturnValue.Id}";
        }
    }
}
