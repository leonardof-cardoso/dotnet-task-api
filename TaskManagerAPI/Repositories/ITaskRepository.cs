using TaskManagerAPI.Models;

namespace TaskManagerAPI.Repositories;

public interface ITaskRepository
{
    Task<IEnumerable<TaskItem>> GetAll();
    Task<TaskItem?> GetById(int id);
    Task<TaskItem> Create(TaskItem task);
    Task<bool> Update(TaskItem task);
    Task<bool> Delete(int id);
}
