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
        }
        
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

        public TaskBL AddTask (string title, string description, DateOnly dueDate)
        {
            if (colLim[0] != -1 && columns[0].Count >= colLim[0])
                throw new InvalidOperationException("Too many tasks!");
            TaskBL newTask = new TaskBL(nextTaskID, title, description, dueDate);
            columns[0].Add(nextTaskID, newTask);
            nextTaskID++;
            return newTask;
        }
        
        public TaskBL EditTask(long taskId, DateOnly dueDate, string title, string description)
        {
            if (columns[2].ContainsKey(taskId))
                throw new ArgumentException("A task that is done cannot be editted.");
            TaskBL toEdit;
            for (int i = 0; i < columns.Length-1; i++)
                if (columns[i].ContainsKey(taskId))
                {
                    toEdit = columns[i][taskId];
                    toEdit.EditTask(title, description, dueDate);
                    return toEdit;
                }
            
                throw new KeyNotFoundException("Task does not exist in the board.");
        }

        public void DelTask(long taskId)
        {
            for (int i = 0; i < columns.Length; i++)
            {
                if (columns[i].ContainsKey(taskId))
                {
                    columns[i].Remove(taskId);
                    return;
                }
            }
            throw new InvalidOperationException("Task does not exist in the board");
        }

        public void ProgressTask (long taskId)
        {
            if (columns[2].ContainsKey(taskId))
                throw new ArgumentException("Cannot progres a task on the last column.");
            
            if (!columns[0].ContainsKey(taskId) && !columns[1].ContainsKey(taskId))
                throw new InvalidOperationException("Task does not exist in the board.");
            
            for (int i = 0;i < columns.Length-1;i++)
            {
                if (columns[i].ContainsKey(taskId))
                {
                    columns[i + 1].Add(taskId, columns[i][taskId]);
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
        public void SetColLimit(int col, int lim) 
        {
            if (col > 2 || col < 0)
                throw new ArgumentException("Not a valid coloumn.");
            if (lim <= 0)
                throw new ArgumentException("Limit cannot be 0 or less.");
            if (lim < columns[col].Count)
                throw new InvalidOperationException("Limit must be greater than the current number of task in the column.");
            colLim[col] = lim;
        }

        public TaskBL GetTask(long taskId)
        {
            for (int i = 0; i < columns.Length;i++)
                if (columns[i].ContainsKey(taskId))
                    return columns[i][taskId];
            throw new InvalidOperationException("Task does not exist on the board.");
        }


    }
}
