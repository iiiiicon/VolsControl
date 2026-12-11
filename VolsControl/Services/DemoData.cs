using VolsControl.Models;
namespace VolsControl.Services;

public static class DemoData
{
    public static List<WorkOrder> Works { get; } = new();
    public static List<Defect> Defects { get; } = new();
    public static string[] Sections { get; } =
    {
        "Екатеринбург — Грозовой", "Грозовой — Белокаменный",
        "Белокаменный — Челябинский Завод"
    };
    public static string[] DefectTypes { get; } =
        { "Повреждение кабеля", "Дефект крепления", "Дефект муфты", "Растительность", "Другое" };
    public static string[] Priorities { get; } = { "Низкий", "Средний", "Высокий" };

    static DemoData()
    {
        AddWork(1, "Плановый обход", 0, "Опоры 1–30", "Осмотреть кабель и крепления. Зафиксировать обнаруженные дефекты.", 0, WorkStatus.InProgress);
        AddWork(2, "Осмотр муфты", 0, "Опора 42", "Проверить состояние муфты и запас кабеля.", 1, WorkStatus.Planned);
        AddWork(3, "Проверка креплений", 1, "Опоры 10–25", "Визуально проверить подвесную арматуру.", 2, WorkStatus.Planned);
        AddWork(4, "Контроль участка", 2, "Опоры 80–100", "Осмотреть доступные пролёты и записать замечания.", 3, WorkStatus.Planned);
        AddWork(5, "Повторный осмотр", 1, "Опора 18", "Проверить ранее отмеченный дефект крепления.", 0, WorkStatus.InProgress);
        AddWork(6, "Проверка маркировки", 2, "Опоры 1–12", "Проверить наличие и читаемость маркировки.", 4, WorkStatus.Planned);
        AddWork(7, "Фотофиксация трассы", 0, "Опоры 51–70", "Сделать фото доступных опор и пролётов.", 5, WorkStatus.Planned);
        AddWork(8, "Контроль муфты", 2, "Опора 120", "Осмотр внешнего состояния и крепления муфты.", 5, WorkStatus.Planned);
        AddWork(9, "Плановый обход", 1, "Опоры 1–9", "Визуальный осмотр участка завершён.", -1, WorkStatus.Completed);
        AddWork(10, "Осмотр трассы", 2, "Опоры 30–40", "Проверка состояния трассы завершена.", -2, WorkStatus.Completed);

        AddDefect(Sections[0], "Опора 13", DefectTypes[1], Priorities[1], "Замечено ослабление элемента крепления.", DateTime.Today.AddDays(-1));
        AddDefect(Sections[1], "Опора 18", DefectTypes[1], Priorities[2], "Требуется дополнительный осмотр крепления.", DateTime.Today.AddDays(-2));
        AddDefect(Sections[2], "Пролёт 33–34", DefectTypes[3], Priorities[0], "Растительность рядом с трассой.", DateTime.Today.AddDays(-3));
        AddDefect(Sections[0], "Опора 42", DefectTypes[2], Priorities[1], "Повреждена внешняя маркировка муфты.", DateTime.Today.AddDays(-4));
        AddDefect(Sections[2], "Опора 120", DefectTypes[4], Priorities[0], "Требуется обновить информационную бирку.", DateTime.Today.AddDays(-5));
    }

    private static void AddWork(int id, string title, int section, string location,
        string description, int days, WorkStatus status)
    {
        Works.Add(new WorkOrder { Number = $"ТО-{id:000}", Title = title,
            Section = Sections[section], Location = location, Description = description,
            DueDate = DateTime.Today.AddDays(days), Status = status });
    }

    public static Defect AddDefect(string section, string location, string type,
        string priority, string description, DateTime? date = null)
    {
        var defect = new Defect { Number = $"ДФ-{Defects.Count + 1:000}",
            Section = section, Location = location, Type = type, Priority = priority,
            Description = description, CreatedAt = date ?? DateTime.Now };
        Defects.Add(defect);
        return defect;
    }
}
