using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Board;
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
        private readonly TaskController taskController = new TaskController();

        public bool IsPersisted { get; set; } = false;
        public static readonly string[] columnNames = ColumnBL.columnName;

        private long id;
        private long ownerId;
        private string name;
        private long nextTaskID;
        private ColumnDAL[] columns;

        public BoardDAL(long id, long ownerID, string name, long nextTaskID)
        {
            Id = id;
            OwnerID = ownerID;
            Name = name;
            NextTaskID = nextTaskID;
            columns = new ColumnDAL[3];
            foreach (string columnName in columnNames)
            {
                columns[Array.IndexOf(columnNames, columnName)] = new ColumnDAL(Id, columnName, -1);
            }
        }


        /// <summary>
        /// Gets the board's unique identifier.
        /// </summary>
        public long Id { get => id; private set => id = value; }

        /// <summary>
        /// Gets or sets the owner's user ID.
        /// </summary>
        public long OwnerID
        {
            get => ownerId;
            set
            {
                if (IsPersisted)
                {
                    Log.Info($"Updating OwnerID for Board {id}: '{ownerId}' -> '{value}'");
                    if(_controller.TransferBoard(id, value))
                        Log.Info($"Successfully updated owner for board {id} to {value} in the database.");
                    else
                    {
                        Log.Error($"Failed to update owner for board {id} in the database.");
                        throw new InvalidOperationException($"Failed to update owner for board {id} in the database.");
                    }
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
                if (IsPersisted)
                {
                    Log.Info($"Updating Name for Board {id}: '{name}' -> '{value}'");
                    if(_controller.UpdateBoard(id, NameColumnName, value))
                        Log.Info($"Successfully updated name for board {id} to '{value}' in the database.");
                    else
                    {
                        Log.Error($"Failed to update name for board {id} in the database.");
                        throw new InvalidOperationException($"Failed to update name for board {id} in the database.");
                    }
                }
                name = value;
            }
        }

        /// <summary>
        /// Gets or sets the next task ID counter.
        /// </summary>
        public long NextTaskID
        { 
            get => nextTaskID;
            set 
            {
                if (IsPersisted)
                {
                    Log.Info($"Updating NextTaskID for Board {id}: '{nextTaskID}' -> '{value}'");
                    if(_controller.UpdateBoard(id, NextTaskIdColumnName, value))
                        Log.Info($"Successfully updated next task ID for board {id} to {value} in the database.");
                    else
                    {
                        Log.Error($"Failed to update next task ID for board {id} in the database.");
                        throw new InvalidOperationException($"Failed to update next task ID for board {id} in the database.");
                    }
                }
                nextTaskID = value;
            }
        }

        public ColumnDAL[] Columns { get => columns; set => columns = value; }

        /// <summary>
        /// Persists the board to the database.
        /// </summary>
        public void Save()
        {
            if (IsPersisted)
            {
                Log.Warn($"Attempted to save board {id} which is already persisted.");
                throw new InvalidOperationException($"Board {id} is already persisted.");
            }

            if (_controller.Insert(this))
            {
            Log.Info($"Saving board {id} to database.");
                foreach (ColumnDAL column in columns)
                    column.Save();
                IsPersisted = true;
            }
            else
            {
                Log.Error($"Failed to save board {id} to the database.");
                throw new InvalidOperationException($"Failed to save board {id} to the database.");
            }
        }

        /// <summary>
        /// Removes the board from the database.
        /// </summary>
        public void Delete()
        {
            if (!IsPersisted)
            {
                Log.Warn($"Attempted to delete board {id} which is not persisted.");
                throw new InvalidOperationException($"Board {id} is not persisted.");
            }

            if (_controller.Remove(id))
            {
            Log.Info($"Deleting board {id} from database.");
                foreach (ColumnDAL column in columns)
                    column.Delete();
                if (taskController.RemoveAll(Id))
                    Log.Info($"Successfully deleted all tasks associated with board {id}.");
                else
                {
                    Log.Error($"Failed to delete tasks associated with board {id}. This may lead to orphaned tasks in the database.");
                    throw new InvalidOperationException($"Failed to delete tasks associated with board {id}. This may lead to orphaned tasks in the database.");
                }
                IsPersisted = false;
            }
            else
            {
                Log.Error($"Failed to delete board {id} from the database.");
                throw new InvalidOperationException($"Failed to delete board {id} from the database.");
            }
        }

        /// <summary>
        /// Selects all tasks associated with this board from the database.
        /// </summary>
        /// <returns></returns>
        public List<TaskDAL> SelectAllTasks()
        {
            return taskController.SelectAll(Id);
        }
    }
}
