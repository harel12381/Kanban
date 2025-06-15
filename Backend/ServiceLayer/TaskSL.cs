using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Board;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    /// <summary>
    /// Service‑layer <strong>data‑transfer object</strong> (DTO) that represents a task when published
    /// to clients. It mirrors the state of a <see cref="TaskBL"/> instance but carries <em>no</em>
    /// business logic and is therefore safe to serialize directly to JSON.
    /// </summary>
    public class TaskSL
    {
        private long id;
        private long assigneeId;

        /// <summary>
        /// Unique task identifier.
        /// </summary>
        public long Id { get => id; set { this.id = value; } }
       
        /// <summary>
        /// Timestamp at which the task was created in the business layer.
        /// </summary>
        public DateTime CreationTime { get; set; }

        /// <summary>
        /// Task title (1‑50 characters).
        /// </summary>
        public string Title { get; set; }
        
        /// <summary>
        /// Task description (≤ 300 characters).
        /// </summary>
        public string Description { get; set; }
        
        /// <summary>
        /// Task due date.
        /// </summary>
        public DateTime DueDate { get; set; }

        /// <summary>
        /// The assignee Id (UserId)
        /// </summary>
        public long AssigneeId {  get=>assigneeId; set { this.assigneeId = value; } }


        /// <summary>
        /// Parameterless constructor needed for JSON deserialization.
        /// </summary>
        public TaskSL() { }//for Json deserialization

        /// <summary>
        /// Initializes a new <see cref="TaskSL"/> from a business‑layer <see cref="TaskBL"/>.
        /// </summary>
        /// <param name="task">Source task.</param>
        internal TaskSL(TaskBL task)
        {
            this.id = task.Id;
            this.CreationTime = task.CreationTime;
            this.Title = task.Title;
            this.Description = task.Description;
            this.DueDate = task.DueDate;
            this.AssigneeId = task.AssigneeId;
        }
    }


}
