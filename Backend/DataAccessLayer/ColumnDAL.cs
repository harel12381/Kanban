using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using log4net;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class ColumnDAL
    {
        public const string ColumnNameBoardId = "BoardId";
        public const string ColomnNameTitle = "Title";
        public const string ColomnNameLimit = "Limit";

        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private readonly ColumnController _controller = new ColumnController();
        private bool isPersisted = false;

        private int boardId;
        private int limit;
        private string title;

        /// <summary>
        /// Constructs a new ColumnDAL instance.
        /// </summary>
        /// <param name="boardId">The board identifier.</param>
        /// <param name="title">The column title.</param>
        /// <param name="limit">The column limit.</param>
        public ColumnDAL(int boardId, string title, int limit)
        {
            BoardId = boardId;
            Title = title;
            Limit = limit;
        }


        /// <summary>
        /// The board identifier that this column belongs to.
        /// </summary>
        public int BoardId { get => boardId; private set => boardId = value; }

        /// <summary>
        /// The column's title (state name).
        /// When persisted, updates in the database.
        /// </summary>
        public string Title
        {
            get => title;
            set
            {
                if (isPersisted)
                {
                    Log.Info($"Updating Title for Column [Board={BoardId}, Title={title}] -> '{value}'");
                    _controller.Update(this);
                }
                title = value;
            }
        }

        /// <summary>
        /// The limit for this column.
        /// When persisted, updates in the database.
        /// </summary>
        public int Limit
        {
            get => limit;
            set
            {
                if (isPersisted)
                {
                    Log.Info($"Updating Limit for Column [Board={BoardId}, Title={Title}]: {limit} -> {value}");
                    _controller.Update(this);
                }
                limit = value;
            }
        }

        /// <summary>
        /// Persists this column to the database if not already persisted.
        /// </summary>
        public void Save()
        {
            if (isPersisted)
            {
                Log.Error($"Critical error: Attempt to insert already persisted column [Board={BoardId}, Title={Title}].");
                throw new InvalidOperationException($"Column [Board={BoardId}, Title={Title}] is already persisted.");
            }

            Log.Info($"Inserting Column [Board={BoardId}, Title={Title}, Limit={Limit}].");
            _controller.Insert(this);
            isPersisted = true;
        }

        /// <summary>
        /// Deletes this column from the database if persisted.
        /// </summary>
        public void Delete()
        {
            if (!isPersisted) 
            {
                Log.Error($"Critical error: Attempt to delete non-persisted column [Board={BoardId}, Title={Title}].");
                throw new InvalidOperationException($"Column [Board={BoardId}, Title={Title}] is not persisted.");
            }

            Log.Info($"Deleting Column [Board={BoardId}, Title={Title}].");
            _controller.Remove(BoardId, Title);
            isPersisted = false;
        }
    }
}

