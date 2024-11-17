using ElApp.Core;
using ElApp.Extensions.UserMgt;
using ElApp.Services.UserMgt;
using ElApp.Shared.Events;
using HandyControl.Controls;
using Prism.Commands;
using Prism.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ElApp.ViewModels.WorkAreaViewModel
{
    public partial class UserMgtViewModel : NavigationViewModel
    {
        // Fields
        private string? userName;
        private int state;
        private int role;
        private List<UserItem> userItems;
        private bool isVisibleModifyItem = true;
        private double modifyViewWidth = 0;
        private bool isModifyFreeze;
        private bool isModifyRole;
        private bool isModifyPassword;
        private int modifyRole;
        private string oldPassword;
        private string newPassword;
        private string modifyUserName;

        private readonly UserMgtService userMgtService;
        private readonly UserMgt userMgt;
        private readonly IEventAggregator eventAggregator;
        private UserItem selectItem;


        // Properties
        public string? UserName
        {
            get { return userName; }
            set { SetProperty(ref userName, value); }
        }

        public int State
        {
            get { return state; }
            set { SetProperty(ref state, value); }
        }

        public int Role
        {
            get { return role; }
            set { SetProperty(ref role, value); }
        }

        public List<UserItem> UserItems
        {
            get { return userItems; }
            set { SetProperty(ref userItems, value); }
        }

        public bool IsVisibleModifyItem
        {
            get { return isVisibleModifyItem; }
            set { SetProperty(ref isVisibleModifyItem, value); }
        }

        public double ModifyViewWidth
        {
            get { return modifyViewWidth; }
            set { SetProperty(ref modifyViewWidth, value); }
        }

        public bool IsModifyFreeze
        {
            get { return isModifyFreeze; }
            set { SetProperty(ref isModifyFreeze, value); }
        }

        public bool IsModifyRole
        {
            get { return isModifyRole; }
            set { SetProperty(ref isModifyRole, value); }
        }

        public bool IsModifyPassword
        {
            get { return isModifyPassword; }
            set { SetProperty(ref isModifyPassword, value); }
        }

        public int ModifyRole
        {
            get { return modifyRole; }
            set { SetProperty(ref modifyRole, value); }
        }

        public string OldPassword
        {
            get { return oldPassword; }
            set { SetProperty(ref oldPassword, value); }
        }

        public string NewPassword
        {
            get { return newPassword; }
            set { SetProperty(ref newPassword, value); }
        }

        public string ModifyUserName
        {
            get { return modifyUserName; }
            set { SetProperty(ref modifyUserName, value); }
        }

        public DelegateCommand AddUserCommand { get; private set; }
        public DelegateCommand<object> DeleteItemCommand { get; private set; }
        public DelegateCommand<object> ModifyItemCommand { get; private set; }
        public DelegateCommand ModifyConfirmCommand { get; private set; }
        public DelegateCommand ModifyExitCommand { get; private set; }


        // Ctor
        public UserMgtViewModel(UserMgtService userMgtService, UserMgt userMgt, IEventAggregator eventAggregator)
        {
            this.userMgtService = userMgtService;
            this.eventAggregator = eventAggregator;
            this.userMgt = userMgt;

            AddUserCommand = new DelegateCommand(AddUser);
            DeleteItemCommand = new DelegateCommand<object>(DeleteItem);
            ModifyItemCommand = new DelegateCommand<object>(ModifyItem);
            ModifyConfirmCommand = new DelegateCommand(ModifyConfirm);
            ModifyExitCommand = new DelegateCommand(ModifyExit);

            UserItems = GetAllUserInfo();
            this.eventAggregator.GetEvent<LoginMsgEvent>().Subscribe(LoginEvent, arg => arg.Code == 300);
        }


        // Functions
        private void AddUser()
        {
            this.userMgtService.AddUser(UserName, State, Role);
            UserItems = GetAllUserInfo();
        }

        private void DeleteItem(object obj)
        {
            selectItem = (UserItem)obj;
            if (selectItem.Name == this.userMgt.CurrentUser)
            {
                this.userMgtService.messageBox.Info("不能删除自己");
                return;
            }
            this.userMgt.Operate.DeleteUser(selectItem.Name);
            UserItems = GetAllUserInfo();
        }

        private void ModifyItem(object obj)
        {
            selectItem = (UserItem)obj;
            ModifyUserName = selectItem.Name;
            ModifyViewWidth = 450;

            if (Services.UserMgt.Role.Administrator == this.userMgt.CurrentRole)
            {
                IsVisibleModifyItem = true;
            }
            else
            {
                IsVisibleModifyItem = false;
            }
        }

        private void ModifyConfirm()
        {
            if (Services.UserMgt.Role.Administrator == this.userMgt.CurrentRole &&
                (Services.UserMgt.Role.Administrator.DescToText() == selectItem.Role &&
                selectItem.Name != this.userMgt.CurrentUser))
            {
                this.userMgtService.messageBox.Info(string.Format("{0}不能修改其他{0}",
                    Services.UserMgt.Role.Administrator.DescToText()));
                return;
            }

            if (Services.UserMgt.Role.Administrator == this.userMgt.CurrentRole)
            {
                this.userMgt.Operate.FreezeAccount(ModifyUserName, IsModifyFreeze);

                if (IsModifyRole)
                {
                    this.userMgt.Operate.ModifyRole(ModifyUserName, ModifyRole);
                }
            }

            if (IsModifyPassword)
            {
                if (Services.UserMgt.Role.Administrator == this.userMgt.CurrentRole)
                {
                    if (!this.userMgtService.CheckPassword(ModifyUserName, OldPassword, NewPassword, false))
                    {
                        return;
                    }
                }
                else
                {
                    if (!this.userMgtService.CheckPassword(ModifyUserName, OldPassword, NewPassword, true))
                    {
                        return;
                    }
                }
                this.userMgt.Operate.ModifyPassword(ModifyUserName, NewPassword);
            }

            UserItems = GetAllUserInfo();
        }

        private void ModifyExit()
        {
            ModifyViewWidth = 0;
            IsModifyFreeze = false;
            IsModifyPassword = false;
            IsModifyRole = false;
            IsVisibleModifyItem = false;
            OldPassword = "";
            NewPassword = "";
        }

        private List<UserItem> GetAllUserInfo()
        {
            var ret = this.userMgtService.GetAllUserInfo();

            foreach (var item in ret)
            {
                item.DeleteCommand = (DelegateCommand<object>)DeleteItemCommand;
                item.ModifyCommand = (DelegateCommand<object>)ModifyItemCommand;
            }

            return ret;
        }

        private void LoginEvent(LoginMsgModel model)
        {
            UserItems = GetAllUserInfo();
        }

    }
}
