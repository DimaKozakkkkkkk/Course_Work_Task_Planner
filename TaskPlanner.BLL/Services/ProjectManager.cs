using TaskPlanner.BLL.Enums;
using TaskPlanner.BLL.Interfaces;
using TaskPlanner.BLL.Models;
using System;
using System.Collections.Generic;
using System.Linq;

using Task = TaskPlanner.BLL.Models.Task;
using TaskStatus = TaskPlanner.BLL.Enums.TaskStatus;

namespace TaskPlanner.BLL.Services
{
    public class ProjectManager
    {
        private readonly IRepository _repository;
        private List<Executor> _executors;
        private List<Task> _tasks;

        public ProjectManager(IRepository repository)
        {
            _repository = repository;
            try
            {
                _executors = _repository.GetAllExecutors().ToList();
                _tasks = _repository.GetAllTasks().ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ПОМИЛКА завантаження даних: {ex.Message}");
                _executors = new List<Executor>();
                _tasks = new List<Task>();
            }
        }

        private void SaveAllData()
        {
            try
            {
                _repository.SaveExecutors(_executors);
                _repository.SaveTasks(_tasks);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"!!! КРИТИЧНА ПОМИЛКА ЗБЕРЕЖЕННЯ: {ex.Message}");
            }
        }

        private int GetNextExecutorId()
        {
            return _executors.Count == 0 ? 1 : _executors.Max(e => e.Id) + 1;
        }

        private int GetNextTaskId()
        {
            return _tasks.Count == 0 ? 1 : _tasks.Max(t => t.Id) + 1;
        }


        public Executor AddExecutor(string firstName, string lastName, string position)
        {
            var newExecutor = new Executor(GetNextExecutorId(), firstName, lastName, position);
            _executors.Add(newExecutor);
            SaveAllData();
            return newExecutor;
        }

        public IEnumerable<Executor> GetAllExecutors()
        {
            return _executors;
        }

        public bool DeleteExecutor(int id)
        {
            var executor = _executors.FirstOrDefault(e => e.Id == id);
            if (executor == null)
            {
                return false;
            }

            _executors.Remove(executor);

            foreach (var task in _tasks)
            {
                if (task.ExecutorIds.Contains(id))
                {
                    task.RemoveExecutor(id);
                }
            }

            SaveAllData();
            return true;
        }

        public Executor? GetExecutorById(int id)
        {
            return _executors.FirstOrDefault(e => e.Id == id);
        }

        public void UpdateExecutor(int id, string newFirstName, string newLastName, string newPosition)
        {
            var executor = GetExecutorById(id);
            if (executor != null)
            {
                executor.UpdateInfo(newFirstName, newLastName, newPosition);
                SaveAllData();
            }
        }

        public Task AddTask(string title, string description, DateTime deadline)
        {
            var newTask = new Task(GetNextTaskId(), title, description, deadline);
            _tasks.Add(newTask);
            SaveAllData();
            return newTask;
        }

        public IEnumerable<Task> GetAllTasks()
        {
            return _tasks;
        }

        public Task? GetTaskById(int id)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }

        public bool DeleteTask(int id)
        {
            var task = GetTaskById(id);
            if (task == null)
            {
                return false;
            }
            _tasks.Remove(task);
            SaveAllData();
            return true;
        }

        public void UpdateTask(int id, string newTitle, string newDescription, DateTime newDeadline)
        {
            var task = GetTaskById(id);
            if (task != null)
            {
                task.UpdateTask(newTitle, newDescription, newDeadline);
                SaveAllData();
            }
        }

        public IEnumerable<Task> GetTasksByStatus(bool isDone)
        {
            if (isDone)
            {
                return _tasks.Where(t => t.Status == TaskStatus.Done);
            }
            else
            {
                return _tasks.Where(t => t.Status != TaskStatus.Done);
            }
        }

        public bool AssignTaskToExecutor(int taskId, int executorId)
        {
            var task = GetTaskById(taskId);
            var executor = GetExecutorById(executorId);

            if (task == null || executor == null)
            {
                return false; 
            }

            bool success = task.AddExecutor(executor.Id);

            if (success)
            {
                SaveAllData(); 
            }
            return success;
        }
        public bool RemoveExecutorFromTask(int taskId, int executorId)
        {
            var task = GetTaskById(taskId);
            var executor = GetExecutorById(executorId); 

            if (task == null || executor == null)
            {
                return false;
            }

            bool success = task.RemoveExecutor(executor.Id);
            if (success)
            {
                SaveAllData();
            }
            return success;
        }

        public bool ChangeTaskStatus(int taskId, TaskStatus newStatus)
        {
            var task = GetTaskById(taskId);
            if (task == null)
            {
                return false;
            }
            task.ChangeStatus(newStatus);
            SaveAllData();
            return true;
        }

        public int GetExecutorWorkload(int executorId)
        {
            var executor = GetExecutorById(executorId);
            if (executor == null)
            {
                throw new ArgumentException($"Виконавець з ID {executorId} не знайдений.");
            }

            return _tasks.Count(t => t.ExecutorIds.Contains(executorId) && t.Status != TaskStatus.Done);
        }

        public string GetProjectStatus()
        {
            if (_tasks.Count == 0)
            {
                return "У проекті ще немає завдань.";
            }
            int doneTasks = _tasks.Count(t => t.Status == TaskStatus.Done);
            int totalTasks = _tasks.Count;
            double percentage = (double)doneTasks / totalTasks * 100;
            return $"Виконано {doneTasks} з {totalTasks} завдань ({percentage:F2}%).";
        }
        public IEnumerable<Task> GetTasksForExecutor(int executorId)
        {
            if (GetExecutorById(executorId) == null)
            {
                throw new ArgumentException($"Виконавець з ID {executorId} не знайдений.");
            }
            return _tasks.Where(t => t.ExecutorIds.Contains(executorId));
        }

        public IEnumerable<Executor> GetExecutorsOfTask(int taskId)
        {
            var task = GetTaskById(taskId);
            if (task == null)
            {
                throw new ArgumentException($"Завдання з ID {taskId} не знайдено.");
            }

            if (!task.ExecutorIds.Any())
            {
                return new List<Executor>(); 
            }

            return _executors.Where(e => task.ExecutorIds.Contains(e.Id));
        }
        public IEnumerable<Task> SearchTasks(bool isDone, bool isExpired)
        {
            IEnumerable<Task> result = _tasks;

            if (isDone)
            {
                result = result.Where(t => t.Status == TaskStatus.Done);
            }
            else
            {
                result = result.Where(t => t.Status != TaskStatus.Done);
            }

            if (isExpired)
            {
                result = result.Where(t => t.IsExpired()); 
            }
            else
            {
                result = result.Where(t => !t.IsExpired());
            }

            return result;
        }

    } 
}