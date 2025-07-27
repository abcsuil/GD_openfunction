using Prism.Mvvm;
using System;
using System.ComponentModel;
using System.Reflection;

namespace ElApp.Services.UserMgt
{
    // Enumerations
    public enum Role
    {
        [Description("Administrator")]
        Administrator,
        [Description("Technician")]
        Technician,
        [Description("Operator")]
        Operator,
        [Description("None")]
        None
    }

    public enum ErrInfo
    {
        [Description("User doesn't exist")]
        UserDoesNotExist,
        [Description("Incorrect password")]
        IncorrectPassword
    }

    public enum State
    {
        [Description("Normal")]
        Normal,
        [Description("freeze")]
        Freeze
    }


    public static class UserMgtExtend
    {
        public static string DescToText(this Enum enm)
        {
            var type = enm.GetType();
            var fieldInfo = type.GetField(enm.ToString());
            var attibute = fieldInfo?.GetCustomAttribute(typeof(DescriptionAttribute)) as DescriptionAttribute;

            return attibute != null ? attibute.Description : "";
        }
    }


    public partial class UserMgt : BindableBase
    {
        // Fields
        private string currentInfo;


        // Properties
        public string CurrentUser { get; set; }

        public Role CurrentRole { get; set; }

        public IUserDB Operate { get; set; }

        public string CurrentInfo
        {
            get { return currentInfo; }
            set { SetProperty(ref currentInfo, value); }
        }


        // Ctor
        public UserMgt(IUserDB db)
        {
            this.Operate = db;
        }

    }
}
