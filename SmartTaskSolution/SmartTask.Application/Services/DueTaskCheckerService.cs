using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using SmartTask.Infrastructure.Data;

public class DueTaskCheckerService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;

    public DueTaskCheckerService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _serviceProvider.CreateScope();

            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var dueTasks = db.Tasks
                .Where(t => t.Status != "Completed"
                         && !t.IsNotified
                         && t.DueDate <= DateTime.Now)
                .ToList();

            foreach (var task in dueTasks)
            {
                Console.WriteLine($"🔔 Task '{task.Title}' is overdue!");

                task.IsNotified = true;
            }

            db.SaveChanges();

            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}