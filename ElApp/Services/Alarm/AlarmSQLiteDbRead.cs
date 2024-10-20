using ElApp.Extensions.Alarm;
using System.Collections.Generic;
using System.Data.SQLite;

namespace ElApp.Services.Alarm
{
    public class AlarmSQLiteDbRead : IAlarmDbRead
    {
        //public List<AlarmTextItem> ReadAlarmDb(string startDate, string endDate)
        //{
        //    var items = new List<AlarmTextItem>();

        //    using (var myDbContext = new ElAppContext())
        //    {
        //        var data = myDbContext.Alarms.FromSql($"SELECT * FROM Alarm WHERE Date >= '{startDate}' AND Date <= '{endDate}' ORDER BY Date ASC, Time ASC;").ToList();

        //        foreach (var alarm in data)
        //        {
        //            var newEntry = new AlarmTextItem(alarm.Number, alarm.Date, alarm.Time, alarm.AlarmObject, alarm.Msg);

        //            items.Add(newEntry);
        //        }
        //    }
        //    return items;
        //}

        #region Sql
        private string connString = "Data Source=ElApp.db";

        public List<AlarmTextItem> ReadAlarmDb(string startDate, string endDate)
        {
            var items = new List<AlarmTextItem>();

            using (var sql = new SQLiteConnection(connString))
            {
                sql.Open();
                var cmd = sql.CreateCommand();
                cmd.CommandText = $"SELECT * FROM Alarm WHERE Date >= '{startDate}' AND Date <= '{endDate}' ORDER BY Date ASC, Time ASC;";
                var data = cmd.ExecuteReader();

                if (data != null)
                {
                    while (data.Read())
                    {
                        items.Add(new AlarmTextItem(data.GetString(0), data.GetString(1), data.GetString(2), data.GetString(3), data.GetString(4)));
                    }
                }
            }
            return items;
        }
        #endregion
    }
}
