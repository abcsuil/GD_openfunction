using HandyControl.Controls;
using S7.Net;
using S7.Net.Types;
using System.Configuration;

namespace ElApp.PlcService.Extensions
{
    public class S7Protocol
    {
        private static S7Protocol? uniqueInstance;
        //private static string ip = "127.0.0.1";
        private static readonly object locker = new();
        private Plc? plc;

        public static S7Protocol GetInstance()
        {
            if (uniqueInstance == null)
            {
                lock (locker)
                {
                    if (uniqueInstance == null)
                    {
                        var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                        string plcip = config.AppSettings.Settings["plcip"].Value;

                        uniqueInstance = new S7Protocol("S7-200Smart", plcip, 0, 1);
                    }
                }
            }
            return uniqueInstance;
        }

        private S7Protocol(string cpu, string ip, short rack, short slot)
        {
            plc = new Plc(ParseCpuType(cpu), ip, rack, slot);
        }

        public async Task<bool> ConnectToPlcAsync()
        {
            try
            {
                if (null != plc)
                {
                    await plc.OpenAsync();
                    return plc.IsConnected;
                }
                return false;
            }
            catch (Exception ex)
            {
                //MessageBox.Show($"连接PLC时发生错误：{ex}");
                return false;
            }
        }

        public async Task<bool> DisconnectFromPlcAsync()
        {
            try
            {
                if (null != plc && plc.IsConnected)
                {
                    await Task.Run(plc.Close);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"关闭PLC连接时发生错误：{ex}");
                return false;
            }
        }

        public bool ReadFromPlc(List<DataItem> dataItems, List<DataItem> dataItems2)
        {
            try
            {
                if (null != plc && plc.IsConnected)
                {
                    plc.ReadMultipleVars(dataItems);
                    plc.ReadMultipleVars(dataItems2);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"读取PLC数据时发生错误：{ex}");
                return false;
            }
        }

        public bool WriteToPlc(List<DataItem> dataItems)
        {
            try
            {
                if (null != plc && plc.IsConnected)
                {
                    lock (locker)
                    {
                        plc.Write(dataItems.ToArray());
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"写入PLC数据时发生错误：{ex}");
                return false;
            }
        }

        //public async Task<bool> WriteToPlcAsync(List<DataItem> dataItems)
        //{
        //    try
        //    {
        //        if (null != plc && plc.IsConnected)
        //        {
        //            await plc.WriteAsync(dataItems.ToArray());
        //            return true;
        //        }
        //        return false;
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"写入PLC数据时发生错误：{ex}");
        //        return false;
        //    }
        //}

        public bool WriteToPLC(DataType dataType, int db, int startByteAdr, object value, int bit)
        {
            try
            {
                if (null != plc && plc.IsConnected)
                {
                    lock (locker)
                    {
                        plc.Write(dataType, db, startByteAdr, value, bit);
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"写入PLC数据时发生错误：{ex}");
                return false;
            }
        }

        private static CpuType ParseCpuType(string cpuType)
        {
            return cpuType switch
            {
                "S7-200" => CpuType.S7200,
                "S7-200Smart" => CpuType.S7200Smart,
                "S7-300" => CpuType.S7300,
                "S7-400" => CpuType.S7400,
                "S7-1200" => CpuType.S71200,
                "S7-1500" => CpuType.S71500,
                _ => throw new ArgumentException($"不支持的CPU类型：{cpuType}"),
            };
        }
    }
}
