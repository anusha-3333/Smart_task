using Microsoft.EntityFrameworkCore;
using SmartTask.Domain.Entities;
using SmartTask.Infrastructure.Data;
using System.Collections.Generic;
using System.Linq;

namespace SmartTask.Application.Services
{
    public class TaskService
    {
        private readonly AppDbContext _context;

        public TaskService(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddTask(string title, int userId)
        {
            var task = new TaskItem
            {
                Title = title,
                UserId = userId
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();
        }

        public async Task<List<TaskItem>> GetTasks(int userId)
        {
            return await _context.Tasks
                .Where(x => x.UserId == userId)
                .ToListAsync();
        }

        public async Task CompleteTask(int taskId)
        {
            var task = await _context.Tasks.FindAsync(taskId);
            task.Status = "Completed";

            await _context.SaveChangesAsync();
        }
    }
}