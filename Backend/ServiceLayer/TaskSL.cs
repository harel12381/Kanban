using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Board;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class TaskSL
    {
        private long id;
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime DueDate { get; set; }
        public long Id { get => id; private set { this.id = value; } }

        //for Json deserialization
        public TaskSL() { }
        
        internal TaskSL(TaskBL task)
        {
            this.Title = task.Title;
            this.Description = task.Description;
            this.CreationTime = task.CreationTime;
            this.DueDate = task.DueDate;
            this.id = task.Id;
        }
    }


}
