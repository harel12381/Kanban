using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Board;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    internal class TaskSL
    {
        public string title;
        public string description;
        public DateOnly creationTime;
        public DateOnly duoDate;
        private long id { get; }


        public TaskSL(TaskBL task)
        {
            this.title = task.Title;
            this.description = task.Description;
            this.creationTime = task.CreationTime;
            this.duoDate = task.DueDate;
            this.id = task.Id;
        }
    }


}
