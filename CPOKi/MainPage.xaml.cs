namespace CPOKi;
using System.Threading;
using System.Collections.ObjectModel;
using System.IO;
using Android.App;
using Android.Content;
using CPOKi.Platforms.Android;


public partial class MainPage : ContentPage
{
    ObservableCollection<Record> records = new ObservableCollection<Record>();

    INotificationManagerServ notificationManager =
        App.Current?.Windows[0].Page?.Handler?.MauiContext?.Services.GetService<INotificationManagerServ>();

    public MainPage()
	{
        InitializeComponent();

        records = GetList();
       
        Records.ItemTemplate = new DataTemplate(() =>
        {
            Label Name = new Label { FontSize = 16 };
            Name.SetBinding(Label.TextProperty, "Name");
            Label Time = new Label { FontSize = 16 };
            Time.SetBinding(Label.TextProperty, "Time"); 
            MenuItem Menu = new MenuItem { Text = "Delete",
                IsDestructive = true };
            Menu.Clicked += Menu_Clicked;
            ViewCell viewCell = new ViewCell
            {

                View = new StackLayout
                {
                    Padding = new Thickness(0, 5),
                    Orientation = StackOrientation.Vertical,
                
                    Children = { Name, Time }
                }

                };
            DataTrigger trigger = new DataTrigger(typeof(View))
            {
                Binding = new Binding { Source = DateTime.Parse(Time.Text) - DateTime.Now, Path = "Time.Text" },
                Value = 0,
            };
            trigger.Setters.Add(new Setter { Property = View.BackgroundColorProperty, Value = Colors.Red });
            viewCell.View.Triggers.Add(trigger);
            viewCell.ContextActions.Add(Menu);
            return viewCell;
        }); 
        Records.ItemsSource = records;
        BindingContext = this;

    }
    private void Menu_Clicked(object sender, EventArgs e)
    {
        MenuItem menuItem = sender as MenuItem;
        records.Remove((Record)menuItem.BindingContext);
        SaveList(records);
    }

    private void OnCounterClicked(object sender, EventArgs e)
    {
        records.Add(new Record(EntryName.Text, new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, Timepick.Time.Hours, Timepick.Time.Minutes, 0).AddDays(Convert.ToDouble(Days.Text))));
        notificationManager.SendNotification(EntryName.Text, "скоро испортится", new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, Timepick.Time.Hours, Timepick.Time.Minutes, 0).AddDays(Convert.ToDouble(Days.Text)));
        
        SaveList(records);
    }
    private void SaveList(ObservableCollection<Record> records)
    {
        StreamWriter sr = new StreamWriter(AppDomain.CurrentDomain.BaseDirectory.ToString()+"/List.txt");
        for (int i = 0; i < records.Count(); i++) {

            sr.WriteLine(records[i].Name);
            sr.WriteLine(records[i].Time.ToString());
           
        }

        sr.Close();
    }
    private ObservableCollection<Record> GetList()
    {

        StreamReader sr;
        if (File.Exists(AppDomain.CurrentDomain.BaseDirectory.ToString() + "/List.txt"))
        {

            sr = new StreamReader(AppDomain.CurrentDomain.BaseDirectory.ToString() + "/List.txt");
           
        }
        else
        {
            File.AppendText(AppDomain.CurrentDomain.BaseDirectory.ToString() + "/List.txt");

            sr = new StreamReader(AppDomain.CurrentDomain.BaseDirectory.ToString() + "/List.txt");
        }
        ObservableCollection<Record> records = new ObservableCollection<Record>();
        string line = sr.ReadLine();
        while (line!=null)
        {
            Record record = new Record();
            record.Name = line;
            line = sr.ReadLine();
            record.Time = Convert.ToDateTime(line);
            records.Add(record);
            line = sr.ReadLine();
        }    
        return records;
    }
    long GetNotifyTime(DateTime notifyTime)
    {
        DateTime utcTime = TimeZoneInfo.ConvertTimeToUtc(notifyTime);
        double epochDiff = (new DateTime(1970, 1, 1) - DateTime.MinValue).TotalSeconds;
        long utcAlarmTime = utcTime.AddSeconds(-epochDiff).Ticks / 10000;
        return utcAlarmTime; // milliseconds
    }
}