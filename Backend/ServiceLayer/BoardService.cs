using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using IntroSE.Kanban.Backend.BusinessLayer.Board;
using log4net;
using System.Reflection;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    /// <summary>
    /// Service‑layer wrapper that exposes board operations to the presentation/API tier.
    /// Each method wraps the corresponding <see cref="BoardFacade"/> call and serializes the result
    /// into the standard <see cref="Response{T}"/> envelope required by the SoftEng project spec.
    /// </summary>
    public class BoardService
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private BoardFacade boards;

        /// <summary>
        /// Initializes a new instance of the <see cref="BoardService"/> class.
        /// </summary>
        /// <param name="boards">Shared <see cref="BoardFacade"/> used to execute business logic.</param>
        internal BoardService(BoardFacade boards)
        {
            this.boards = boards;
            Log.Info($"BoardService Initilized");
        }

        /// <summary>
        /// Creates a new board for the specified user and returns it as a <see cref="BoardSL"/> DTO.
        /// </summary>
        /// <param name="userID">User identifier (must be logged‑in).</param>
        /// <param name="name">Desired board name.</param>
        /// <returns>JSON‑encoded <see cref="Response{T}"/> containing the created board or an error.</returns>
        public string AddBoard(long userID, string name) 
        {
            BoardSL newBoard;
            try
            {
                newBoard = new BoardSL(boards.AddBoard(userID, name));
            }
            catch(Exception e)
            {
                Log.Error($"Critical error: Creation of board  with name {name} for user-ID {userID} failed, with error {e.Message}");
                return JsonSerializer.Serialize(new Response<BoardSL>(e.Message));
            }
            return JsonSerializer.Serialize(new Response<BoardSL>(newBoard));
        }

        /// <summary>
        /// Retrieves a single board.
        /// </summary>
        /// <param name="userID">User identifier.</param>
        /// <param name="boardID">Board identifier.</param>
        /// <returns>JSON <see cref="Response{T}"/> with <see cref="BoardSL"/> or an error.</returns>
        public string GetBoard(long userID, long boardID)
        {
            BoardSL ret;
            try
            {
                ret = new BoardSL(boards.GetBoard(userID, boardID));
            }
            catch (Exception e)
            {
                return JsonSerializer.Serialize(new Response<BoardSL>(e.Message));
            }
            return JsonSerializer.Serialize(new Response<BoardSL>(ret));
        }

        /// <summary>
        /// Retrieves a single board.
        /// </summary>
        /// <param name="boardID">Board identifier.</param>
        /// <returns>JSON <see cref="Response{T}"/> with <see cref="BoardSL"/> or an error.</returns>
        public string GetBoard(long boardID)
        {
            BoardSL ret;
            try
            {
                ret = new BoardSL(boards.GetBoard(boardID));
            }
            catch (Exception e)
            {
                return JsonSerializer.Serialize(new Response<BoardSL>(e.Message));
            }
            return JsonSerializer.Serialize(new Response<BoardSL>(ret));
        }

        /// <summary>
        /// Deletes a board.
        /// </summary>
        /// <param name="userID">User identifier.</param>
        /// <param name="boardID">Board identifier.</param>
        /// <returns>Empty JSON response on success, or error.</returns>
        public string DelBoard(long userID, long boardID) 
        {
            try
            {
                boards.DelBoard(userID, boardID);
            }
            catch (Exception e)
            {
                return JsonSerializer.Serialize(new Response<object>(e.Message));
            }
            return JsonSerializer.Serialize(new Response<object>());
        }

        /// <summary>
        /// Lists all boards belonging to a user.
        /// </summary>
        /// <param name="userID">User identifier.</param>
        /// <returns>JSON response containing a dictionary of board IDs to <see cref="BoardSL"/>.</returns>
        public string ListBoards(long userID)
        {
            Dictionary<long, BoardSL> userBoards = new Dictionary<long, BoardSL>();
            try
            {
                foreach (BoardBL bl in boards.ListBoards(userID).Values)
                {
                    userBoards[bl.Id] = new BoardSL(bl);
                }
            }
            catch (Exception e)
            {
                return JsonSerializer.Serialize(new Response<Dictionary<long, BoardSL>>(e.Message));
            }

            return JsonSerializer.Serialize(new Response<Dictionary<long, BoardSL>>(userBoards));
        }



        /// <summary>
        /// Gets the task‑limit for a specific column in a board.
        /// </summary>
        /// <param name="userID">User identifier.</param>
        /// <param name="boardID">Board identifier.</param>
        /// <param name="col">Column ordinal (0‑2).</param>
        /// <returns>JSON <see cref="Response{T}"/> with <see cref="int"/> or an error.</returns>
        public string GetLimitCol(long userID, long boardID, int col)
        {
            int lim;
            try
            {
                lim = boards.GetColLimit(userID, boardID, col);
                return JsonSerializer.Serialize(new Response<int>(lim));
            }
            catch (Exception e)
            {
                return JsonSerializer.Serialize(new Response<int>(e.Message));
            }
        }



        /// <summary>
        /// Sets the task‑limit for a specific column in a board.
        /// </summary>
        /// <param name="userID">User identifier.</param>
        /// <param name="boardID">Board identifier.</param>
        /// <param name="col">Column ordinal (0‑2).</param>
        /// <param name="limit">New limit (‑1 for unlimited).</param>
        /// <returns>Empty JSON response on success, or error.</returns>
        public string SetLimitCol(long userID, long boardID, int col, int limit)
        {
            try
            {
                boards.SetColLimit(userID, boardID, col, limit);
                return JsonSerializer.Serialize(new Response<object>());
            }
            catch (Exception e)
            {
                return JsonSerializer.Serialize(new Response<object>(e.Message));
            }
        }

        /// <summary>
        /// Lists all tasks in a given column of a board.
        /// </summary>
        /// <param name="userID">User identifier.</param>
        /// <param name="boardID">Board identifier.</param>
        /// <param name="col">Column ordinal (0‑2).</param>
        /// <returns>JSON response containing a dictionary of task IDs to TaskSL DTOs.</returns>
        public string ListBoardCol(long userID, long boardID, int col) 
        {
            Dictionary<long, TaskSL> list = new ();
            try
            {
                foreach (TaskBL task in boards.ListBoardCol(userID, boardID, col).Values)
                    list[task.Id] = new TaskSL(task);
            }
            catch (Exception e)
            {
                return JsonSerializer.Serialize(new Response<Dictionary<long, TaskSL>>(e.Message));
            }
            return JsonSerializer.Serialize(new Response<Dictionary<long, TaskSL>>(list));
        }
        
        /// <summary>
        /// Returns a board's ID by its name.
        /// </summary>
        /// <param name="uid">User identifier.</param>
        /// <param name="boardName">Board name.</param>
        /// <returns>JSON response containing the board ID.</returns>
        public string GetBoardId(long uid, string boardName)
        {
            long boardId;
            try
            {
                boardId = boards.GetBoardId(uid,boardName);
            }
            catch (Exception ex)
            {
                return JsonSerializer.Serialize(new Response<long>(ex.Message));
            }
            return JsonSerializer.Serialize(new Response<long>(boardId));
        }

        /// <summary>
        /// Returns a board's ID by its name.
        /// </summary>
        /// <param name="boardName">Board name.</param>
        /// <returns>JSON response containing the board ID.</returns>
        public string GetBoardId(string boardName)
        {
            long boardId;
            try
            {
                boardId = boards.GetBoardId(boardName);
            }
            catch (Exception ex)
            {
                return JsonSerializer.Serialize(new Response<long>(ex.Message));
            }
            return JsonSerializer.Serialize(new Response<long>(boardId));
        }

        /// <summary>
        /// Retrieves a list of board IDs the specified user is a member of.
        /// </summary>
        /// <param name="uid">User identifier.</param>
        /// <returns>JSON response containing an array of board IDs.</returns>
        public string GetUserBoards(long uid)
        {
            long[] boardIDs;
            try
            {
                Dictionary<long, BoardBL> dict = boards.ListBoards(uid);
                boardIDs = dict.Keys.ToArray();
            }
            catch (Exception e)
            {
                Log.Error($"Critical error: Failed to get user: {uid} boards.");
                return JsonSerializer.Serialize(new Response<long[]>(e.Message));
            }
            Log.Info($"Successfully got all user: {uid} boards.");
            return JsonSerializer.Serialize(new Response<long[]> (boardIDs));
        }

        /// <summary>
        /// Adds the specified user to the specified board.
        /// </summary>
        /// <param name="uid">User identifier.</param>
        /// <param name="bid">Board identifier.</param>
        /// <returns>Empty JSON response on success, or error.</returns>
        public string JoinBoard(long uid, long bid)
        {
            try
            {
                boards.JoinBoard(uid, bid);
            }
            catch (Exception e)
            {
                Log.Error($"Critical error: Failed to join board {bid} for user: {uid}, with error message: {e.Message}");
                return JsonSerializer.Serialize(new Response<object>(e.Message));
            }
            Log.Info($"User: {uid} has successfully joined the board: {bid}");
            return JsonSerializer.Serialize(new Response<Object>());
        }

        /// <summary>
        /// Removes the specified user from the specified board.
        /// </summary>
        /// <param name="uid">User identifier.</param>
        /// <param name="bid">Board identifier.</param>
        /// <returns>Empty JSON response on success, or error.</returns>
        public string LeaveBoard(long uid, long bid)
        {
            try
            {
                boards.LeaveBoard(uid, bid);
            }
            catch (Exception e)
            {
                Log.Error($"Critical error: Failed to leave board {bid} for user: {uid}, with error message: {e.Message}");
                return JsonSerializer.Serialize(new Response<object>(e.Message));
            }
            Log.Info($"User: {uid} has successfully left the board: {bid}");
            return JsonSerializer.Serialize(new Response<Object>());
        }

        /// <summary>
        /// Transfers board ownership to the specified user.
        /// </summary>
        /// <param name="ownerId">Current owner's user ID.</param>
        /// <param name="uid">New owner's user ID.</param>
        /// <param name="bid">Board identifier.</param>
        /// <returns>Empty JSON response on success, or error.</returns>
        public string TransferBoard(long ownerId, long uid, long bid)
        {
            try
            {
                boards.TransferBoard(ownerId, uid, bid);
            }
            catch (Exception e)
            {
                Log.Error($"Critical error: Failed to tranfer board {bid} from user: {ownerId} to user: {uid}, with error message: {e.Message}");
                return JsonSerializer.Serialize(new Response<object>(e.Message));
            }
            Log.Info($"User: {ownerId} has successfully tranfered the board: {bid} to user: {uid}");
            return JsonSerializer.Serialize(new Response<Object>());
        }

    }
}
