namespace VolsControl.Models;

public enum WorkStatus { Planned, InProgress, Completed }

public class WorkOrder
{
    public string Number { get; set; } = "";
    public string Title { get; set; } = "";
    public string Section { get; set; } = "";
    public string Location { get; set; } = "";
    public string Description { get; set; } = "";
    public DateTime DueDate { get; set; }
    public WorkStatus Status { get; set; }
    public string StatusText => Status switch
    {
        WorkStatus.Planned => "Запланировано",
        WorkStatus.InProgress => "В работе",
        _ => "Выполнено"
    };
    public Color StatusColor => Color.FromArgb(Status switch
    {
        WorkStatus.Planned => "#526B7C",
        WorkStatus.InProgress => "#A35413",
        _ => "#176B54"
    });
    public string DueText => $"Срок: {DueDate:dd.MM.yyyy}";
}
