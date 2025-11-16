using TaskPlanner.BLL.Models;
using Task = TaskPlanner.BLL.Models.Task;

namespace TaskPlanner.BLL.Interfaces
{
    public interface IRepository
    {
        IEnumerable<Task> GetAllTasks();

        IEnumerable<Executor> GetAllExecutors();

        void SaveTasks(IEnumerable<Task> tasks);

        void SaveExecutors(IEnumerable<Executor> executors);
    }
}