using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.Core
{
    internal class DialogViewModel : BindableBase, IDialogAware
    {
        public string Title { get; set; }

        public DialogCloseListener RequestClose => throw new NotImplementedException();

        /// <summary>
        /// 是否允许关闭弹窗
        /// </summary>
        /// <returns></returns>
        public bool CanCloseDialog()
        {
            return true;
        }

        /// <summary>
        /// 弹窗关闭时执行
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        public void OnDialogClosed()
        {

        }
        /// <summary>
        /// 弹窗打开时执行
        /// </summary>
        /// <param name="parameters"></param>
        /// <exception cref="NotImplementedException"></exception>

        public void OnDialogOpened(IDialogParameters parameters)
        {

        }
    }
}
