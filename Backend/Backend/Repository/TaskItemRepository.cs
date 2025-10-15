using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Repository
{
    public class TasksRepository(Context context) : IRepository<TaskItem>
    {

        private readonly Context _context = context;
        public async Task Add(TaskItem entity)
        {
            await _context.AddAsync(entity);
            await _context.SaveChangesAsync();

        }

        public void Delete(TaskItem entity)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<TaskItem>> Get() => await _context.TaskItems.ToListAsync();

        public Task<TaskItem?> GetById(int id)
        {
            throw new NotImplementedException();
        }

        public Task Save()
        {
            throw new NotImplementedException();
        }

        public IEnumerable<TaskItem> Search(Func<TaskItem, bool> filter)
        {
            throw new NotImplementedException();
        }

        public void Update(TaskItem entity)
        {
            throw new NotImplementedException();
        }
    }
}
