using ElApp.Extensions.NVR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ElApp.Views.WorkAreaView
{
    /// <summary>
    /// GlueDamMon2View.xaml 的交互逻辑
    /// </summary>
    public partial class GlueDamMon2View : UserControl
    {
        // Fields
        private Int32 lRealHandle3 = -1;
        private Int32 lRealHandle4 = -1;

        // Ctor
        public GlueDamMon2View()
        {
            InitializeComponent();

            LoadNVR();
        }


        // Functions
        private void LoadNVR()
        {
            CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo1 = new CHCNetSDK.NET_DVR_PREVIEWINFO();
            lpPreviewInfo1.hPlayWnd = realPlayWnd3.Handle;//预览窗口
            lpPreviewInfo1.lChannel = Int16.Parse("35");//预te览的设备通道
            lpPreviewInfo1.dwStreamType = 0;//码流类型：0-主码流，1-子码流，2-码流3，3-码流4，以此类推
            lpPreviewInfo1.dwLinkMode = 0;//连接方式：0- TCP方式，1- UDP方式，2- 多播方式，3- RTP方式，4-RTP/RTSP，5-RSTP/HTTP 
            lpPreviewInfo1.bBlocked = true; //0- 非阻塞取流，1- 阻塞取流
            lpPreviewInfo1.dwDisplayBufNum = 1; //播放库播放缓冲区最大缓冲帧数
            lpPreviewInfo1.byProtoType = 0;
            lpPreviewInfo1.byPreviewMode = 0;

            CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo2 = new CHCNetSDK.NET_DVR_PREVIEWINFO();
            lpPreviewInfo2.hPlayWnd = realPlayWnd4.Handle;//预览窗口
            lpPreviewInfo2.lChannel = Int16.Parse("36");//预te览的设备通道
            lpPreviewInfo2.dwStreamType = 0;//码流类型：0-主码流，1-子码流，2-码流3，3-码流4，以此类推
            lpPreviewInfo2.dwLinkMode = 0;//连接方式：0- TCP方式，1- UDP方式，2- 多播方式，3- RTP方式，4-RTP/RTSP，5-RSTP/HTTP 
            lpPreviewInfo2.bBlocked = true; //0- 非阻塞取流，1- 阻塞取流
            lpPreviewInfo2.dwDisplayBufNum = 1; //播放库播放缓冲区最大缓冲帧数
            lpPreviewInfo2.byProtoType = 0;
            lpPreviewInfo2.byPreviewMode = 0;

            Task.Run(() =>
            {
                if (GlueDamMonView.lUserID < 0)
                {
                    return;
                }
                else
                {
                    if (lRealHandle3 < 0)
                    {
                        IntPtr pUser = new IntPtr();//用户数据
                        lRealHandle3 = CHCNetSDK.NET_DVR_RealPlay_V40(GlueDamMonView.lUserID, ref lpPreviewInfo1, null/*RealData*/, pUser);
                    }

                    if (lRealHandle4 < 0)
                    {
                        IntPtr pUser = new IntPtr();//用户数据
                        lRealHandle4 = CHCNetSDK.NET_DVR_RealPlay_V40(GlueDamMonView.lUserID, ref lpPreviewInfo2, null/*RealData*/, pUser);
                    }
                }
            });
        }
    }
}
