using Prism.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.Extensions.UserMgt
{
    public class UserItem
    {
        // Properties
        public string Name {  get; set; }

        public string State { get; set; }

        public string Role {  get; set; }

        public DelegateCommand<object> ModifyCommand { get; set; }

        public DelegateCommand<object> DeleteCommand { get; set; }


        // Ctor
        public UserItem() { }

        public UserItem(UserItem userItem)
        {
            Name = userItem.Name;
            State = userItem.State;
            Role = userItem.Role;
            ModifyCommand = userItem.ModifyCommand;
            DeleteCommand = userItem.DeleteCommand;
        }
    }
}
