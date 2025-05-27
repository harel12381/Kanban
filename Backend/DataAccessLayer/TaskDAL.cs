using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class TaskDAL
    {
        public long id;
        public string title;
        public string description;
        public long assigneeId;
        public DateTime creationTime;
        public DateTime dueDate;
        private TaskController controller = new TaskController();
        private bool IsPersisted = false;

        public TaskDAL(long id, string title, string description, long assigneeId, DateTime creationTime, DateTime dueDate)
        {
            Id = id;
            Title = title;
            Description = description;
            AssigneeId = assigneeId;
            CreationTime = creationTime;
            DueDate = dueDate;
        }

        public long Id { get => id; private set => id = value; }

        public string Title
        {
            get => title;
            private set
            {
                if (IsPersisted)
                {
                    controller.UpdateTitle(value);
                }

                title = value;
                IsPersisted = true;
            }
        }

        public string Description
        {
            get => description;
            set
            {
                if (IsPersisted)
                {
                    controller.UpdateDescription(value);
                }

                description = value;
                IsPersisted = true;
            }
        }

        public long AssigneeId
        {
            get => assigneeId;
            set
            {
                if (IsPersisted)
                {
                    controller.UpdateAssigneeId(value);
                }

                assigneeId = value;
                IsPersisted = true;
            }
        }

        public DateTime CreationTime
        {
            get => creationTime;
            private set
            {
                if (IsPersisted)
                {
                    controller.UpdateCreationTime(value);
                }

                creationTime = value;
                IsPersisted = true;
            }
        }

        public DateTime DueDate
        {
            get => dueDate;
            set
            {
                if (IsPersisted)
                {
                    controller.UpdateDueDate(value);
                }

                dueDate = value;
                IsPersisted = true;
            }
        }
    }
}
