using VolsControl.Services;
namespace VolsControl.Pages;

public partial class DefectsPage : ContentPage
{
    public DefectsPage() => InitializeComponent();
    protected override void OnAppearing()
    {
        base.OnAppearing();
        DefectsList.ItemsSource = DemoData.Defects.OrderByDescending(d => d.CreatedAt).ToList();
        CountLabel.Text = $"Всего записей: {DemoData.Defects.Count}";
    }
    private async void OnNewClicked(object sender, EventArgs e) => await Navigation.PushAsync(new NewDefectPage());
}
