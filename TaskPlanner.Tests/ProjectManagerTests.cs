using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq; 
using TaskPlanner.BLL.Interfaces;
using TaskPlanner.BLL.Models;
using TaskPlanner.BLL.Services;
using System.Collections.Generic;
using System.Linq;

using Task = TaskPlanner.BLL.Models.Task;

namespace TaskPlanner.Tests
{
    [TestClass] 
    public class ProjectManagerTests
    {
        private Mock<IRepository> _mockRepository = null!;

        private ProjectManager _projectManager = null!;
       
        private List<Executor> _executorDatabase = null!;
        private List<Task> _taskDatabase = null!;

        [TestInitialize] 
        public void Setup()
        {
            
            _executorDatabase = new List<Executor>();
            _taskDatabase = new List<Task>();

            _mockRepository = new Mock<IRepository>();

            _mockRepository.Setup(r => r.GetAllExecutors())
                           .Returns(_executorDatabase);

            _mockRepository.Setup(r => r.GetAllTasks())
                           .Returns(_taskDatabase);

            _mockRepository.Setup(r => r.SaveExecutors(It.IsAny<IEnumerable<Executor>>()))
                           .Callback((IEnumerable<Executor> executors) => {
                               _executorDatabase.Clear(); 
                               _executorDatabase.AddRange(executors); 
                           });

            _mockRepository.Setup(r => r.SaveTasks(It.IsAny<IEnumerable<Task>>()))
                          .Callback((IEnumerable<Task> tasks) => {
                              _taskDatabase.Clear();
                              _taskDatabase.AddRange(tasks);
                          });

            _projectManager = new ProjectManager(_mockRepository.Object);
        }

        [TestMethod] 
        public void AddExecutor_ValidData_ShouldAddExecutor()
        {
            var newExecutor = _projectManager.AddExecutor("Іван", "Козак", "Розробник");
        
            Assert.IsNotNull(newExecutor);
            Assert.AreEqual(1, newExecutor.Id); 
            Assert.AreEqual(1, _projectManager.GetAllExecutors().Count());
        }

        [TestMethod] 
        public void AddExecutor_InvalidData_ShouldThrowException()
        {
           
            Assert.ThrowsException<ArgumentException>(() => {
                _projectManager.AddExecutor("", "Козак", "Розробник");
            });
        }

        [TestMethod] 
        public void DeleteExecutor_ExistingId_ShouldUnassignFromTasks()
        {
            
            var executor = _projectManager.AddExecutor("Тест", "Видалення", "Тестер");
            var task = _projectManager.AddTask("Тест Завдання", "...", DateTime.Now);

            _projectManager.AssignTaskToExecutor(task.Id, executor.Id);

            Assert.AreEqual(1, task.ExecutorIds.Count);

            bool result = _projectManager.DeleteExecutor(executor.Id);

            Assert.IsTrue(result);
            Assert.AreEqual(0, _projectManager.GetAllExecutors().Count());
            Assert.AreEqual(0, task.ExecutorIds.Count);
        }

        [TestMethod] 
        public void AssignTaskToExecutor_MultipleExecutors_ShouldAddAll()
        {
            
            var exec1 = _projectManager.AddExecutor("Іван", "Козак", "Розробник"); 
            var exec2 = _projectManager.AddExecutor("Тетяна", "Постернак", "Менеджер"); 
            var task = _projectManager.AddTask("Велике Завдання", "...", DateTime.Now);
            _projectManager.AssignTaskToExecutor(task.Id, exec1.Id);
            _projectManager.AssignTaskToExecutor(task.Id, exec2.Id);

            
            var resultTask = _projectManager.GetTaskById(task.Id);
            Assert.IsNotNull(resultTask);
            Assert.AreEqual(2, resultTask.ExecutorIds.Count);
            Assert.IsTrue(resultTask.ExecutorIds.Contains(exec1.Id));
            Assert.IsTrue(resultTask.ExecutorIds.Contains(exec2.Id));
        }

        [TestMethod] 
        public void GetExecutorsOfTask_ValidTaskId_ShouldReturnCorrectList()
        {
            
            var exec1 = _projectManager.AddExecutor("Іван", "Козак", "Розробник");
            var exec2 = _projectManager.AddExecutor("Тетяна", "Постернак", "Менеджер");
            var exec3 = _projectManager.AddExecutor("Інший", "Чоловік", "Тестер"); 
            var task = _projectManager.AddTask("Велике Завдання", "...", DateTime.Now);

            _projectManager.AssignTaskToExecutor(task.Id, exec1.Id);
            _projectManager.AssignTaskToExecutor(task.Id, exec2.Id);

            
            var executors = _projectManager.GetExecutorsOfTask(task.Id).ToList();

            Assert.AreEqual(2, executors.Count); 
            Assert.IsTrue(executors.Any(e => e.FirstName == "Іван"));
            Assert.IsTrue(executors.Any(e => e.FirstName == "Тетяна"));
            Assert.IsFalse(executors.Any(e => e.FirstName == "Інший")); 
        }
    }
}