using ElApp.Extensions;
using System.Data.SQLite;

namespace ElApp.Services
{
    public class AlarmSqliteEfWrite : IAlarmEfWrite
    {
        //public async void WriteAlarmEf(AlarmTextItem item)
        //{
        //    var myDbContext = new ElAppContext();
        //    var newEntry = new Alarm()
        //    {
        //        Number = item.Number,
        //        Date = item.Date,
        //        Time = item.Time,
        //        AlarmObject = item.AlarmObject,
        //        Msg = item.Msg,
        //    };

        //    await myDbContext.Alarms.AddAsync(newEntry);
        //    myDbContext.SaveChanges();
        //}

        private string connString = "Data Source=ElApp.db";

        public void WriteAlarmEf(AlarmTextItem item)
        {
            using (var sql = new SQLiteConnection(connString))
            {
                sql.Open();
                var cmd = sql.CreateCommand();
                cmd.CommandText = $"INSERT INTO Alarm VALUES('{item.Number}','{item.Date}', '{item.Time}', '{item.AlarmObject}', '{item.Msg}')";
                cmd.ExecuteNonQuery();
            }
        }
    }
}
