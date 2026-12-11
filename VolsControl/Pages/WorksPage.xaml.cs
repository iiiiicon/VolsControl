using VolsControl.Models;
using VolsControl.Services;
namespace VolsControl.Pages;

public partial class WorksPage : ContentPage
{
    private bool ready;
    private bool opening;
    public WorksPage()
    {
        InitializeComponent();
        StatusPicker.ItemsSource = new[] { "Все статусы", "Запланировано", "В работе", "Выполнено" };
        StatusPicker.SelectedIndex = 0;
        ready = true;
        Refresh();
    }
    protected override void OnAppearing() { base.OnAppearing(); Refresh(); }
    private void OnSearchChanged(object sender, TextChangedEventArgs e) => Refresh();
    private void OnStatusChanged(object sender, EventArgs e) => Refresh();
    private void Refresh()
    {
        if (!ready) return;
        string query = SearchEntry.Text?.Trim() ?? "";
        int filter = StatusPicker.SelectedIndex;
        var rows = DemoData.Works.Where(w =>
            (filter <= 0 || (int)w.Status == filter - 1) &&
            (query.Length == 0 || $"{w.Number} {w.Title} {w.Section} {w.Location}".Contains(query, StringComparison.OrdinalIgnoreCase)))
            .ToList();
        WorksList.ItemsSource = rows;
        CountLabel.Text = $"Найдено: {rows.Count}";
    }
    private async void OnWorkSelected(object sender, SelectionChangedEventArgs e)
    {
        if (opening || e.CurrentSelection.FirstOrDefault() is not WorkOrder work) return;
        opening = true;
        WorksList.SelectedItem = null;
        try { await Navigation.PushAsync(new WorkDetailsPage(work)); }
        finally { opening = false; }
    }
}
