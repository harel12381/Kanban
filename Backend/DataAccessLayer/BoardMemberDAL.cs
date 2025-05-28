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
        public void Save()
        {
            Log.Info($"Saving BoardMemberDAL with BoardId: {BoardId}, UserId: {UserId}");
            if (isPersistent)
            {
                Log.Warn("Attempted to save an already persistent BoardMemberDAL.");
                throw new InvalidOperationException("This BoardMemberDAL instance is already persistent and cannot be saved again.");
            }
            controller.Insert(this);
            isPersistent = true;
            Log.Info("BoardMemberDAL saved successfully.");
        }

        /// <summary>
        /// Removes this object from the data store.
        /// </summary>
        public void Delete()
        {
            Log.Info($"Deleting BoardMemberDAL with BoardId: {BoardId}, UserId: {UserId}");
            if (!isPersistent)
            {
                Log.Warn("Attempted to delete a non-persistent BoardMemberDAL.");
                throw new InvalidOperationException("This BoardMemberDAL instance is not persistent and cannot be deleted.");
            }
            controller.Delete(this);
            isPersistent = false;
            Log.Info("BoardMemberDAL deleted successfully.");
            return true;
        }
    }
}
