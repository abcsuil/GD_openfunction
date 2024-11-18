using ElApp.Extensions.UserMgt;
using ElApp.Services.MsgBox;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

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
                messageBox.Error(ElApp.Resources.ResourceExtension.Instance.Msg_UserNameNoEmpty);
                return;
            }

            if (state < 0)
            {
                messageBox.Error(ElApp.Resources.ResourceExtension.Instance.Msg_NeedSelectRoleStatus);
                return;
            }

            if (role < 0)
            {
                messageBox.Error(ElApp.Resources.ResourceExtension.Instance.Msg_NeedSelectRole);
                return;
            }

            if (Role.Administrator != userMgt!.CurrentRole)
            {
                messageBox.Fatal(ElApp.Resources.ResourceExtension.Instance.Msg_InsufficientAuthority + $"{Role.Administrator}" + ElApp.Resources.ResourceExtension.Instance.Msg_InsufficientAuthorityExt);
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
                messageBox.Error(ElApp.Resources.ResourceExtension.Instance.Msg_FailToAdd + $"{ex.Message}");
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
                    messageBox.Error(ElApp.Resources.ResourceExtension.Instance.Msg_OldPassNoEmpty);
                    return false;
                }

                if (string.IsNullOrEmpty(newPassword))
                {
                    messageBox.Error(ElApp.Resources.ResourceExtension.Instance.Msg_NewPassNoEmpty);
                }

                var info = this.userInfo.FirstOrDefault(n => n.UserName == userName);
                if (oldPassword != info.Password)
                {
                    messageBox.Error(ElApp.Resources.ResourceExtension.Instance.Msg_OldPassIncorrect);
                    return false;
                }
            }
            else
            {
                if (string.IsNullOrEmpty(newPassword))
                {
                    messageBox.Error(ElApp.Resources.ResourceExtension.Instance.Msg_NewPassNoEmpty);
                    return false;
                }
            }

            return true;
        }
    }
}
