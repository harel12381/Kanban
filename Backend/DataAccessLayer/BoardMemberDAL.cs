using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using log4net;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class BoardMemberDAL
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// Holds the name of the Board ID column.
        /// </summary>
        public static readonly string BoardIdColumnName = "BoardID";

        /// <summary>
        /// Holds the name of the User ID column.
        /// </summary>
        public static readonly string UserIdColumnName = "UserID";

        private readonly BoardMemberController controller = new BoardMemberController();
        private long boardId;
        private long userId;

        private bool isPersistent = false;

        /// <summary>
        /// The Board Id of the board
        /// </summary>
        public long BoardId { get => boardId; private set => boardId = value; }
        /// <summary>
        /// The User Id of the user
        /// </summary>
        public long UserId { get => userId; private set => userId = value; }

        /// <summary>
        /// Initializes a new instance of the <see cref="BoardMemberDAL"/> class.
        /// </summary>
        /// <param name="boardId">Unique identifier of the board.</param>
        /// <param name="userId">Unique identifier of the user.</param>
        public BoardMemberDAL(long boardId, long userId)
        {
            Log.Info($"Creating BoardMemberDAL with BoardId: {boardId}, UserId: {userId}");
            BoardId = boardId;
            UserId = userId;
        }

        /// <summary>
        /// Persists this object to the data store.
        /// </summary>
        /// <returns>True if the save is successful; otherwise, false.</returns>
        public bool Save()
        {
            Log.Info($"Saving BoardMemberDAL with BoardId: {BoardId}, UserId: {UserId}");
            if (isPersistent)
            {
                Log.Warn("Attempted to save an already persistent BoardMemberDAL.");
                return false;
            }
            controller.Insert(this);
            isPersistent = true;
            Log.Info("BoardMemberDAL saved successfully.");
            return true;
        }

        /// <summary>
        /// Removes this object from the data store.
        /// </summary>
        /// <returns>True if the deletion is successful; otherwise, false.</returns>
        public bool Delete()
        {
            Log.Info($"Deleting BoardMemberDAL with BoardId: {BoardId}, UserId: {UserId}");
            if (!isPersistent)
            {
                Log.Warn("Attempted to delete a non-persistent BoardMemberDAL.");
                return false;
            }
            controller.Delete(this);
            isPersistent = false;
            Log.Info("BoardMemberDAL deleted successfully.");
            return true;
        }
    }
}
