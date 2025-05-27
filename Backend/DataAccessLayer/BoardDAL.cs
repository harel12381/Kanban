using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using log4net;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class BoardDAL
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public const string BoardIdColumnName = "ID";
        public const string OwnerIdColumnName = "ownerId";
        public const string NameColumnName = "name";
        public const string NextTaskIdColumnName = "nextTaskID";

        private readonly BoardController _controller = new BoardController();
        private bool _isPersisted = false;

        private long boardId;
        private long ownerId;
        private string name;
        private long nextTaskID;


        /// <summary>
        /// Gets the board's unique identifier.
        /// </summary>
        public long BoardID { get => boardId; private set => boardId = value; }

        /// <summary>
        /// Gets or sets the owner's user ID.
        /// </summary>
        public long OwnerID
        {
            get => ownerId;
            set
            {
                if (_isPersisted)
                {
                    Log.Info($"Updating OwnerID for Board {BoardID}: '{ownerId}' -> '{value}'");
                    _controller.TransferBoard(ownerId, value, boardId);
                }
                ownerId = value;
            }
        }

        /// <summary>
        /// Gets or sets the board's name.
        /// </summary>
        public string Name
        {
            get => name;
            set
            {
                if (_isPersisted)
                {
                    Log.Info($"Updating Name for Board {BoardID}: '{name}' -> '{value}'");
                    _controller.UpdateBoard(this);
                }
                name = value;
            }
        }

        /// <summary>
        /// Gets or sets the next task ID counter.
        /// </summary>
        public long NextTaskID
        { get => nextTaskID; private set => nextTaskID = value; }

        /// <summary>
        /// Persists the board to the database.
        /// </summary>
        public void Save()
        {
            if (_isPersisted)
            {
                Log.Warn($"Attempted to save board {BoardID} which is already persisted.");
                throw new InvalidOperationException($"Board {BoardID} is already persisted.");
            }

            Log.Info($"Saving board {BoardID} to database.");
            _controller.Insert(this);
            _isPersisted = true;
        }

        /// <summary>
        /// Removes the board from the database.
        /// </summary>
        public void Delete()
        {
            if (!_isPersisted)
            {
                Log.Warn($"Attempted to delete board {BoardID} which is not persisted.");
                throw new InvalidOperationException($"Board {BoardID} is not persisted.");
            }

            Log.Info($"Deleting board {BoardID} from database.");
            _controller.Remove(this);
            _isPersisted = false;
        }
    }
}
