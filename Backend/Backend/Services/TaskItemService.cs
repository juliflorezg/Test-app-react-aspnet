using Backend.DTOs;
using Backend.Models;
using Backend.Repository;

namespace Backend.Services
{
    public class TaskItemService(IRepository<TaskItem> repository) : ICommonService<TaskItemDTO, TaskItemInsertDTO, TaskItemUpdateDTO>
    {
        private readonly IRepository<TaskItem> _repository = repository;

        public List<string> Errors => throw new NotImplementedException();

        public async Task<TaskItemDTO> Add(TaskItemInsertDTO insertDto)
        {
            var taskItem = new TaskItem()
            {
                Name = insertDto.Name,
                IsCompleted = insertDto.IsCompleted
            };

            await _repository.Add(taskItem);

            var taskDTO = new TaskItemDTO()
            {
                Id = taskItem.Id,
                Name = taskItem.Name,
                IsCompleted = taskItem.IsCompleted
            };

            return taskDTO;
        }

        public Task<TaskItemDTO> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<TaskItemDTO>> Get()
        {
            var TaskItems = await _repository.Get();
            return TaskItems.Select(TaskItem => new TaskItemDTO
            {
                Id = TaskItem.Id,
                Name = TaskItem.Name,
                IsCompleted = TaskItem.IsCompleted
            });
        }

        public Task<TaskItemDTO?> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task<TaskItemDTO> Update(int id, TaskItemUpdateDTO updateDto)
        {
            throw new NotImplementedException();
        }

        public bool Validate(TaskItemInsertDTO insertDto)
        {
            throw new NotImplementedException();
        }

        public bool Validate(TaskItemUpdateDTO updateDto)
        {
            throw new NotImplementedException();
        }
    }
}
