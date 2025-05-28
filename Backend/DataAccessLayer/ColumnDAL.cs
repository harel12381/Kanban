using System;
using System.Reflection;
using log4net;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class ColumnDAL
    {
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
    }
}

