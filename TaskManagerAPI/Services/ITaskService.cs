using TaskManagerAPI.DTOs;

namespace TaskManagerAPI.Services;

public interface ITaskService
{
    Task<IEnumerable<TaskResponseDto>> GetAllTasks();
    Task<TaskResponseDto?> GetTaskById(int id);
    Task<TaskResponseDto> CreateTask(CreateTaskDto task);
    Task<bool> UpdateTask(int id, UpdateTaskDto task);
    Task<bool> DeleteTask(int id);
    Task<TaskResponseDto?> MarkAsCompleted(int id);
}
