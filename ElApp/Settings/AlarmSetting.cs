using ElApp.Extensions.Alarm;
using ElApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.Settings
{
    public static class AlarmSetting
    {
        public static List<AlarmConfigItem> AlarmItemsChinese { get; } = new List<AlarmConfigItem>()
        {
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.PlcCommInterrupted; }, "1", "通讯状态", "上位机与PLC通讯故障"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.Group0CommStatus; }, "2", "GROUP0通讯故障", "PLC-GROUP0 瓦纸通讯故障"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.Group1CommStatus; }, "3", "GROUP1通讯故障", "PLC-GROUP1 里纸通讯故障"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.DrSideSensorError; }, "4", "sensor_lost32", "驱侧传感器故障"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.OpSideSensorError; }, "5", "sensor_lost31", "操作侧传感器故障"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.DrSideExMechLimit; }, "6", "外机械限位32", "驱动侧外机械限位触发"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.OpSideExMechLimit; }, "7", "外机械限位31", "操作侧外机械限位触发"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.OpSideInMechLimit; }, "8", "内机械限位31", "操作侧内机械限位触发"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.DrSideInMechLimit; }, "9", "内机械限位32", "驱动侧内机械限位触发"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.OpSideMaxLimit; }, "10", "operate_max_limit", "操作侧超过最大软限位"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.OpSideMinLimit; }, "11", "operate_min_limit", "操作侧超过最小软限位"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.DrSideMaxLimit; }, "12", "drive_max_limit", "驱动侧超过最大软限位"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.DrSideMinLimit; }, "13", "drive_min_limit", "驱动侧超过最小软限位"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.FlutingBreak; }, "14", "瓦纸断纸", "跟随瓦纸状态下检测到瓦纸断纸"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.LinerBreak; }, "15", "里纸断纸", "跟随里纸状态下检测到里纸断纸"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.AlarmDummy1; }, "99", "测试对象1", "报警测试文本报警测试文本报警测试文本"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.AlarmDummy2; }, "100", "测试对象2", "测试文本报警测试文本报警测试文本报警"),
        };

        public static List<AlarmConfigItem> AlarmItemsEnglish { get; } = new List<AlarmConfigItem>()
        {
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.PlcCommInterrupted; }, "1", "Communication", "HMI and PLC communication interrupted"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.Group0CommStatus; }, "2", "GROUP0", "PLC-GROUP0 Flute communication fault"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.Group1CommStatus; }, "3", "GROUP1", "PLC-GROUP1 Liner communication fault"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.DrSideSensorError; }, "4", "sensor_lost32", "Drive side sensor fault"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.OpSideSensorError; }, "5", "sensor_lost31", "Operation side sensor fault"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.DrSideExMechLimit; }, "6", "limit32", "Mechanical limit trigger on drive side"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.OpSideExMechLimit; }, "7", "limit31", "Operating side outer mechanical limit trigger"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.OpSideInMechLimit; }, "8", "inner limit31", "Operating side inner mechanical limit trigger"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.DrSideInMechLimit; }, "9", "inner limit32", "Trigger of inner mechanical limit on drive side"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.OpSideMaxLimit; }, "10", "operate_max_limit", "Maximum limit exceeded on the operating side"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.OpSideMinLimit; }, "11", "operate_min_limit", "Minimum limit exceeded on the operating side"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.DrSideMaxLimit; }, "12", "drive_max_limit", "Maximum limit exceeded on drive side"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.DrSideMinLimit; }, "13", "drive_min_limit", "Minimum limit exceeded on drive side"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.FlutingBreak; }, "14", "flute break", "Flute break detected while following Flute status"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.LinerBreak; }, "15", "liner break", "Liner break detected while following the Liner condition"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.AlarmDummy1; }, "99", "test object1", "AlarmTestAlarmTestAlarmTestAlarmTest"),
            new AlarmConfigItem(()=>{return HeaderViewModel.AlarmData.AlarmDummy2; }, "100", "test object2", "TestAlarmTestAlarmTestAlarmTestAlarm"),
        };

    }
}
