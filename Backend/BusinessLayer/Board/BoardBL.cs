using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using log4net;
using Microsoft.VisualBasic;

namespace IntroSE.Kanban.Backend.BusinessLayer.Board
{
    internal class BoardBL
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private readonly long boardID;
        private string name;
        private int[] colLim; 
        private long nextTaskID;
        private Dictionary<long, TaskBL>[] columns;

        public BoardBL(long id, string name)
        {
            this.boardID = id;
            Name = name;
            colLim = new int[3];           
            for (int i = 0; i < colLim.Length; i++)
                colLim[i] = -1;
            columns = new Dictionary<long, TaskBL>[3];
            for (int i = 0; i < columns.Length; i++)
                columns[i] = new Dictionary<long, TaskBL>();
            nextTaskID = 0;
            Log.Info($"Board with name {name} and id {boardID} created successfully.");
        }
        
        public long Id { get => boardID; }
        public string Name { 
            get => name; 
            set
            {
                if (value == null || value.Length == 0)
                {
                    Log.Error($"Critical error: Creation of board failed, name {value} is invalid.");
                    throw new ArgumentException("Name is invalid");
                }
                name = value;
            }
        }
        public int[] ColLim { get => colLim;}

        public TaskBL AddTask (string title, string description, DateTime dueDate)
        {
            if (colLim[0] != -1 && columns[0].Count >= colLim[0])
            {
                Log.Error($"Critical error: Creation of task failed, column backlog is full.");
                throw new InvalidOperationException("Too many tasks!");
            }
            TaskBL newTask = new TaskBL(nextTaskID, title, description, dueDate);
            columns[0].Add(nextTaskID, newTask);
            Log.Info($"Task with title {title} id {nextTaskID} added to board {Name} id {Id} successfully.");
            nextTaskID++;
            return newTask;
        }
        
        public TaskBL EditTask(long taskId, DateTime dueDate, string title, string description)
        {
            if (columns[2].ContainsKey(taskId))
            {
                Log.Error($"Critical error: Edit of task failed, task {taskId} is done.");
                throw new ArgumentException("A task that is done cannot be editted.");
            }
            TaskBL toEdit;
            for (int i = 0; i < columns.Length-1; i++)
                if (columns[i].ContainsKey(taskId))
                {
                    toEdit = columns[i][taskId];
                    toEdit.EditTask(title, description, dueDate);
                    Log.Info($"Task with id {taskId} in board {Name} id {Id} edited successfully.");
                    return toEdit;
                }
            Log.Error($"Critical error: Edit of task failed, task {taskId} does not exist.");
            throw new KeyNotFoundException("Task does not exist in the board.");
        }

        public void DelTask(long taskId)
        {
            for (int i = 0; i < columns.Length; i++)
            {
                if (columns[i].ContainsKey(taskId))
                {
                    columns[i].Remove(taskId);
                    Log.Info($"Task with id {taskId} in board {Name} id {Id} deleted successfully.");
                    return;
                }
            }
            Log.Error($"Critical error: Deletion of task failed, task {taskId} does not exist.");
            throw new InvalidOperationException("Task does not exist in the board");
        }

        public void ProgressTask (long taskId)
        {
            if (columns[2].ContainsKey(taskId))
            {
                Log.Error($"Critical error: Progression of task failed, task {taskId} is done.");
                throw new ArgumentException("Cannot progres a task on the last column.");
            }

            if (!columns[0].ContainsKey(taskId) && !columns[1].ContainsKey(taskId))
            {
                Log.Error($"Critical error: Progression of task failed, task {taskId} does not exist.");
                throw new InvalidOperationException("Task does not exist in the board.");
            }
            
            for (int i = 0;i < columns.Length-1;i++)
            {
                if (columns[i].ContainsKey(taskId))
                {
                    columns[i + 1].Add(taskId, columns[i][taskId]);
                    columns[i].Remove(taskId);
                    Log.Info($"Task with id {taskId} in board {Name} id {Id} progressed successfully.");
                    return;
                }
            } 
        }

        public Dictionary<long, TaskBL> ListBoardCol (int col)
        {
            if (col < 0 || col > 2)
            {
                Log.Error($"Critical error: Listing of column failed in board {Name} id {Id}, column {col} does not exist.");
                throw new InvalidOperationException("Column number not in range");
            }
            Log.Info($"Listing column {col} in board {Name} id {Id}.");
            return columns[col];
        }
        public void SetColLimit(int col, int lim) 
        {
            if (col > 2 || col < 0)
            {
                Log.Error($"Critical error: Setting column limit failed in board {Name} id {Id}, column {col} does not exist.");
                throw new ArgumentException("Not a valid coloumn.");
            }
            if (lim <= 0)
            {
                Log.Error($"Critical error: Setting column limit failed in board {Name} id {Id} in column {col}, limit {lim} is invalid.");
                throw new ArgumentException("Limit cannot be 0 or less.");
            }

            if (lim < columns[col].Count)
            {
                Log.Error($"Critical error: Setting column limit failed in board {Name} id {Id} in column {col}, limit {lim} is less than the current number of tasks.");
                throw new InvalidOperationException("Limit must be greater than the current number of task in the column.");
            }
            colLim[col] = lim;
            Log.Info($"Column limit in board {Name} id {Id} in column {col} set to {lim}.");
        }

        public TaskBL GetTask(long taskId)
        {
            for (int i = 0; i < columns.Length; i++)
                if (columns[i].ContainsKey(taskId))
                {
                    Log.Info($"Task with id {taskId} in board {Name} id {Id} got successfully.");
                    return columns[i][taskId];
                }

            Log.Error($"Critical error: Getting task in board {Name} id {Id} failed, task {taskId} does not exist.");
            throw new InvalidOperationException("Task does not exist on the board.");
        }


    }
}
