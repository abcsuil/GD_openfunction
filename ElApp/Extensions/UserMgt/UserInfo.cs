using ElApp.Services.UserMgt;
using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.Extensions.UserMgt
{
    public class UserInfo
    {
        // Properties
        public Role Role { get; set; }

        public bool VerifOk { get; set; }

        public ErrInfo ErrInfo { get; set; }

        public State State { get; set; }

        public string? UserName { get; set; }

        public string? Password { get; set; }

    }
}
