using System.Windows.Media;

namespace ElApp.Alarm
{
    public class Alarm
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public Brush Background { get; set; }
        public SolidColorBrush Foreground { get; set; }
    }
}
