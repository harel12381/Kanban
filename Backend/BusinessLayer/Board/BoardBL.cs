using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace IntroSE.Kanban.Backend.BusinessLayer.Board
{
    internal class BoardBL
    {
        // fields
        private readonly long boardID;
        private string name;
        private int[] colLim; 
        //private LinkedList<TaskBL>[] columns;
        private long nextTaskID;
        private Dictionary<long, TaskBL>[] columns;

        // constractor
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
        }
        
        // properties
        public long Id { get => boardID; }
        public string Name { 
            get => name; 
            set
            {
                if (value == null || value.Length == 0)
                    throw new ArgumentException("Name is invalid");
                
                name = value;
            }
        }
        public int[] ColLim { get => colLim;}

        // methods
        public TaskBL AddTask (string title, string description, DateOnly dueDate)
        {
            if (columns[0].Count == colLim[0])
                throw new InvalidOperationException("Too many tasks!");
            try
            {
                TaskBL newTask = new TaskBL(nextTaskID, title, description, dueDate);
                columns[0].Add(nextTaskID, newTask); 
                nextTaskID++;
                return newTask;
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Title"))
                    throw new ArgumentException("Task title must be between 1 to 50. ");
                if (ex.Message.Contains("Description"))
                    throw new ArgumentException("Task description is too long.");
                if (ex.Message.Contains("date"))
                    throw new ArgumentException("You cannot choose a past date.");
                throw;
            }
        }
        
        public TaskBL EditTask(long taskId, DateOnly dueDate, string title, string description)
        {
            if (columns[2].ContainsKey(taskId))
                throw new ArgumentException("A task that is done cannot be editted.");


        }

        public void DelTask(long taskId)
        {
            bool wasRemoved = false;
            for (int i = 0; i < columns.Length; i++)
            {
                if (columns[i].ContainsKey(taskId))
                {
                    columns[i].Remove(taskId);
                    wasRemoved = true;
                }
            }
            if (!wasRemoved)
                throw new Exception("Task does not exist in the board");
        }

        public void ProgressTask (long taskId)
        {
            if (columns[2].ContainsKey(taskId))
                throw new ArgumentException("Cannot progres a task on the last column.");
            
            if (!columns[2].ContainsKey(taskId) && !columns[2].ContainsKey(taskId))
                throw new Exception("Task does not exist in the board.");
            
            TaskBL temp;
            for (int i = 0;i < columns.Length-1;i++)
            {
                if (columns[i].ContainsKey(taskId))
                {
                    temp = columns[i][taskId];
                    columns[i + 1].Add(taskId, temp);
                    columns[i].Remove(taskId);
                    return;
                }
            } 
        }

        public Dictionary<long, TaskBL> ListBoardCol (int col)
        {
            if (col < 0 || col > 2)
                throw new InvalidOperationException("Column number not in range");
            return columns[col];
        }
        public void SetLimit(int col, int lim) 
        {
            if (col > 2 || col < 0)
                throw new ArgumentException("Not a valid coloumn.");
            if (lim <= 0)
                throw new ArgumentException("Limit cannot be 0 or less.");
            if (lim < columns[col].Count)
                throw new InvalidOperationException("Limit must be greater than the current number of task in the column.");
            colLim[col] = lim;
        }


    }
}
