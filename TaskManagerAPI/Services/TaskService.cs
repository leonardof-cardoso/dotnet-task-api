using TaskManagerAPI.DTOs;
using TaskManagerAPI.Models;
using TaskManagerAPI.Repositories;

namespace TaskManagerAPI.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<IEnumerable<TaskResponseDto>> GetAllTasks()
    {
        var tasks = await _taskRepository.GetAll();
        return tasks.Select(MapToResponseDto);
    }

    public async Task<TaskResponseDto?> GetTaskById(int id)
    {
        var task = await _taskRepository.GetById(id);
        return task is null ? null : MapToResponseDto(task);
    }

    public async Task<TaskResponseDto> CreateTask(CreateTaskDto task)
    {
        var taskItem = new TaskItem
        {
            Title = task.Title.Trim(),
            Description = task.Description.Trim(),
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        };

        var createdTask = await _taskRepository.Create(taskItem);
        return MapToResponseDto(createdTask);
    }

    public async Task<bool> UpdateTask(int id, UpdateTaskDto task)
    {
        var existingTask = await _taskRepository.GetById(id);
        if (existingTask is null)
        {
            return false;
        }

        existingTask.Title = task.Title.Trim();
        existingTask.Description = task.Description.Trim();
        existingTask.IsCompleted = task.IsCompleted;

        return await _taskRepository.Update(existingTask);
    }

    public async Task<bool> DeleteTask(int id)
    {
        return await _taskRepository.Delete(id);
    }

    public async Task<TaskResponseDto?> MarkAsCompleted(int id)
    {
        var existingTask = await _taskRepository.GetById(id);
        if (existingTask is null)
        {
            return null;
        }

        existingTask.IsCompleted = true;
        await _taskRepository.Update(existingTask);

        return MapToResponseDto(existingTask);
    }

    private static TaskResponseDto MapToResponseDto(TaskItem task)
    {
        return new TaskResponseDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            IsCompleted = task.IsCompleted,
            CreatedAt = task.CreatedAt
        };
    }
}
