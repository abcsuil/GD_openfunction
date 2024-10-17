using System.Windows.Media;

namespace ElApp.AlarmBar
{
    public class Alarm
    {
        public string Type { get; set; }
        public string Message { get; set; }
        public Brush Background { get; set; }
        public SolidColorBrush Foreground { get; set; }
    }
}
