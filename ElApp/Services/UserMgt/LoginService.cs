using DryIoc;
using DryIoc.Messages;
using ElApp.Services.MsgBox;
using ElApp.Shared.Events;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.Services.UserMgt
{
    public class LoginService
    {
        // Fields
        private readonly IMessageBox messageBox;
        private readonly UserMgt? userMgt;
        private readonly IEventAggregator eventAggregator;


        // Ctor
        public LoginService(IMessageBox messageBox, UserMgt userMgt, IEventAggregator eventAggregator)
        {
            this.messageBox = messageBox;
            this.userMgt = userMgt;
            this.eventAggregator = eventAggregator;
        }


        // Functions
        public bool Login(string? name, string? password)
        {
            if (name == null)
            {
                messageBox.Error("用户名不能为空", "错误");
                return false;
            }

            if (password == null)
            {
                messageBox.Error("密码不能为空", "错误");
                return false;
            }

            var info = this.userMgt!.Operate.Login(name, password);

            if (!info.VerifOk)
            {
                if (State.Freeze == info.State)
                {
                    messageBox.Info("该用户已被冻结", "提示");
                    return false;
                }

                if (ErrInfo.IncorrectPassword == info.ErrInfo)
                {
                    messageBox.Info("密码错误", "提示");
                    return false;
                }

                if (ErrInfo.UserDoesNotExist == info.ErrInfo)
                {
                    messageBox.Info("该用户不存在", "提示");
                    return false;
                }
            }

            this.userMgt.CurrentUser = info.UserName;
            this.userMgt.CurrentRole = info.Role;

            LoginMsgModel message = new LoginMsgModel()
            {
                Code = 300,
                Name = info.UserName,
                Role = (int)info.Role
            };
            eventAggregator.GetEvent<LoginMsgEvent>().Publish(message);

            return true;
        }
    }
}
