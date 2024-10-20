using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ElApp.Shared.Events
{
    public class LoginMsgModel
    {
        public int Code { get; set; }
        public string Name {  get; set; }
        public int Role {  get; set; }
    }
}
