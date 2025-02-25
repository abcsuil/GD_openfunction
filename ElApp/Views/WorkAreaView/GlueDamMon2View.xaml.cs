using ElApp.Extensions.NVR;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Media;
using UserControl = System.Windows.Controls.UserControl;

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
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;


        // Ctor
        public GlueDamMon2View()
        {
            InitializeComponent();

            LoadNVR();

            pictureBox3 = pictureHost3.Child as PictureBox;
            pictureBox3.MouseDoubleClick += PictureBox3_MouseDoubleClick;
            pictureBox4 = pictureHost4.Child as PictureBox;
            pictureBox4.MouseDoubleClick += PictureBox4_MouseDoubleClick;

            RemoveButtonStylus();
        }


        // Functions
        private void RemoveButtonStylus()
        {
            System.Windows.Controls.Primitives.ButtonBase[] buttons = new System.Windows.Controls.Primitives.ButtonBase[]
            {
                DrSidePlatePlusBtn,
                DrSidePlateMinusBtn,
                OpSidePlatePlusBtn,
                OpSidePlateMinusBtn,
                DrSidePlatePlus2Btn,
                OpSidePlatePlus2Btn,
                DrSidePlateMinus2Btn,
                OpSidePlateMinus2Btn
            };
            foreach (var item in buttons)
            {
                System.Windows.Input.Stylus.SetIsFlicksEnabled(item, false);
                System.Windows.Input.Stylus.SetIsPressAndHoldEnabled(item, false);
                System.Windows.Input.Stylus.SetIsTapFeedbackEnabled(item, false);
                System.Windows.Input.Stylus.SetIsTouchFeedbackEnabled(item, false);
            }

        }

        private void PictureBox3_MouseDoubleClick(object? sender, MouseEventArgs e)
        {
            viewBox3.Width = 1312;
            viewBox3.Height = 738;
            viewBox3.RenderTransform = new TranslateTransform(0, 150);
            viewBox4.Visibility = Visibility.Collapsed;
            pictureBox3.MouseDoubleClick -= PictureBox3_MouseDoubleClick;
            pictureBox3.MouseDoubleClick += PictureBox3_MouseDoubleClick2;

            DrSidePlatePlusBtn.Visibility = Visibility.Collapsed;
            DrSidePlateMinusBtn.Visibility = Visibility.Collapsed;
            OpSidePlatePlusBtn.Visibility = Visibility.Collapsed;
            OpSidePlateMinusBtn.Visibility = Visibility.Collapsed;
            DrSidePlatePlus2Btn.Visibility = Visibility.Visible;
            DrSidePlateMinus2Btn.Visibility = Visibility.Visible;
            OpSidePlatePlus2Btn.Visibility = Visibility.Collapsed;
            OpSidePlateMinus2Btn.Visibility = Visibility.Collapsed;
            DrSideTxt.Visibility = Visibility.Collapsed;
            OpSideTxt.Visibility = Visibility.Collapsed;
        }

        private void PictureBox3_MouseDoubleClick2(object? sender, MouseEventArgs e)
        {
            viewBox3.Width = 848;
            viewBox3.Height = 477;
            viewBox3.RenderTransform = new TranslateTransform(-440, -10);
            viewBox4.Visibility = Visibility.Visible;
            pictureBox3.MouseDoubleClick -= PictureBox3_MouseDoubleClick2;
            pictureBox3.MouseDoubleClick += PictureBox3_MouseDoubleClick;

            DrSidePlatePlusBtn.Visibility = Visibility.Visible;
            DrSidePlateMinusBtn.Visibility = Visibility.Visible;
            OpSidePlatePlusBtn.Visibility = Visibility.Visible;
            OpSidePlateMinusBtn.Visibility = Visibility.Visible;
            DrSidePlatePlus2Btn.Visibility = Visibility.Collapsed;
            DrSidePlateMinus2Btn.Visibility = Visibility.Collapsed;
            OpSidePlatePlus2Btn.Visibility = Visibility.Collapsed;
            OpSidePlateMinus2Btn.Visibility = Visibility.Collapsed;
            DrSideTxt.Visibility = Visibility.Visible;
            OpSideTxt.Visibility = Visibility.Visible;
        }

        private void PictureBox4_MouseDoubleClick(object? sender, MouseEventArgs e)
        {
            viewBox4.Width = 1312;
            viewBox4.Height = 738;
            viewBox4.RenderTransform = new TranslateTransform(0, 150);
            viewBox3.Visibility = Visibility.Collapsed;
            pictureBox4.MouseDoubleClick -= PictureBox4_MouseDoubleClick;
            pictureBox4.MouseDoubleClick += PictureBox4_MouseDoubleClick2;

            DrSidePlatePlusBtn.Visibility = Visibility.Collapsed;
            DrSidePlateMinusBtn.Visibility = Visibility.Collapsed;
            OpSidePlatePlusBtn.Visibility = Visibility.Collapsed;
            OpSidePlateMinusBtn.Visibility = Visibility.Collapsed;
            DrSidePlatePlus2Btn.Visibility = Visibility.Collapsed;
            DrSidePlateMinus2Btn.Visibility = Visibility.Collapsed;
            OpSidePlatePlus2Btn.Visibility = Visibility.Visible;
            OpSidePlateMinus2Btn.Visibility = Visibility.Visible;
            DrSideTxt.Visibility = Visibility.Collapsed;
            OpSideTxt.Visibility = Visibility.Collapsed;
        }

        private void PictureBox4_MouseDoubleClick2(object? sender, MouseEventArgs e)
        {
            viewBox4.Width = 848;
            viewBox4.Height = 477;
            viewBox4.RenderTransform = new TranslateTransform(440, -10);
            viewBox3.Visibility = Visibility.Visible;
            pictureBox4.MouseDoubleClick -= PictureBox4_MouseDoubleClick2;
            pictureBox4.MouseDoubleClick += PictureBox4_MouseDoubleClick;

            DrSidePlatePlusBtn.Visibility = Visibility.Visible;
            DrSidePlateMinusBtn.Visibility = Visibility.Visible;
            OpSidePlatePlusBtn.Visibility = Visibility.Visible;
            OpSidePlateMinusBtn.Visibility = Visibility.Visible;
            DrSidePlatePlus2Btn.Visibility = Visibility.Collapsed;
            DrSidePlateMinus2Btn.Visibility = Visibility.Collapsed;
            OpSidePlatePlus2Btn.Visibility = Visibility.Collapsed;
            OpSidePlateMinus2Btn.Visibility = Visibility.Collapsed;
            DrSideTxt.Visibility = Visibility.Visible;
            OpSideTxt.Visibility = Visibility.Visible;
        }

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
