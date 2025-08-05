using DryIoc.ImTools;
using ElApp.Extensions.NVR;
using ElApp.Services.MsgBox;
using System;
using System.Data;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace ElApp.Views.WorkAreaView
{
    class ChanInfo
    {
        public string str1;
        public string str2;

        public ChanInfo(string str1, string str2)
        {
            this.str1 = str1;
            this.str2 = str2;
        }
    }

    /// <summary>
    /// GlueDamMonRecView.xaml 的交互逻辑
    /// </summary>
    public partial class GlueDamMonRecView : UserControl
    {
        // Fields
        private uint iLastErr = 0;
        private Int32 m_lFindHandle = -1;
        private Int32 m_lPlayHandle = -1;
        private string str;
        private string str1;
        private string str2;
        private string str3;
        private string sPlayBackFileName = null;
        private Int32 i = 0;
        private Int32 m_lTree = 0;
        private bool m_bPause = false;
        DispatcherTimer timerPlayback;

        private long iSelIndex = 0;
        private uint dwAChanTotalNum = 0;
        private uint dwDChanTotalNum = 0;
        public CHCNetSDK.NET_DVR_DEVICEINFO_V30 DeviceInfo;
        public CHCNetSDK.NET_DVR_IPPARACFG_V40 m_struIpParaCfgV40;
        public CHCNetSDK.NET_DVR_GET_STREAM_UNION m_unionGetStream;
        public CHCNetSDK.NET_DVR_IPCHANINFO m_struChanInfo;

        [MarshalAsAttribute(UnmanagedType.ByValArray, SizeConst = 96, ArraySubType = UnmanagedType.U4)]
        private int[] iChannelNum;

        private readonly IMessageBox messageBox;


        // Ctor
        public GlueDamMonRecView(IMessageBox messageBox)
        {
            InitializeComponent();

            btnStopPlayback.IsEnabled = false;

            this.messageBox = messageBox;

            LoadChannel();
        }


        // Functions
        private void LoadChannel()
        {
            if (GlueDamMonView.lUserID < 0)
            {
                this.messageBox.Error(ElApp.Resources.ResourceExtension.Instance.Msg_ReLoginRequired);
                return;
            }
            else
            {
                //dwDChanTotalNum = (uint)DeviceInfo.byIPChanNum + 256 * (uint)DeviceInfo.byHighDChanNum;
                dwDChanTotalNum = (uint)GlueDamMonView.DeviceInfo.struDeviceV30.byIPChanNum + 256 * (uint)GlueDamMonView.DeviceInfo.struDeviceV30.byHighDChanNum;
                iChannelNum = new int[96];

                InfoIPChannel();
            }
        }

        public void InfoIPChannel()
        {
            uint dwSize = (uint)Marshal.SizeOf(m_struIpParaCfgV40);

            IntPtr ptrIpParaCfgV40 = Marshal.AllocHGlobal((Int32)dwSize);
            Marshal.StructureToPtr(m_struIpParaCfgV40, ptrIpParaCfgV40, false);

            uint dwReturn = 0;
            int iGroupNo = 0;
            CHCNetSDK.NET_DVR_GetDVRConfig(GlueDamMonView.lUserID, CHCNetSDK.NET_DVR_GET_IPPARACFG_V40, iGroupNo, ptrIpParaCfgV40, dwSize, ref dwReturn);

            m_struIpParaCfgV40 = (CHCNetSDK.NET_DVR_IPPARACFG_V40)Marshal.PtrToStructure(ptrIpParaCfgV40, typeof(CHCNetSDK.NET_DVR_IPPARACFG_V40));

            byte byStreamType;
            uint iDChanNum = 64;

            if (dwDChanTotalNum < 64)
            {
                iDChanNum = dwDChanTotalNum;
            }

            for (i = 0; i < iDChanNum; i++)
            {
                iChannelNum[i] = i + (int)m_struIpParaCfgV40.dwStartDChan;

                byStreamType = m_struIpParaCfgV40.struStreamMode[i].byGetStreamType;
                m_unionGetStream = m_struIpParaCfgV40.struStreamMode[i].uGetStream;

                switch (byStreamType)
                {
                    case 0:
                        dwSize = (uint)Marshal.SizeOf(m_unionGetStream);
                        IntPtr ptrChanInfo = Marshal.AllocHGlobal((Int32)dwSize);
                        Marshal.StructureToPtr(m_unionGetStream, ptrChanInfo, false);
                        m_struChanInfo = (CHCNetSDK.NET_DVR_IPCHANINFO)Marshal.PtrToStructure(ptrChanInfo, typeof(CHCNetSDK.NET_DVR_IPCHANINFO));

                        ListIPChannel(i + 1, m_struChanInfo.byEnable, m_struChanInfo.byIPID);
                        Marshal.FreeHGlobal(ptrChanInfo);
                        break;

                    default:
                        break;
                }
            }
            Marshal.FreeHGlobal(ptrIpParaCfgV40);
        }

        public void ListIPChannel(Int32 iChanNo, byte byOnline, byte byIPID)
        {
            str1 = String.Format("IPCamera {0}", iChanNo);
            m_lTree++;

            if (byIPID == 0)
            {
                str2 = "X";
            }
            else
            {
                if (byOnline == 0)
                {
                    str2 = "offline";
                }
                else
                    str2 = "online";
            }

            listViewIPChannel.Items.Add(new { Channel = str1, Status = str2 });
        }

        private void listViewIPChannel_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (listViewIPChannel.SelectedItems.Count > 0)
            {
                iSelIndex = listViewIPChannel.SelectedIndex;
            }
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            listViewFile.Items.Clear();

            CHCNetSDK.NET_DVR_FILECOND_V40 struFileCond_V40 = new CHCNetSDK.NET_DVR_FILECOND_V40();

            struFileCond_V40.lChannel = iChannelNum[(int)iSelIndex];
            struFileCond_V40.dwFileType = 0xff;
            struFileCond_V40.dwIsLocked = 0xff;

            struFileCond_V40.struStartTime.dwYear = dateTimeStart.SelectedDate.Value.Year;
            struFileCond_V40.struStartTime.dwMonth = dateTimeStart.SelectedDate.Value.Month;
            struFileCond_V40.struStartTime.dwDay = dateTimeStart.SelectedDate.Value.Day;
            struFileCond_V40.struStartTime.dwHour = dateTimeStart.SelectedDate.Value.Hour;
            struFileCond_V40.struStartTime.dwMinute = dateTimeStart.SelectedDate.Value.Minute;
            struFileCond_V40.struStartTime.dwSecond = dateTimeStart.SelectedDate.Value.Second;

            struFileCond_V40.struStopTime.dwYear = dateTimeEnd.SelectedDate.Value.Year;
            struFileCond_V40.struStopTime.dwMonth = dateTimeEnd.SelectedDate.Value.Month;
            struFileCond_V40.struStopTime.dwDay = dateTimeEnd.SelectedDate.Value.Day;
            struFileCond_V40.struStopTime.dwHour = dateTimeEnd.SelectedDate.Value.Hour;
            struFileCond_V40.struStopTime.dwMinute = dateTimeEnd.SelectedDate.Value.Minute;
            struFileCond_V40.struStopTime.dwSecond = dateTimeEnd.SelectedDate.Value.Second;

            m_lFindHandle = CHCNetSDK.NET_DVR_FindFile_V40(GlueDamMonView.lUserID, ref struFileCond_V40);

            if (m_lFindHandle < 0)
            {
                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                str = ElApp.Resources.ResourceExtension.Instance.Msg_PlaybackSearchFail + iLastErr;
                this.messageBox.Error(str);
                return;
            }
            else
            {
                CHCNetSDK.NET_DVR_FINDDATA_V30 struFileData = new CHCNetSDK.NET_DVR_FINDDATA_V30();

                while (true)
                {
                    int result = CHCNetSDK.NET_DVR_FindNextFile_V30(m_lFindHandle, ref struFileData);

                    if (result == CHCNetSDK.NET_DVR_ISFINDING)
                    {
                        continue;
                    }
                    else if (result == CHCNetSDK.NET_DVR_FILE_SUCCESS)
                    {
                        str1 = struFileData.sFileName;

                        str2 = Convert.ToString(struFileData.struStartTime.dwYear) + "-" +
                            Convert.ToString(struFileData.struStartTime.dwMonth) + "-" +
                            Convert.ToString(struFileData.struStartTime.dwDay) + " " +
                            Convert.ToString(struFileData.struStartTime.dwHour) + ":" +
                            Convert.ToString(struFileData.struStartTime.dwMinute) + ":" +
                            Convert.ToString(struFileData.struStartTime.dwSecond);

                        str3 = Convert.ToString(struFileData.struStopTime.dwYear) + "-" +
                            Convert.ToString(struFileData.struStopTime.dwMonth) + "-" +
                            Convert.ToString(struFileData.struStopTime.dwDay) + " " +
                            Convert.ToString(struFileData.struStopTime.dwHour) + ":" +
                            Convert.ToString(struFileData.struStopTime.dwMinute) + ":" +
                            Convert.ToString(struFileData.struStopTime.dwSecond);

                        listViewFile.Items.Add(new { File = str1, StartTime = str2, EndTime = str3 });
                    }
                    else if (result == CHCNetSDK.NET_DVR_FILE_NOFIND || result == CHCNetSDK.NET_DVR_NOMOREFILE)
                    {
                        break;
                    }
                    else
                    {
                        break;
                    }
                }

            }
        }

        private void listViewFile_SelectedChanged(object sender, SelectionChangedEventArgs e)
        {
            if (listViewFile.SelectedItems.Count > 0)
            {
                string st = listViewFile.SelectedItem.ToString();
                string[] sArray = st.Split(new string[] { "{ File = ", "," }, StringSplitOptions.RemoveEmptyEntries);
                sPlayBackFileName = sArray[0];
            }
        }

        private void btnPlaybackName_Click(object sender, RoutedEventArgs e)
        {
            if (sPlayBackFileName == null)
            {
                this.messageBox.Ask(ElApp.Resources.ResourceExtension.Instance.Msg_SelectPbFileFirst);
                return;
            }

            if (m_lPlayHandle >= 0)
            {
                if (!CHCNetSDK.NET_DVR_StopPlayBack(m_lPlayHandle))
                {
                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    str = ElApp.Resources.ResourceExtension.Instance.Msg_PlaybackStopFail + iLastErr;
                    this.messageBox.Error(str);
                    return;
                }

                m_bPause = false;
                if ("zh-CN" == ElApp.Resources.ResourceExtension.Instance.CurrentCulture)
                {
                    btnPause.Content = "暂 停";
                }
                else if ("en-US" == ElApp.Resources.ResourceExtension.Instance.CurrentCulture)
                {
                    btnPause.Content = "Pause";
                }

                m_lPlayHandle = -1;
                PlaybackprogressBar.Value = 0;
            }

            m_lPlayHandle = CHCNetSDK.NET_DVR_PlayBackByName(GlueDamMonView.lUserID, sPlayBackFileName, VideoPlayWnd.Handle);
            if (m_lPlayHandle < 0)
            {
                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                str = ElApp.Resources.ResourceExtension.Instance.Msg_PlaybackFail + iLastErr;
                this.messageBox.Error(str);
                return;
            }

            uint iOutValue = 0;
            if (!CHCNetSDK.NET_DVR_PlayBackControl_V40(m_lPlayHandle, CHCNetSDK.NET_DVR_PLAYSTART, IntPtr.Zero, 0, IntPtr.Zero, ref iOutValue))
            {
                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                str = ElApp.Resources.ResourceExtension.Instance.Msg_PlaybackCtrlFail + iLastErr;
                this.messageBox.Error(str);
                return;
            }

            timerPlayback = new DispatcherTimer();
            timerPlayback.Interval = TimeSpan.FromSeconds(1);
            timerPlayback.Tick += timerPlayback_Tick;
            timerPlayback.Start();

            btnStopPlayback.IsEnabled = true;
        }

        private void timerPlayback_Tick(object? sender, EventArgs e)
        {
            PlaybackprogressBar.Maximum = 100;
            PlaybackprogressBar.Minimum = 0;

            uint iOutValue = 0;
            int iPos = 0;

            IntPtr lpOutBuffer = Marshal.AllocHGlobal(4);

            CHCNetSDK.NET_DVR_PlayBackControl_V40(m_lPlayHandle, CHCNetSDK.NET_DVR_PLAYGETPOS, IntPtr.Zero, 0, lpOutBuffer, ref iOutValue);

            iPos = (int)Marshal.PtrToStructure(lpOutBuffer, typeof(int));

            if ((iPos > PlaybackprogressBar.Minimum) && (iPos < PlaybackprogressBar.Maximum))
            {
                PlaybackprogressBar.Value = iPos;
            }

            if (iPos == 100)
            {
                PlaybackprogressBar.Value = iPos;
                if (!CHCNetSDK.NET_DVR_StopPlayBack(m_lPlayHandle))
                {
                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    str = ElApp.Resources.ResourceExtension.Instance.Msg_PlaybackStopFail + iLastErr;
                    this.messageBox.Error(str);
                    return;
                }
                m_lPlayHandle = -1;
                timerPlayback.Stop();
            }

            if (iPos == 200)
            {
                this.messageBox.Error(ElApp.Resources.ResourceExtension.Instance.Msg_PlaybackFailNetwork);
                timerPlayback.Stop();
            }
            Marshal.FreeHGlobal(lpOutBuffer);
        }

        private void btnStopPlayback_Click(object sender, RoutedEventArgs e)
        {
            if (m_lPlayHandle < 0)
            {
                return;
            }

            if (!CHCNetSDK.NET_DVR_StopPlayBack(m_lPlayHandle))
            {
                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                str = ElApp.Resources.ResourceExtension.Instance.Msg_PlaybackStopFail + iLastErr;
                this.messageBox.Error(str);
                return;
            }

            PlaybackprogressBar.Value = 0;
            timerPlayback.Stop();

            m_bPause = false;

            if ("zh-CN" == ElApp.Resources.ResourceExtension.Instance.CurrentCulture)
            {
                btnPause.Content = "暂 停";
            }
            else if ("en-US" == ElApp.Resources.ResourceExtension.Instance.CurrentCulture)
            {
                btnPause.Content = "Pause";
            }

            m_lPlayHandle = -1;
            VideoPlayWnd.Invalidate();
            btnStopPlayback.IsEnabled = false;
        }

        private void btnPause_Click(object sender, RoutedEventArgs e)
        {
            uint iOutValue = 0;

            if (!m_bPause)
            {
                if (!CHCNetSDK.NET_DVR_PlayBackControl_V40(m_lPlayHandle, CHCNetSDK.NET_DVR_PLAYPAUSE, IntPtr.Zero, 0, IntPtr.Zero, ref iOutValue))
                {
                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    str = ElApp.Resources.ResourceExtension.Instance.Msg_PlaybackPauseFail + iLastErr;
                    this.messageBox.Error(str);
                    return;
                }
                m_bPause = true;
                if ("zh-CN" == ElApp.Resources.ResourceExtension.Instance.CurrentCulture)
                {
                    btnPause.Content = "播 放";
                }
                else if ("en-US" == ElApp.Resources.ResourceExtension.Instance.CurrentCulture)
                {
                    btnPause.Content = "Play";
                }
            }
            else
            {
                if (!CHCNetSDK.NET_DVR_PlayBackControl_V40(m_lPlayHandle, CHCNetSDK.NET_DVR_PLAYRESTART, IntPtr.Zero, 0, IntPtr.Zero, ref iOutValue))
                {
                    iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    str = ElApp.Resources.ResourceExtension.Instance.Msg_PlaybackResumFail + iLastErr;
                    this.messageBox.Error(str);
                    return;
                }

                m_bPause = false;
                if ("zh-CN" == ElApp.Resources.ResourceExtension.Instance.CurrentCulture)
                {
                    btnPause.Content = "暂 停";
                }
                else if ("en-US" == ElApp.Resources.ResourceExtension.Instance.CurrentCulture)
                {
                    btnPause.Content = "Pause";
                }
            }
            return;
        }

        private void btnSlow_Click(object sender, RoutedEventArgs e)
        {
            uint iOutValue = 0;

            if (!CHCNetSDK.NET_DVR_PlayBackControl_V40(m_lPlayHandle, CHCNetSDK.NET_DVR_PLAYSLOW, IntPtr.Zero, 0, IntPtr.Zero, ref iOutValue))
            {
                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                str = ElApp.Resources.ResourceExtension.Instance.Msg_MinSpdReached;
                this.messageBox.Info(str);
                return;
            }
        }

        private void btnFast_Click(object sender, RoutedEventArgs e)
        {
            uint iOutValue = 0;

            if (!CHCNetSDK.NET_DVR_PlayBackControl_V40(m_lPlayHandle, CHCNetSDK.NET_DVR_PLAYFAST, IntPtr.Zero, 0, IntPtr.Zero, ref iOutValue))
            {
                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                str = ElApp.Resources.ResourceExtension.Instance.Msg_MaxSpdReached;
                this.messageBox.Info(str);
                return;
            }
        }

        private void btnFrame_Click(object sender, RoutedEventArgs e)
        {
            uint iOutValue = 0;

            if (!CHCNetSDK.NET_DVR_PlayBackControl_V40(m_lPlayHandle, CHCNetSDK.NET_DVR_PLAYFRAME, IntPtr.Zero, 0, IntPtr.Zero, ref iOutValue))
            {
                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                str = ElApp.Resources.ResourceExtension.Instance.Msg_SglFramePlaybackFail + iLastErr; //回放控制失败，输出错误号
                this.messageBox.Error(str);
                return;
            }
        }

        private void btnResume_Click(object sender, RoutedEventArgs e)
        {
            uint iOutValue = 0;

            if (!CHCNetSDK.NET_DVR_PlayBackControl_V40(m_lPlayHandle, CHCNetSDK.NET_DVR_PLAYNORMAL, IntPtr.Zero, 0, IntPtr.Zero, ref iOutValue))
            {
                iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                str = ElApp.Resources.ResourceExtension.Instance.Msg_NormalPlaybackFail + iLastErr; //回放控制失败，输出错误号
                this.messageBox.Error(str);
                return;
            }
        }
    }
}
