using System;

namespace TaskManagementSystem
{
    // A task that can be finished at any time
    public class FlexibleTask : TaskItem
    {
        public FlexibleTask(
            int taskId, string title, string description, string assignedTo,
            string priority, string status, string createdBy)
            : base(taskId, title, description, assignedTo,
                   priority, status, createdBy)
        {
        }

        public override DateTime? DueDate
        {
            get { return null; }
        }

        public override string Note
        {
            get { return Status == Completed ? "Done" : "No deadline"; }
        }
    }
}
