using Microsoft.EntityFrameworkCore;
using SmartTask.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartTask.Application.Services
{
    public class NotificationService
    {
        private readonly AppDbContext _context;

        public NotificationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CheckPendingTasks(int userId)
        {
            var pending = await _context.Tasks
                .Where(t => t.UserId == userId && t.Status == "Pending")
                .ToListAsync();

            foreach (var task in pending)
            {
                _context.Notifications.Add(new Notification
                {
                    Message = $"Task '{task.Title}' is still pending!",
                    UserId = userId
                });
            }

            await _context.SaveChangesAsync();
        }
    }
}
