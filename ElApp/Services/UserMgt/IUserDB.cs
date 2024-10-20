using ElApp.Extensions.UserMgt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.Services.UserMgt
{
    public interface IUserDB
    {
        UserInfo Login(string name, string password);

        void Logout();

        void ModifyPassword(string name, string newPassword);

        void ModifyRole(string name, int role);

        void FreezeAccount(string name, bool freeze);

        void AddUser(UserInfo info);

        void DeleteUser(string name);

        List<UserInfo> GetAllUsers();
    }
}
