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

        public bool IsPersisted { get; set; } = false;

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
            if (IsPersisted)
            {
                Log.Warn("Attempted to save an already persistent BoardMemberDAL.");
                throw new InvalidOperationException("This BoardMemberDAL instance is already persistent and cannot be saved again.");
            }
            if(controller.Insert(this))
            {
                Log.Info("BoardMemberDAL saved successfully.");
                IsPersisted = true;
            }
            else
            {
                Log.Error("Failed to save BoardMemberDAL.");
                throw new InvalidOperationException("Failed to save the BoardMemberDAL instance to the data store.");
            }
        }


        /// <summary>
        /// Removes this object from the data store.
        /// </summary>
        public void Delete()
        {
            Log.Info($"Deleting BoardMemberDAL with BoardId: {BoardId}, UserId: {UserId}");
            if (!IsPersisted)
            {
                Log.Warn("Attempted to delete a non-persistent BoardMemberDAL.");
                throw new InvalidOperationException("This BoardMemberDAL instance is not persistent and cannot be deleted.");
            }
            if(controller.Delete(this))
            {
                Log.Info("BoardMemberDAL deleted successfully.");
                IsPersisted = false;
            }
            else
            {
                Log.Error("Failed to delete BoardMemberDAL.");
                throw new InvalidOperationException("Failed to delete the BoardMemberDAL instance from the data store.");
            }
        }
    }
}
