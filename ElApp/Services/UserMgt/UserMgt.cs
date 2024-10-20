using Prism.Mvvm;
using System;
using System.ComponentModel;
using System.Reflection;

namespace ElApp.Services.UserMgt
{
    // Enumerations
    public enum Role
    {
        [Description("管理员")]
        Administrator,
        [Description("技术员")]
        Technician,
        [Description("操作员")]
        Operator
    }

    public enum ErrInfo
    {
        [Description("用户名不存在")]
        UserDoesNotExist,
        [Description("密码错误")]
        IncorrectPassword
    }

    public enum State
    {
        [Description("正常")]
        Normal,
        [Description("冻结")]
        Freeze
    }


    public static class UserMgtExtend
    {
        public static string ToChineseText(this Enum enm)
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
