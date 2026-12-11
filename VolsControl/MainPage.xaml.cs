using VolsControl.Models;
using VolsControl.Services;
using VolsControl.Pages;
namespace VolsControl;

public partial class MainPage : ContentPage
{
    public MainPage() => InitializeComponent();
    protected override void OnAppearing()
    {
        base.OnAppearing();
        TodayLabel.Text = DateTime.Today.ToString("dd.MM.yyyy");
        PlannedLabel.Text = DemoData.Works.Count(w => w.Status == WorkStatus.Planned).ToString();
        ProgressLabel.Text = DemoData.Works.Count(w => w.Status == WorkStatus.InProgress).ToString();
        CompletedLabel.Text = DemoData.Works.Count(w => w.Status == WorkStatus.Completed).ToString();
        DefectsLabel.Text = DemoData.Defects.Count.ToString();
    }
    private async void OnWorksClicked(object sender, EventArgs e) => await Navigation.PushAsync(new WorksPage());
    private async void OnDefectsClicked(object sender, EventArgs e) => await Navigation.PushAsync(new DefectsPage());
}
