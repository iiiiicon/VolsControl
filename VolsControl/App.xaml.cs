namespace VolsControl;
public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var navigation = new NavigationPage(new MainPage())
        {
            BarBackgroundColor = Color.FromArgb("#123B58"),
            BarTextColor = Colors.White
        };
        return new Window(navigation);
    }
}
