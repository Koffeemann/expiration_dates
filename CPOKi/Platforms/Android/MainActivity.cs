using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using CPOKi.Platforms.Android;

namespace CPOKi;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        CreateNotificationFromIntent(Intent);
    }

    protected override void OnNewIntent(Intent? intent)
    {
        base.OnNewIntent(intent);

        CreateNotificationFromIntent(intent);
    }

    static void CreateNotificationFromIntent(Intent intent)
    {
        if (intent?.Extras != null)
        {
            string title = intent.GetStringExtra(CPOKi.Platforms.Android.NotificationManagerServ.TitleKey);
            string message = intent.GetStringExtra(CPOKi.Platforms.Android.NotificationManagerServ.MessageKey);

            var service = IPlatformApplication.Current.Services.GetService<INotificationManagerServ>();
            service.ReceiveNotification(title, message);
        }
    }
}
