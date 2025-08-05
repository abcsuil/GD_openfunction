using ElApp.Extensions.NVR;
using ElApp.Shared.Events;
using Prism.Events;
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
        private readonly IEventAggregator eventAggregator;

        private Int32 lRealHandle3 = -1;
        private Int32 lRealHandle4 = -1;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;


        // Ctor
        public GlueDamMon2View(IEventAggregator eventAggregator)
        {
            InitializeComponent();

            this.eventAggregator = eventAggregator;
            this.eventAggregator.GetEvent<NvrReconnectMsgEvent>().Subscribe(NvrReconnetAsync, arg => arg.Code == 100);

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

        private void GlueDamMon2View_Loaded(object sender, RoutedEventArgs e)
        {
            LoadNvrAsync();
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

        private async void LoadNvrAsync()
        {
            CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo3 = new CHCNetSDK.NET_DVR_PREVIEWINFO();
            lpPreviewInfo3.hPlayWnd = realPlayWnd3.Handle;//预览窗口
            lpPreviewInfo3.lChannel = Int16.Parse("35");//预te览的设备通道
            lpPreviewInfo3.dwStreamType = 0;//码流类型：0-主码流，1-子码流，2-码流3，3-码流4，以此类推
            lpPreviewInfo3.dwLinkMode = 0;//连接方式：0- TCP方式，1- UDP方式，2- 多播方式，3- RTP方式，4-RTP/RTSP，5-RSTP/HTTP 
            lpPreviewInfo3.bBlocked = true; //0- 非阻塞取流，1- 阻塞取流
            lpPreviewInfo3.dwDisplayBufNum = 1; //播放库播放缓冲区最大缓冲帧数
            lpPreviewInfo3.byProtoType = 0;
            lpPreviewInfo3.byPreviewMode = 0;

            CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo4 = new CHCNetSDK.NET_DVR_PREVIEWINFO();
            lpPreviewInfo4.hPlayWnd = realPlayWnd4.Handle;//预览窗口
            lpPreviewInfo4.lChannel = Int16.Parse("36");//预te览的设备通道
            lpPreviewInfo4.dwStreamType = 0;//码流类型：0-主码流，1-子码流，2-码流3，3-码流4，以此类推
            lpPreviewInfo4.dwLinkMode = 0;//连接方式：0- TCP方式，1- UDP方式，2- 多播方式，3- RTP方式，4-RTP/RTSP，5-RSTP/HTTP 
            lpPreviewInfo4.bBlocked = true; //0- 非阻塞取流，1- 阻塞取流
            lpPreviewInfo4.dwDisplayBufNum = 1; //播放库播放缓冲区最大缓冲帧数
            lpPreviewInfo4.byProtoType = 0;
            lpPreviewInfo4.byPreviewMode = 0;

            await Task.Run(() =>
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
                        lRealHandle3 = CHCNetSDK.NET_DVR_RealPlay_V40(GlueDamMonView.lUserID, ref lpPreviewInfo3, null/*RealData*/, pUser);
                    }

                    if (lRealHandle4 < 0)
                    {
                        IntPtr pUser = new IntPtr();//用户数据
                        lRealHandle4 = CHCNetSDK.NET_DVR_RealPlay_V40(GlueDamMonView.lUserID, ref lpPreviewInfo4, null/*RealData*/, pUser);
                    }
                }
            });
        }

        private async void NvrReconnetAsync(NvrReconnectMsgModel model)
        {
            await ClearNvr();

            LoadNvrAsync();
        }

        private async Task ClearNvr()
        {
            await Task.Run(() =>
            {
                if (lRealHandle3 >= 0)
                {
                    CHCNetSDK.NET_DVR_StopRealPlay(lRealHandle3);
                    lRealHandle3 = -1;
                }

                if (lRealHandle4 >= 0)
                {
                    CHCNetSDK.NET_DVR_StopRealPlay(lRealHandle4);
                    lRealHandle4 = -1;
                }
            });
        }
    }
}
