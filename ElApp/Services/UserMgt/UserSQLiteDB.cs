using ElApp.Extensions.UserMgt;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.Services.UserMgt
{
    public class UserSQLiteDB : IUserDB
    {
        // Fields
        string connString = "Data Source=./ElApp.db";


        // Functions
        public void AddUser(UserInfo info)
        {
            using (var sql = new SQLiteConnection(connString))
            {
                sql.Open();
                var cmd = sql.CreateCommand();
                cmd.CommandText = $"INSERT INTO User VALUES('{info.UserName}','{(int)info.State}','{(int)info.Role}','123456')";
                var ret = cmd.ExecuteNonQuery();
            }
        }

        public void DeleteUser(string name)
        {
            using (var sql = new SQLiteConnection(connString))
            {
                sql.Open();
                var cmd = sql.CreateCommand();
                cmd.CommandText = $"DELETE from User where Name = '{name}'";
                var ret = cmd.ExecuteNonQuery();
            }
        }

        public void FreezeAccount(string name, bool freeze)
        {
            using (var sql = new SQLiteConnection(connString))
            {
                sql.Open();
                var cmd = sql.CreateCommand();
                cmd.CommandText = $"UPDATE User set State='{(freeze ? 1 : 0)}' where Name = '{name}'";
                var ret = cmd.ExecuteNonQuery();
            }
        }

        public List<UserInfo> GetAllUsers()
        {
            var list = new List<UserInfo>();

            using (var sql = new SQLiteConnection(connString))
            {
                sql.Open();
                var cmd = sql.CreateCommand();
                cmd.CommandText = $"SELECT * FROM User";
                var ret = cmd.ExecuteReader();

                if (ret.HasRows)
                {
                    while (ret.Read())
                    {
                        list.Add(new UserInfo()
                        {
                            UserName = ret.GetString(0),
                            State = (State)int.Parse(ret.GetString(1)),
                            Role = (Role)int.Parse(ret.GetString(2)),
                            Password = ret.GetString(3)
                        });
                    }
                }
            }

            return list;
        }

        public UserInfo Login(string name, string password)
        {
            var info = new UserInfo();

            using (var sql = new SQLiteConnection(connString))
            {
                sql.Open();
                var cmd = sql.CreateCommand();
                cmd.CommandText = $"SELECT * FROM User WHERE Name = '{name}'";
                var ret = cmd.ExecuteReader();

                info.VerifOk = true;

                if (ret.HasRows)
                {
                    ret.Read();
                    info.UserName = ret.GetString(0);
                    info.State = (State)int.Parse(ret.GetString(1));
                    info.Role = (Role)int.Parse(ret.GetString(2));
                    info.Password = ret.GetString(3);

                    info.VerifOk = info.State == State.Freeze ? false : true;

                    if (info.Password != password)
                    {
                        info.ErrInfo = ErrInfo.IncorrectPassword;
                        info.VerifOk = false;
                    }
                }
                else
                {
                    info.ErrInfo = ErrInfo.UserDoesNotExist;
                    info.VerifOk = false;
                }
            }

            return info;
        }

        public void Logout()
        {
        }

        public void ModifyPassword(string name, string newPassword)
        {
            using (var sql = new SQLiteConnection(connString))
            {
                sql.Open();
                var cmd = sql.CreateCommand();
                cmd.CommandText = $"UPDATE User set Password='{newPassword}' where Name = '{name}'";
                var ret = cmd.ExecuteNonQuery();
            }
        }

        public void ModifyRole(string name, int role)
        {
            using (var sql = new SQLiteConnection(connString))
            {
                sql.Open();
                var cmd = sql.CreateCommand();
                cmd.CommandText = $"UPDATE User set Role='{role}' where Name = '{name}'";
                var ret = cmd.ExecuteScalar();
            }
        }
    }
}
