namespace VolsControl.Models;

public class Defect
{
    public string Number { get; set; } = "";
    public string Section { get; set; } = "";
    public string Location { get; set; } = "";
    public string Type { get; set; } = "";
    public string Priority { get; set; } = "";
    public string Description { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public Color PriorityColor => Color.FromArgb(Priority == "Высокий" ? "#B42318" :
        Priority == "Средний" ? "#A35413" : "#176B54");
    public string DateText => $"Зарегистрирован: {CreatedAt:dd.MM.yyyy}";
}
