using TaskPlanner.BLL.Enums;
using Newtonsoft.Json;
using System.Collections.Generic; 
using System.Linq; 

using TaskStatus = TaskPlanner.BLL.Enums.TaskStatus;

namespace TaskPlanner.BLL.Models
{
    public class Task
    {
        public int Id { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public DateTime Deadline { get; private set; }
        public TaskStatus Status { get; private set; }

        public List<int> ExecutorIds { get; private set; }

        [JsonConstructor]
        public Task(int id, string title, string description, DateTime deadline)
        {
            if (id <= 0)
                throw new ArgumentException("ID має бути додатнім.", nameof(id));
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Назва не може бути пустою.", nameof(title));

            Id = id;
            Title = title;
            Description = description;
            Deadline = deadline;
            Status = TaskStatus.New;

            ExecutorIds = new List<int>();
        }

        public void UpdateTask(string newTitle, string newDescription, DateTime newDeadline)
        {
            if (!string.IsNullOrWhiteSpace(newTitle))
                Title = newTitle;
            if (!string.IsNullOrWhiteSpace(newDescription))
                Description = newDescription;
            if (newDeadline > DateTime.Now)
                Deadline = newDeadline;
        }


        public bool AddExecutor(int executorId)
        {
            if (executorId <= 0)
                throw new ArgumentException("Некоректний ID виконавця.", nameof(executorId));

            if (!ExecutorIds.Contains(executorId))
            {
                ExecutorIds.Add(executorId);
                if (Status == TaskStatus.New)
                    Status = TaskStatus.InProgress;
                return true;
            }
            return false; 
        }

        public bool RemoveExecutor(int executorId)
        {
            bool success = ExecutorIds.Remove(executorId);

            return success;
        }

        public void ChangeStatus(TaskStatus newStatus)
        {
            Status = newStatus;
        }

        public bool IsExpired()
        {
            return Status != TaskStatus.Done && Deadline < DateTime.Now;
        }

        public override string ToString()
        {
            string executorInfo;
            if (!ExecutorIds.Any()) 
            {
                executorInfo = " (Не призначено)";
            }
            else
            {
                executorInfo = $" (Призначено: {ExecutorIds.Count} виконавцям)";
            }

            string statusInfo = IsExpired() ? "ПРОТЕРМІНОВАНО" : Status.ToString();
            return $"[{Id}] {Title} (До: {Deadline.ToShortDateString()}) - {statusInfo}{executorInfo}";
        }
    }
}