using System;

namespace TaskManagementSystem
{
    // Base class with the data and rules shared by every task
    public abstract class TaskItem
    {
        public const string Pending = "Pending";
        public const string InProgress = "In Progress";
        public const string Completed = "Completed";

        private string title;
        private string description;
        private string assignedTo;
        private string priority;
        private string status;

        // 0 means the task is not saved yet (SQL Server creates the ID)
        public int TaskId { get; private set; }

        // Username of the person who added the task
        public string CreatedBy { get; private set; }

        public string Title
        {
            get { return title; }
            set { title = CheckText(value, "Title", 100, true); }
        }

        public string Description
        {
            get { return description; }
            set { description = CheckText(value, "Description", 500, false); }
        }

        public string AssignedTo
        {
            get { return assignedTo; }
            set { assignedTo = CheckText(value, "Assigned to", 100, true); }
        }

        public string Priority
        {
            get { return priority; }
            set
            {
                if (value != "Low" && value != "Medium" && value != "High")
                    throw new ArgumentException("Please select a priority.");

                priority = value;
            }
        }

        public string Status
        {
            get { return status; }
            set
            {
                if (!IsValidStatus(value))
                    throw new ArgumentException("Please select a status.");

                status = value;
            }
        }

        protected TaskItem(
            int taskId, string title, string description, string assignedTo,
            string priority, string status, string createdBy)
        {
            TaskId = taskId;
            Title = title;
            Description = description;
            AssignedTo = assignedTo;
            Priority = priority;
            Status = status;
            CreatedBy = createdBy;
        }

        // Each child class decides its own deadline and note.
        public abstract DateTime? DueDate { get; }
        public abstract string Note { get; }

        public virtual bool IsOverdue
        {
            get { return false; }
        }

        public static bool IsValidStatus(string value)
        {
            return value == Pending ||
                   value == InProgress ||
                   value == Completed;
        }

        // Text shown in the delete confirmation
        public override string ToString()
        {
            return "#" + TaskId + "  " + Title + "  (" + Priority + ")";
        }

        private static string CheckText(
            string value, string fieldName, int maxLength, bool required)
        {
            string text = (value ?? "").Trim();

            if (required && text == "")
                throw new ArgumentException(fieldName + " is required.");

            if (text.Length > maxLength)
                throw new ArgumentException(
                    fieldName + " cannot be longer than " +
                    maxLength + " characters.");

            return text;
        }
    }
}
