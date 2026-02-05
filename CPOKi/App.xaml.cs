using CPOKi.Platforms.Android;

namespace CPOKi;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();

		MainPage = new AppShell();
	}
    protected override Window CreateWindow(IActivationState activationState)
    {
		Window window = base.CreateWindow(activationState);
        window.Created += async(sender,eventArgs)=> 
		 {
            PermissionStatus status = await Permissions.RequestAsync<NotificationPermission>();
        };
		return window;
    }

}
