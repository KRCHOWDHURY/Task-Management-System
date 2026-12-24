using System;

namespace TaskManagementSystem
{
    // A task that must be finished by a fixed date
    public class DeadlineTask : TaskItem
    {
        private readonly DateTime dueDate;

        public DeadlineTask(
            int taskId, string title, string description, string assignedTo,
            string priority, string status, string createdBy, DateTime dueDate)
            : base(taskId, title, description, assignedTo,
                   priority, status, createdBy)
        {
            this.dueDate = dueDate.Date;
        }

        public override DateTime? DueDate
        {
            get { return dueDate; }
        }

        private int DaysLeft
        {
            get { return (dueDate - DateTime.Today).Days; }
        }

        // A completed task is never overdue
        public override bool IsOverdue
        {
            get { return Status != Completed && DaysLeft < 0; }
        }

        public override string Note
        {
            get
            {
                if (Status == Completed) return "Done";
                if (IsOverdue) return "Overdue by " + (-DaysLeft) + " day(s)";
                if (DaysLeft == 0) return "Due today";

                return "Due in " + DaysLeft + " day(s)";
            }
        }
    }
}
