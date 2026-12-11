using VolsControl.Services;
namespace VolsControl.Pages;

public partial class NewDefectPage : ContentPage
{
    private bool saving;
    public NewDefectPage()
    {
        InitializeComponent();
        SectionPicker.ItemsSource = DemoData.Sections;
        TypePicker.ItemsSource = DemoData.DefectTypes;
        PriorityPicker.ItemsSource = DemoData.Priorities;
    }
    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (saving) return;
        string location = LocationEntry.Text?.Trim() ?? "";
        string description = DescriptionEditor.Text?.Trim() ?? "";
        string error = SectionPicker.SelectedIndex < 0 ? "Выберите участок." :
            location.Length == 0 ? "Укажите место дефекта." :
            TypePicker.SelectedIndex < 0 ? "Выберите вид дефекта." :
            PriorityPicker.SelectedIndex < 0 ? "Выберите приоритет." :
            description.Length == 0 ? "Введите описание дефекта." : "";
        ErrorLabel.Text = error;
        ErrorLabel.IsVisible = error.Length > 0;
        if (error.Length > 0) return;
        saving = true;
        SaveButton.IsEnabled = false;
        var defect = DemoData.AddDefect((string)SectionPicker.SelectedItem, location,
            (string)TypePicker.SelectedItem, (string)PriorityPicker.SelectedItem, description);
        await DisplayAlertAsync("Сохранено", $"Дефект {defect.Number} добавлен в журнал.", "OK");
        await Navigation.PopAsync();
    }
    private async void OnCancelClicked(object sender, EventArgs e)
    {
        if (!saving) await Navigation.PopAsync();
    }
}
