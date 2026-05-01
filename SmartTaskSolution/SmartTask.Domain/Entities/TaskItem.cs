using SmartTask.Domain.Entities;

public class TaskItem
{
    public int Id { get; set; }

    public string Title { get; set; }

    public string Status { get; set; } = "Pending";
    // Possible values: Pending / Completed

    public DateTime DueDate { get; set; }   // ✅ New field

    public bool IsNotified { get; set; } = false;   // ✅ Optional but recommended

    public int UserId { get; set; }

    public AppUser User { get; set; }
}