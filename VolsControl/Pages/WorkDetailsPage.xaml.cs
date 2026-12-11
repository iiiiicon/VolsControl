using VolsControl.Models;
namespace VolsControl.Pages;

public partial class WorkDetailsPage : ContentPage
{
    private readonly WorkOrder work;
    public WorkDetailsPage(WorkOrder work)
    {
        this.work = work;
        InitializeComponent();
        NumberLabel.Text = work.Number;
        TitleLabel.Text = work.Title;
        SectionLabel.Text = work.Section;
        LocationLabel.Text = work.Location;
        DueLabel.Text = work.DueDate.ToString("dd.MM.yyyy");
        DescriptionLabel.Text = work.Description;
        RefreshStatus();
    }
    private void RefreshStatus()
    {
        StatusLabel.Text = work.StatusText;
        StatusLabel.TextColor = work.StatusColor;
        ActionButton.IsVisible = work.Status != WorkStatus.Completed;
        DoneLabel.IsVisible = work.Status == WorkStatus.Completed;
        ActionButton.Text = work.Status == WorkStatus.Planned ? "Начать работу" : "Завершить работу";
    }
    private async void OnChangeStatus(object sender, EventArgs e)
    {
        ActionButton.IsEnabled = false;
        try
        {
            if (work.Status == WorkStatus.Planned) work.Status = WorkStatus.InProgress;
            else if (work.Status == WorkStatus.InProgress &&
                await DisplayAlertAsync("Завершение", "Подтвердите выполнение работы.", "Завершить", "Отмена"))
                work.Status = WorkStatus.Completed;
            RefreshStatus();
        }
        finally { ActionButton.IsEnabled = true; }
    }
    private async void OnBackClicked(object sender, EventArgs e) => await Navigation.PopAsync();
}
