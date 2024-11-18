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
                messageBox.Error(ElApp.Resources.ResourceExtension.Instance.Msg_UserNameNoEmpty);
                return false;
            }

            if (password == null)
            {
                messageBox.Error(ElApp.Resources.ResourceExtension.Instance.Msg_PassNoEmpty);
                return false;
            }

            var info = this.userMgt!.Operate.Login(name, password);

            if (!info.VerifOk)
            {
                if (State.Freeze == info.State)
                {
                    messageBox.Info(ElApp.Resources.ResourceExtension.Instance.Msg_UserFrozen);
                    return false;
                }

                if (ErrInfo.IncorrectPassword == info.ErrInfo)
                {
                    messageBox.Info(ElApp.Resources.ResourceExtension.Instance.Msg_WrongPass);
                    return false;
                }

                if (ErrInfo.UserDoesNotExist == info.ErrInfo)
                {
                    messageBox.Info(ElApp.Resources.ResourceExtension.Instance.Msg_UserNotExist);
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
