using ElApp.Extensions.NVR;
using ElApp.Services.MsgBox;
using ElApp.Shared.Events;
using Prism.Events;
using System;
using System.Configuration;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Media;
using UserControl = System.Windows.Controls.UserControl;

namespace ElApp.Views.WorkAreaView
{
    /// <summary>
    /// GlueDamMonView.xaml 的交互逻辑
    /// </summary>
    public partial class GlueDamMonView : UserControl
    {
        // Fields
        private readonly IMessageBox messageBox;
        private readonly IEventAggregator eventAggregator;

        bool initResult = false;
        private uint iLastErr = 0;
        public static Int32 lUserID = -1;
        private Int32 lRealHandle1 = -1;
        private Int32 lRealHandle2 = -1;
        private string? str;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;

        public CHCNetSDK.NET_DVR_USER_LOGIN_INFO struLogInfo;
        CHCNetSDK.LOGINRESULTCALLBACK LoginCallBack = null;
        public static CHCNetSDK.NET_DVR_DEVICEINFO_V40 DeviceInfo;


        // Ctor
        public GlueDamMonView(IMessageBox messageBox, IEventAggregator eventAggregator)
        {
            InitializeComponent();

            this.messageBox = messageBox;

            this.eventAggregator = eventAggregator;
            this.eventAggregator.GetEvent<NvrReconnectMsgEvent>().Subscribe(NvrReconnetAsync, arg => arg.Code == 100);

            // NVR initialization
            initResult = CHCNetSDK.NET_DVR_Init();
            if (false == initResult)
            {
                this.messageBox.Error(ElApp.Resources.ResourceExtension.Instance.Msg_NvrInitFailed);
                return;
            }

            //CHCNetSDK.NET_DVR_SetLogToFile(3, "\\SdkLog\\", true);

            pictureBox1 = pictureHost1.Child as PictureBox;
            pictureBox1.MouseDoubleClick += PictureBox1_MouseDoubleClick;
            pictureBox2 = pictureHost2.Child as PictureBox;
            pictureBox2.MouseDoubleClick += PictureBox2_MouseDoubleClick;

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

        private void GlueDamMonView_Loaded(object sender, RoutedEventArgs e)
        {
            LoadNvrAsync();
        }

        private void PictureBox1_MouseDoubleClick(object? sender, MouseEventArgs e)
        {
            viewBox1.Width = 1312;
            viewBox1.Height = 738;
            viewBox1.RenderTransform = new TranslateTransform(0, 150);
            viewBox2.Visibility = Visibility.Collapsed;
            pictureBox1.MouseDoubleClick -= PictureBox1_MouseDoubleClick;
            pictureBox1.MouseDoubleClick += PictureBox1_MouseDoubleClick2;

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

        private void PictureBox1_MouseDoubleClick2(object? sender, MouseEventArgs e)
        {
            viewBox1.Width = 848;
            viewBox1.Height = 477;
            viewBox1.RenderTransform = new TranslateTransform(-440, -10);
            viewBox2.Visibility = Visibility.Visible;
            pictureBox1.MouseDoubleClick -= PictureBox1_MouseDoubleClick2;
            pictureBox1.MouseDoubleClick += PictureBox1_MouseDoubleClick;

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

        private void PictureBox2_MouseDoubleClick(object? sender, MouseEventArgs e)
        {
            viewBox2.Width = 1312;
            viewBox2.Height = 738;
            viewBox2.RenderTransform = new TranslateTransform(0, 150);
            viewBox1.Visibility = Visibility.Collapsed;
            pictureBox2.MouseDoubleClick -= PictureBox2_MouseDoubleClick;
            pictureBox2.MouseDoubleClick += PictureBox2_MouseDoubleClick2;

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

        private void PictureBox2_MouseDoubleClick2(object? sender, MouseEventArgs e)
        {
            viewBox2.Width = 848;
            viewBox2.Height = 477;
            viewBox2.RenderTransform = new TranslateTransform(440, -10);
            viewBox1.Visibility = Visibility.Visible;
            pictureBox2.MouseDoubleClick -= PictureBox2_MouseDoubleClick2;
            pictureBox2.MouseDoubleClick += PictureBox2_MouseDoubleClick;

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
            CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo1 = new CHCNetSDK.NET_DVR_PREVIEWINFO();
            lpPreviewInfo1.hPlayWnd = realPlayWnd1.Handle;//预览窗口
            lpPreviewInfo1.lChannel = Int16.Parse("33");//预te览的设备通道
            lpPreviewInfo1.dwStreamType = 0;//码流类型：0-主码流，1-子码流，2-码流3，3-码流4，以此类推
            lpPreviewInfo1.dwLinkMode = 0;//连接方式：0- TCP方式，1- UDP方式，2- 多播方式，3- RTP方式，4-RTP/RTSP，5-RSTP/HTTP 
            lpPreviewInfo1.bBlocked = true; //0- 非阻塞取流，1- 阻塞取流
            lpPreviewInfo1.dwDisplayBufNum = 1; //播放库播放缓冲区最大缓冲帧数
            lpPreviewInfo1.byProtoType = 0;
            lpPreviewInfo1.byPreviewMode = 0;

            CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo2 = new CHCNetSDK.NET_DVR_PREVIEWINFO();
            lpPreviewInfo2.hPlayWnd = realPlayWnd2.Handle;//预览窗口
            lpPreviewInfo2.lChannel = Int16.Parse("34");//预te览的设备通道
            lpPreviewInfo2.dwStreamType = 0;//码流类型：0-主码流，1-子码流，2-码流3，3-码流4，以此类推
            lpPreviewInfo2.dwLinkMode = 0;//连接方式：0- TCP方式，1- UDP方式，2- 多播方式，3- RTP方式，4-RTP/RTSP，5-RSTP/HTTP 
            lpPreviewInfo2.bBlocked = true; //0- 非阻塞取流，1- 阻塞取流
            lpPreviewInfo2.dwDisplayBufNum = 1; //播放库播放缓冲区最大缓冲帧数
            lpPreviewInfo2.byProtoType = 0;
            lpPreviewInfo2.byPreviewMode = 0;

            if (lUserID < 0)
            {
                await Task.Run(() =>
                {
                    struLogInfo = new CHCNetSDK.NET_DVR_USER_LOGIN_INFO();

                    var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                    string nvrip = config.AppSettings.Settings["nvrip"].Value;

                    // IP
                    byte[] byIP = System.Text.Encoding.Default.GetBytes(nvrip);
                    struLogInfo.sDeviceAddress = new byte[129];
                    byIP.CopyTo(struLogInfo.sDeviceAddress, 0);

                    // User Name
                    byte[] byUserName = System.Text.Encoding.Default.GetBytes("admin");
                    struLogInfo.sUserName = new byte[64];
                    byUserName.CopyTo(struLogInfo.sUserName, 0);

                    // Password
                    byte[] byPassword = System.Text.Encoding.Default.GetBytes("El243500");
                    struLogInfo.sPassword = new byte[64];
                    byPassword.CopyTo(struLogInfo.sPassword, 0);

                    // Port Number
                    struLogInfo.wPort = ushort.Parse("8000");

                    struLogInfo.bUseAsynLogin = false; //是否异步登录：0- 否，1- 是 

                    DeviceInfo = new CHCNetSDK.NET_DVR_DEVICEINFO_V40();

                    // Login the device
                    lUserID = CHCNetSDK.NET_DVR_Login_V40(ref struLogInfo, ref DeviceInfo);

                    if (lUserID < 0)
                    {
                        iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                        str = "NET_DVR_Login_V40 failed, error code= " + iLastErr; //登录失败，输出错误号
                        this.messageBox.Error(ElApp.Resources.ResourceExtension.Instance.Msg_NvrLoginFailed + $"{str}");
                        //CHCNetSDK.NET_DVR_Cleanup();

                        return;
                    }
                    else
                    {
                        if (lRealHandle1 < 0)
                        {
                            IntPtr pUser = new IntPtr();//用户数据
                            lRealHandle1 = CHCNetSDK.NET_DVR_RealPlay_V40(lUserID, ref lpPreviewInfo1, null/*RealData*/, pUser);
                        }

                        if (lRealHandle2 < 0)
                        {
                            IntPtr pUser = new IntPtr();//用户数据
                            lRealHandle2 = CHCNetSDK.NET_DVR_RealPlay_V40(lUserID, ref lpPreviewInfo2, null/*RealData*/, pUser);
                        }
                    }
                });

                RecEnableMsgModel message = new RecEnableMsgModel()
                {
                    Code = 100
                };
                this.eventAggregator.GetEvent<RecEnableMsgEvent>().Publish(message);
            }
        }

        private async void NvrReconnetAsync(NvrReconnectMsgModel model)
        {
            await ClearNvr();

            // NVR initialization
            initResult = CHCNetSDK.NET_DVR_Init();
            if (false == initResult)
            {
                this.messageBox.Error(ElApp.Resources.ResourceExtension.Instance.Msg_NvrInitFailed);
                return;
            }

            LoadNvrAsync();
        }

        private async Task ClearNvr()
        {
            await Task.Run(() =>
            {
                if (lRealHandle1 >= 0)
                {
                    CHCNetSDK.NET_DVR_StopRealPlay(lRealHandle1);
                    lRealHandle1 = -1;
                }

                if (lRealHandle2 >= 0)
                {
                    CHCNetSDK.NET_DVR_StopRealPlay(lRealHandle2);
                    lRealHandle2 = -1;
                }

                if (lUserID >= 0)
                {
                    CHCNetSDK.NET_DVR_Logout(lUserID);
                    lUserID = -1;
                }

                if (initResult == true)
                {
                    CHCNetSDK.NET_DVR_Cleanup();
                }
            });
        }
    }
}
