using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Cross_Cutting;
using IntroSE.Kanban.Backend.DataAccessLayer;
using log4net;

namespace IntroSE.Kanban.Backend.BusinessLayer.Board
{
    /// <summary>
    /// Facade responsible for all board‑related operations that originate from the Service‑Layer.
    /// It aggregates every <see cref="BoardBL"/> belonging to a user, validates that the caller is logged‑in
    /// via <see cref="AuthFacade"/>, and delegates the actual work to the underlying business objects.
    /// </summary>
    internal class BoardFacade
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private Dictionary<long, List<long>> userBoards;
        private Dictionary<long, BoardBL> boards;
        private AuthFacade authFac;
        private long nextID;

        private readonly BoardController dtoBoard = new BoardController();
        private readonly BoardMemberController dtoBoardMember = new BoardMemberController();

        /// <summary>
        /// Initializes a new instance of the <see cref="BoardFacade"/> class.
        /// </summary>
        /// <param name="authFac">Shared authentication component used to verify user login status.</param>
        public BoardFacade(AuthFacade authFac)
        {
            userBoards = new Dictionary<long, List<long>>();
            boards = new Dictionary<long, BoardBL>();
            this.authFac = authFac;
            nextID = 0;
            Log.Info("BoardFacade created successfully.");
        }

        private void UserExceptionCheck(long uid)
        {
            if (!authFac.IsLoggedIn(uid))
            {
                Log.Error($"Critical error: User with id {uid} isn't logged in.");
                throw new InvalidOperationException("User isn't logged in");
            }
        }

        /// <summary>
        /// Creates a new board for the given user.
        /// </summary>
        /// <param name="uid">Identifier of the owning user (must be logged‑in).</param>
        /// <param name="name">Case‑insensitive board name. Must be unique per user.</param>
        /// <returns>The newly created <see cref="BoardBL"/>.</returns>
        /// <exception cref="InvalidOperationException">User is not logged‑in.</exception>
        /// <exception cref="ArgumentException">Board name already exists for this user.</exception>
        public BoardBL AddBoard(long uid, string name)
        {
            if (!authFac.IsLoggedIn(uid))
            {
                Log.Error($"Critical error: User with id {uid} isn't logged in.");
                throw new InvalidOperationException("User isn't logged in");
            }
            if (!userBoards.ContainsKey(uid))
            {
                Log.Info($"User with id {uid} adding board for the first time, did not have boardID list - created a new one.");
                userBoards[uid] = new List<long>();
            }
            else
                foreach (long boardId in userBoards[uid])
                    if (boards[boardId].Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                    {
                        Log.Error($"Critical error: User with id {uid} tried to add a board with an existing name {name}.");
                        throw new ArgumentException("Board name already exists for this user");
                    }

            BoardBL newBoard = new BoardBL(nextID, uid, name);
            boards[nextID++] = newBoard;
            userBoards[uid].Add(newBoard.Id);
            Log.Info($"User with id {uid} added a new board with id {newBoard.Id} and name {name}.");

            return newBoard;
        }

        /// <summary>
        /// Deletes a specific board owned by the user.
        /// </summary>
        /// <param name="uid">User identifier (must be logged‑in).</param>
        /// <param name="bid">Board identifier to delete.</param>
        /// <exception cref="InvalidOperationException">Board does not exist or user not logged‑in.</exception>
        public void DelBoard(long uid, long bid)
        {
            UserExceptionCheck(uid);
            if (!boards.ContainsKey(bid))
            {
                Log.Error($"Critical error: User with id {uid} does not have board with id {bid}.");
                throw new InvalidOperationException("User does not have such board");
            }
            boards[bid].Delete(uid); // this will throw if the user is not the owner
            boards.Remove(bid);
            dtoBoardMember.DeleteAll(bid);
            Log.Info($"User with id {uid} deleted board with id {bid}.");
        }

        /// <summary>
        /// Lists all boards that the user is part of.
        /// </summary>
        /// <param name="uid">User identifier (must be logged‑in).</param>
        /// <returns>A dictionary mapping board IDs to <see cref="BoardBL"/> instances.</returns>
        /// <exception cref="InvalidOperationException">User is not logged‑in or has no boards.</exception>
        public Dictionary<long, BoardBL> ListBoards(long uid)
        {
            Dictionary<long, BoardBL> boardList = new Dictionary<long, BoardBL>();
            UserExceptionCheck(uid);
            foreach (long bid in userBoards[uid])
                boardList[bid] = boards[bid];

            Log.Info($"User with id {uid} listed all boards.");
            return boardList;
        }

        /// <summary>
        /// Retrieves a specific board.
        /// </summary>
        /// <param name="uid">User identifier (must be logged‑in).</param>
        /// <param name="bid">Board identifier.</param>
        /// <returns>The requested <see cref="BoardBL"/>.</returns>
        /// <exception cref="InvalidOperationException">Board not found or user not logged‑in.</exception>
        public BoardBL GetBoard(long uid, long bid)
        {
            UserExceptionCheck(uid); // only check if user is logged in
            if (!boards.ContainsKey(bid))
            {
                Log.Error($"Critical error: there is no such board with Id {bid}.");
                throw new InvalidOperationException($"there is no such board with Id{bid}");
            }
            Log.Info($"User with id {uid} got board with id {bid}.");
            return boards[bid];
        }

        /// <summary>
        /// Retrieves a specific board.
        /// </summary>
        /// <param name="bid">Board identifier.</param>
        /// <returns>The requested <see cref="BoardBL"/>.</returns>
        /// <exception cref="InvalidOperationException">Board not found or user not logged‑in.</exception>
        public BoardBL GetBoard(long bid)
        {
            if (!boards.ContainsKey(bid))
            {
                Log.Error($"Critical error: there is no such board with Id {bid}.");
                throw new InvalidOperationException($"there is no such board with Id{bid}");
            }
            Log.Info($"got board with id {bid}.");
            return boards[bid];
        }


        /// <summary>
        /// Looks up a board ID by its name for a particular user.
        /// </summary>
        /// <param name="userID">User identifier (must be logged‑in).</param>
        /// <param name="name">Board name.</param>
        /// <returns>The board's unique identifier.</returns>
        /// <exception cref="InvalidOperationException">No board with that name exists.</exception>
        public long GetBoardId(long userID, string name)
        {
            UserExceptionCheck(userID);
            if (!userBoards.ContainsKey(userID))
            {
                Log.Error($"Critical error: User with id {userID} does not have any boards.");
                throw new InvalidOperationException("User does not have any boards");
            }
            else
                foreach (long boardId in userBoards[userID])
                    if (boards[boardId].Name == name)
                    {
                        Log.Info($"User with id {userID} got the ID {boardId} of the board with name {name}.");
                        return boardId;
                    }

            Log.Error($"Critical error: User with id {userID} does not have board with name {name}.");
            throw new InvalidOperationException("User does not have such board");
        }


        /// <summary>
        /// Looks up a board ID by its name for a particular user.
        /// </summary>
        /// <param name="name">Board name.</param>
        /// <returns>The board's unique identifier.</returns>
        /// <exception cref="InvalidOperationException">No board with that name exists.</exception>
        public long GetBoardId(string name)
        {
            foreach (long board in boards.Keys)
                if (boards[board].Name == name)
                {
                    Log.Info($"{board} of the board with name {name}.");
                    return board;
                }

            Log.Error($"there is no board with name {name}.");
            throw new InvalidOperationException($"there is no board with name {name}.");
        }

        /// <summary>
        /// Adds a new task to the Backlog column of a given board.
        /// </summary>
        /// <param name="uid">User identifier (must be logged‑in).</param>
        /// <param name="bid">Board identifier.</param>
        /// <param name="title">Task title.</param>
        /// <param name="desc">Task description.</param>
        /// <param name="dueDate">Task due date.</param>
        /// <returns>The created <see cref="TaskBL"/>.</returns>
        public TaskBL AddTask(long uid, long bid, String title, String desc, DateTime dueDate)
        {
            return GetBoard(uid, bid).AddTask(uid, title, desc, dueDate);
        }

        /// <summary>
        /// Deletes a task from a specified board.
        /// </summary>
        /// <param name="uid">User identifier (must be logged‑in).</param>
        /// <param name="bid">Board identifier.</param>
        /// <param name="tid">Task identifier.</param>
        public void DelTask(long uid, long bid, long tid)
        {
            GetBoard(uid, bid).DelTask(uid, tid);
        }

        /// <summary>
        /// Edits the core fields of a task.
        /// </summary>
        /// <param name="uid">User identifier (must be logged‑in).</param>
        /// <param name="bid">Board identifier.</param>
        /// <param name="tid">Task identifier.</param>
        /// <param name="dueDate">New due date.</param>
        /// <param name="title">New title.</param>
        /// <param name="desc">New description.</param>
        /// <returns>The updated <see cref="TaskBL"/>.</returns>
        public TaskBL EditTask(long uid, long bid, long tid, DateTime dueDate, String title, String desc)
        {
            return GetBoard(uid, bid).EditTask(uid, tid, dueDate, title, desc);
        }

        /// <summary>
        /// Moves a task forward one column.
        /// </summary>
        /// <param name="uid">User identifier (must be logged‑in).</param>
        /// <param name="bid">Board identifier.</param>
        /// <param name="tid">Task identifier.</param>
        public void ProgressTask(long uid, long bid, long tid)
        {
            GetBoard(uid, bid).ProgressTask(uid, tid);
        }


        /// <summary>
        /// Retrieves a single task from a board.
        /// </summary>
        /// <param name="uid">User identifier (must be logged‑in).</param>
        /// <param name="bid">Board identifier.</param>
        /// <param name="tid">Task identifier.</param>
        /// <returns>The requested <see cref="TaskBL"/>.</returns>
        public TaskBL GetTask(long uid, long bid, long tid)
        {
            return GetBoard(uid, bid).GetTask(uid, tid);
        }

        /// <summary>
        /// Gets the maximum number of tasks allowed in a column.
        /// </summary>
        /// <param name="uid">User identifier (must be logged‑in).</param>
        /// <param name="bid">Board identifier.</param>
        /// <param name="col">Column ordinal (0‑2).</param>
        public int GetColLimit(long uid, long bid, int col)
        {
            return GetBoard(uid, bid).GetColLimit(uid, col);
        }


        /// <summary>
        /// Sets the maximum number of tasks allowed in a column.
        /// </summary>
        /// <param name="uid">User identifier (must be logged‑in).</param>
        /// <param name="bid">Board identifier.</param>
        /// <param name="col">Column ordinal (0‑2).</param>
        /// <param name="limit">New limit (‑1 for unlimited).</param>
        public void SetColLimit(long uid, long bid, int col, int limit)
        {
            GetBoard(uid, bid).SetColLimit(uid, col, limit);
        }

        /// <summary>
        /// Returns every task that is currently in the In‑Progress column (1) across all of the user's boards.
        /// </summary>
        /// <param name="uid">User identifier (must be logged‑in).</param>
        /// <returns>Linked list of tasks in progress.</returns>
        public LinkedList<TaskBL> GetAllInProgress(long uid)
        {
            UserExceptionCheck(uid);
            LinkedList<TaskBL> list = new LinkedList<TaskBL>();
            foreach (long bid in userBoards[uid])
                if (boards[bid].ListBoardCol(uid, BoardBL.INPROGRES_COLUMN).Count != 0)
                    foreach (TaskBL task in boards[bid].ListBoardCol(uid, BoardBL.INPROGRES_COLUMN).Values)
                        list.AddLast(task);

            Log.Info($"User with id {uid} listed all tasks in progress.");
            return list;
        }

        /// <summary>
        /// Lists the tasks in a specific column of a board.
        /// </summary>
        /// <param name="uid">User identifier (must be logged‑in).</param>
        /// <param name="bid">Board identifier.</param>
        /// <param name="col">Column ordinal (0‑2).</param>
        /// <returns>Dictionary mapping task IDs to tasks.</returns>
        public Dictionary<long, TaskBL> ListBoardCol(long uid, long bid, int col)
        {
            return GetBoard(uid, bid).ListBoardCol(uid, col);
        }

        /// <summary>
        /// Allows a user to join an existing board that they do not own.
        /// </summary>
        /// <param name="uid">the user Id</param>
        /// <param name="bid">the required board Id</param>
        /// <exception cref="InvalidOperationException"></exception>
        public void JoinBoard(long uid, long bid)
        {
            UserExceptionCheck(uid);
            if (!boards.ContainsKey(bid))
            {
                Log.Error($"Critical error: User with id {uid} tried to join a board that does not exist.");
                throw new InvalidOperationException("Board does not exist");
            }
            if (boards[bid].OwnerID == uid)
            {
                Log.Error($"Critical error: User with id {uid} tried to join their own board.");
                throw new InvalidOperationException("User cannot join their own board");
            }
            if (!userBoards.ContainsKey(uid))
            {
                Log.Info($"User with id {uid} joining board for the first time, did not have boardID list - created a new one.");
                userBoards[uid] = new List<long>();
            }
            else if (userBoards[uid].Contains(bid))
            {
                Log.Error($"Critical error: User with id {uid} tried to join a board they are already part of.");
                throw new InvalidOperationException("User is already part of this board");
            }
            foreach (long boardId in userBoards[uid])
            {
                if (boards[boardId].Name.Equals(boards[bid].Name, StringComparison.OrdinalIgnoreCase))
                {
                    Log.Error($"Critical error: User with id {uid} tried to join a board with a name that already exists in their boards.");
                    throw new InvalidOperationException("User already has a board with this name");
                }
            }
            boards[bid].JoinBoard(uid);
            userBoards[uid].Add(bid);
            dtoBoardMember.Insert(new BoardMemberDAL(bid, uid));
            Log.Info($"User with id {uid} joined board with id {bid}.");
        }


        /// <summary>
        /// Allows a user to leave a board that they are part of, provided they are not the owner.
        /// </summary>
        /// <param name="uid">the user Id</param>
        /// <param name="bid">the board Id</param>
        /// <exception cref="InvalidOperationException"></exception>
        public void LeaveBoard(long uid, long bid)
        {
            UserExceptionCheck(uid);
            if (!boards.ContainsKey(bid))
            {
                Log.Error($"Critical error: User with id {uid} tried to leave a board that does not exist.");
                throw new InvalidOperationException("Board does not exist");
            }
            if (boards[bid].OwnerID == uid)
            {
                Log.Error($"Critical error: User with id {uid} tried to leave their own board.");
                throw new InvalidOperationException("User cannot leave their own board");
            }
            if (!userBoards.ContainsKey(uid) || !userBoards[uid].Contains(bid))
            {
                Log.Error($"Critical error: User with id {uid} tried to leave a board they are not part of.");
                throw new InvalidOperationException("User is not part of this board");
            }
            boards[bid].LeaveBoard(uid);
            userBoards[uid].Remove(bid);
            dtoBoardMember.Delete(new BoardMemberDAL(bid, uid));
            Log.Info($"User with id {uid} left board with id {bid}.");
        }

        /// <summary>
        /// Retrieves the IDs of all boards owned by a specific user.
        /// </summary>
        /// <param name="uid">the user Id</param>
        /// <returns> a long array with the user's board Ids</returns>
        /// <exception cref="InvalidOperationException"></exception>
        public long[] GetUserBoardsIds(long uid)
        {
            if (!userBoards.ContainsKey(uid))
            {
                Log.Error($"Critical error: User with id {uid} does not have any boards.");
                return new long[0]; // Return an empty array if the user has no boards
            }
            long[] boardIds = userBoards[uid].ToArray();
            Log.Info($"User with id {uid} retrieved their board IDs.");
            return boardIds;
        }

        /// <summary>
        /// Transfers ownership of a board to another user that is in the same board.
        /// </summary>
        /// <param name="ownerID">The owner Id of the board</param>
        /// <param name="recieverId">The reciever Id of the board (must be a member in the board)</param>
        /// <param name="bid"></param>
        /// <exception cref="InvalidOperationException"></exception>
        public void TransferBoard(long ownerID, long recieverId, long bid)
        {
            UserExceptionCheck(ownerID);
            if (!boards.ContainsKey(bid))
            {
                Log.Error($"Critical error: User with id {ownerID} tried to transfer a board that does not exist.");
                throw new InvalidOperationException("Board does not exist");
            }
            if (!userBoards.ContainsKey(recieverId))
            {
                Log.Error($"Critical error: User with id {recieverId} does not have any boards and specificaly not in the reqired board.");
                throw new InvalidOperationException("User does not have any boards and not part of said board.");
            }
            boards[bid].TransferBoard(ownerID, recieverId);
        }
        /// Assigns a task to another user.
        /// </summary>
        /// <param name="assignerID">The assigner user Id</param>
        /// <param name="assigneeId">The assignee user Id</param>
        /// <param name="bid">The board Id</param>
        /// <param name="tid">the Task Id</param>
        public void AssignTask(long assignerID, long assigneeId, long bid, long tid)
        {
            GetBoard(assignerID, bid).AssignTask(assignerID, assigneeId, tid);
        }

        /// <summary>
        /// Loads all boards from the database into the in‑memory representation.
        /// </summary>
        public void LoadAllBoards()
        {
            Log.Info("Loading all boards from the database.");
            foreach (BoardDAL board in dtoBoard.SelectAll())
            {
                BoardBL ret = new BoardBL(board);
                ret.LoadAllTasks();
                boards[board.Id] = ret;
                LoadBoardMembers(board.Id);
            }
            Log.Info("All boards loaded successfully.");
        }

        /// <summary>
        /// private function
        /// Loads all members of a specific board into the in‑memory representation.
        /// </summary>
        /// <param name="boardId"></param>
        private void LoadBoardMembers(long boardId)
        {
            foreach (BoardMemberDAL member in dtoBoardMember.SelectAllInBoard(boardId))
            {
                if (!userBoards.ContainsKey(member.UserId))
                {
                    userBoards[member.UserId] = new List<long>();
                }
                userBoards[member.UserId].Add(boardId);
                boards[boardId].Members.Add(member.UserId);
            }

        }

        /// <summary>
        /// Deletes all boards and their associated data from the database and in‑memory representation.
        /// </summary>
        public void DeleteData()
        {
            TaskController taskController = new TaskController();
            ColumnController columnController = new ColumnController();
            TaskColumnController taskColumnController = new TaskColumnController();

            Log.Info("Deleting all boards from the database.");
            boards.Clear();
            userBoards.Clear();
            nextID = 0;
            dtoBoard.DeleteAllData();
            dtoBoardMember.DeleteAllData();
            taskController.DeleteAllData();
            columnController.DeleteAllData();
            taskColumnController.DeleteAllData();
            Log.Info("All boards deleted successfully.");

        }
    }
}
