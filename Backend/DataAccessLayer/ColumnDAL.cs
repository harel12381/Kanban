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
        public const string ColomnNameLimit = "LimitCol";

        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private readonly ColumnController _controller = new ColumnController();
        public bool IsPersisted { get; set; } = false;

        private long boardId;
        private int limit;
        private string title;

        /// <summary>
        /// Constructs a new ColumnDAL instance.
        /// </summary>
        /// <param name="boardId">The board identifier.</param>
        /// <param name="title">The column title.</param>
        /// <param name="limit">The column limit.</param>
        public ColumnDAL(long boardId, string title, int limit)
        {
            BoardId = boardId;
            Title = title;
            Limit = limit;
        }


        /// <summary>
        /// The board identifier that this column belongs to.
        /// </summary>
        public long BoardId { get => boardId; private set => boardId = value; }

        /// <summary>
        /// The column's title (state name).
        /// When persisted, updates in the database.
        /// </summary>
        public string Title { get => title; private set => title = value; }

        /// <summary>
        /// The limit for this column.
        /// When persisted, updates in the database.
        /// </summary>
        public int Limit
        {
            get => limit;
            set
            {
                int oldLimit = limit;
                limit = value;
                try
                {
                    if (IsPersisted)
                    {
                        Log.Info($"Updating Limit for Column [Board={BoardId}, Title={Title}]: {limit} -> {value}");
                        if (!_controller.Update(this))
                        {
                            Log.Error($"Failed to update limit for Column [Board={BoardId}, Title={Title}].");
                            throw new InvalidOperationException($"Failed to update limit for Column [Board={BoardId}, Title={Title}].");
                        }
                    }
                }
                catch (Exception)
                {
                    limit = oldLimit; // Revert to old limit on 
                    throw;
                }
            }
        }

        /// <summary>
        /// Persists this column to the database if not already persisted.
        /// </summary>
        public void Save()
        {
            if (IsPersisted)
            {
                Log.Error($"Critical error: Attempt to insert already persisted column [Board={BoardId}, Title={Title}].");
                throw new InvalidOperationException($"Column [Board={BoardId}, Title={Title}] is already persisted.");
            }

            Log.Info($"Inserting Column [Board={BoardId}, Title={Title}, Limit={Limit}].");
            if (_controller.Insert(this)) 
            {
                Log.Info("Column inserted successfully.");
                IsPersisted = true;
            }
            else
            {
                Log.Error("Failed to insert column into the database.");
                throw new InvalidOperationException("Failed to insert column into the database.");
            }
        }


        /// <summary>
        /// Deletes this column from the database if persisted.
        /// </summary>
        public void Delete()
        {
            if (!IsPersisted) 
            {
                Log.Error($"Critical error: Attempt to delete non-persisted column [Board={BoardId}, Title={Title}].");
                throw new InvalidOperationException($"Column [Board={BoardId}, Title={Title}] is not persisted.");
            }

            Log.Info($"Deleting Column [Board={BoardId}, Title={Title}].");
            if(_controller.Remove(BoardId, Title))
            {
                IsPersisted = false;
               Log.Info("Column deleted successfully.");
            }
            else
            {
                Log.Error("Failed to delete column from the database.");
                throw new InvalidOperationException("Failed to delete column from the database.");
            }
        }
    }
}

