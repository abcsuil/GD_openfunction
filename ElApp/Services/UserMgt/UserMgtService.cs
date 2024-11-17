using ElApp.Extensions.UserMgt;
using ElApp.Services.MsgBox;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ElApp.Services.UserMgt
{
    public class UserMgtService
    {
        // Fields
        private readonly UserMgt? userMgt;
        public IMessageBox messageBox;
        List<UserInfo> userInfo;


        // Ctor
        public UserMgtService(UserMgt userMgt, IMessageBox messageBox)
        {
            this.messageBox = messageBox;
            this.userMgt = userMgt;
        }


        // Functions
        public void AddUser(string userName, int state, int role)
        {
            if (null == userName)
            {
                if ("zh-CN" == ElApp.Resources.ResourceExtension.Instance.CurrentCulture)
                    messageBox.Error("用户名不能为空");
                else if ("en-US" == ElApp.Resources.ResourceExtension.Instance.CurrentCulture)
                    messageBox.Error("User name cannnot be empty");
                return;
            }

            if (state < 0)
            {
                messageBox.Error("需要选择角色状态");
                return;
            }

            if (role < 0)
            {
                messageBox.Error("需要选择角色");
                return;
            }

            if (Role.Administrator != userMgt!.CurrentRole)
            {
                messageBox.Fatal($"权限不足需要 {Role.Administrator} 权限！");
                return;
            }

            try
            {
                userMgt.Operate.AddUser(new UserInfo()
                {
                    UserName = userName,
                    State = (State)state,
                    Role = (Role)role
                });
            }
            catch (Exception ex)
            {
                messageBox.Error($"添加失败，原因为{ex.Message}");
            }
        }

        public List<UserItem> GetAllUserInfo()
        {
            var list = new List<UserItem>();

            var info = userMgt.Operate.GetAllUsers();

            if (Role.Administrator == userMgt!.CurrentRole)
            {
                foreach (var user in info)
                {
                    list.Add(new UserItem()
                    {
                        Name = user.UserName,
                        State = user.State.DescToText(),
                        Role = user.Role.DescToText()
                    });
                }
            }
            else
            {
                var user = info.FirstOrDefault(n => n.UserName == userMgt.CurrentUser);

                list.Add(new UserItem()
                {
                    Name = user.UserName,
                    State = user.State.DescToText(),
                    Role = user.Role.DescToText()
                });
            }

            userInfo = info;
            return list;
        }

        public bool CheckPassword(string userName, string oldPassword, string newPassword, bool isCheckOld = true)
        {
            if (isCheckOld)
            {
                if (string.IsNullOrEmpty(oldPassword))
                {
                    messageBox.Error("旧密码不能为空");
                    return false;
                }

                if (string.IsNullOrEmpty(newPassword))
                {
                    messageBox.Error("新密码不能为空");
                }

                var info = this.userInfo.FirstOrDefault(n => n.UserName == userName);
                if (oldPassword != info.Password)
                {
                    messageBox.Error("旧密码不正确");
                    return false;
                }
            }
            else
            {
                if (string.IsNullOrEmpty(newPassword))
                {
                    messageBox.Error("新密码不能为空");
                    return false;
                }
            }

            return true;
        }
    }
}
