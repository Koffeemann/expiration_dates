using Android.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPOKi.Platforms.Android
{
    [BroadcastReceiver(Enabled = true, Label = "Local Notifications Broadcast Receiver")]
    internal class AlarmHandler : BroadcastReceiver
    {
        public override void OnReceive(Context context, Intent intent)
        {
            if (intent?.Extras != null)
            {
                string title = intent.GetStringExtra(NotificationManagerServ.TitleKey);
                string message = intent.GetStringExtra(NotificationManagerServ.MessageKey);

                NotificationManagerServ manager = NotificationManagerServ.Instance ?? new NotificationManagerServ();
                manager.Show(title, message);
            }
        }

    }
}
