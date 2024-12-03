using S7.Net;
using S7.Net.Types;
using System.Runtime.InteropServices.ObjectiveC;
using System.Security.RightsManagement;
using Boolean = S7.Net.Types.Boolean;

namespace ElApp.PlcService
{
    public partial class S7PlcService : IPlcService
    {
        // Fields
        //private bool upArrowOffFlag;


        // Properties
        public bool BtnLedDrAuto { get; private set; }

        public bool BtnLedDrCtrg { get; private set; }

        public bool BtnLedDrMan { get; private set; }

        public float FlutingValue { get; private set; }

        public float LinerValue { get; private set; }


        // Functions
        partial void ElTracViewRefreshValues(byte[] VB155, byte[] VDF2500_VDF2514)
        {
            BtnLedDrAuto = Boolean.GetValue(VB155.Skip(0).Take(1).ToArray()[0], 0);
            BtnLedDrCtrg = Boolean.GetValue(VB155.Skip(0).Take(1).ToArray()[0], 1);
            BtnLedDrMan = Boolean.GetValue(VB155.Skip(0).Take(1).ToArray()[0], 2);
            FlutingValue = Real.FromByteArray(VDF2500_VDF2514.Skip(10).Take(4).ToArray());
            LinerValue = Real.FromByteArray(VDF2500_VDF2514.Skip(14).Take(4).ToArray());
        }

        public async Task WriteSetDrAutoOn()
        {
            await Task.Run(() =>
            {
                List<DataItem> dataItems = new List<DataItem>();
                dataItems.Add(new DataItem
                {
                    DataType = DataType.DataBlock,
                    VarType = VarType.Bit,
                    DB = 1,
                    BitAdr = 3,
                    Count = 1,
                    StartByteAdr = 205,
                    Value = false
                });

                dataItems.Add(new DataItem
                {
                    DataType = DataType.DataBlock,
                    VarType = VarType.Bit,
                    DB = 1,
                    BitAdr = 0,
                    Count = 1,
                    StartByteAdr = 205,
                    Value = true
                });

                dataItems.Add(new DataItem
                {
                    DataType = DataType.DataBlock,
                    VarType = VarType.Bit,
                    DB = 1,
                    BitAdr = 1,
                    Count = 1,
                    StartByteAdr = 205,
                    Value = false
                });

                dataItems.Add(new DataItem
                {
                    DataType = DataType.DataBlock,
                    VarType = VarType.Bit,
                    DB = 1,
                    BitAdr = 2,
                    Count = 1,
                    StartByteAdr = 205,
                    Value = false
                });

                s7Protocol.WriteToPlc(dataItems);
            });
        }

        public async Task WriteSetDrAutoOff()
        {
            await Task.Run(() =>
            {
                Thread.Sleep(200);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 205, true, 3);
                //Thread.Sleep(100);
            });
        }

        public async Task WriteSetDrCtrgOn()
        {
            await Task.Run(() =>
            {
                List<DataItem> dataItems = new List<DataItem>();
                dataItems.Add(new DataItem
                {
                    DataType = DataType.DataBlock,
                    VarType = VarType.Bit,
                    DB = 1,
                    BitAdr = 3,
                    Count = 1,
                    StartByteAdr = 205,
                    Value = false
                });

                dataItems.Add(new DataItem
                {
                    DataType = DataType.DataBlock,
                    VarType = VarType.Bit,
                    DB = 1,
                    BitAdr = 0,
                    Count = 1,
                    StartByteAdr = 205,
                    Value = false
                });

                dataItems.Add(new DataItem
                {
                    DataType = DataType.DataBlock,
                    VarType = VarType.Bit,
                    DB = 1,
                    BitAdr = 1,
                    Count = 1,
                    StartByteAdr = 205,
                    Value = true
                });

                dataItems.Add(new DataItem
                {
                    DataType = DataType.DataBlock,
                    VarType = VarType.Bit,
                    DB = 1,
                    BitAdr = 2,
                    Count = 1,
                    StartByteAdr = 205,
                    Value = false
                });

                s7Protocol.WriteToPlc(dataItems);
            });
        }

        public async Task WriteSetDrCtrgOff()
        {
            await Task.Run(() =>
            {
                Thread.Sleep(200);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 205, true, 3);
                //Thread.Sleep(100);
            });
        }

        public async Task WriteSetDrManOn()
        {
            await Task.Run(() =>
            {
                List<DataItem> dataItems = new List<DataItem>();
                dataItems.Add(new DataItem
                {
                    DataType = DataType.DataBlock,
                    VarType = VarType.Bit,
                    DB = 1,
                    BitAdr = 3,
                    Count = 1,
                    StartByteAdr = 205,
                    Value = false
                });

                dataItems.Add(new DataItem
                {
                    DataType = DataType.DataBlock,
                    VarType = VarType.Bit,
                    DB = 1,
                    BitAdr = 0,
                    Count = 1,
                    StartByteAdr = 205,
                    Value = false
                });

                dataItems.Add(new DataItem
                {
                    DataType = DataType.DataBlock,
                    VarType = VarType.Bit,
                    DB = 1,
                    BitAdr = 1,
                    Count = 1,
                    StartByteAdr = 205,
                    Value = false
                });

                dataItems.Add(new DataItem
                {
                    DataType = DataType.DataBlock,
                    VarType = VarType.Bit,
                    DB = 1,
                    BitAdr = 2,
                    Count = 1,
                    StartByteAdr = 205,
                    Value = true
                });

                s7Protocol.WriteToPlc(dataItems);
            });
        }

        public async Task WriteSetDrManOff()
        {
            await Task.Run(() =>
            {
                Thread.Sleep(200);
                s7Protocol.WriteToPLC(DataType.DataBlock, 1, 205, true, 3);
                //Thread.Sleep(100);
            });
        }

        public async Task WriteUpArrowOn()
        {
            //if (!upArrowOffFlag)
            //{
            //    await Task.Run(() =>
            //    {
            //        List<DataItem> dataItems = new List<DataItem>();
            //        dataItems.Add(new DataItem
            //        {
            //            DataType = DataType.DataBlock,
            //            VarType = VarType.Bit,
            //            DB = 1,
            //            BitAdr = 6,
            //            Count = 1,
            //            StartByteAdr = 205,
            //            Value = true
            //        });

            //        dataItems.Add(new DataItem
            //        {
            //            DataType = DataType.DataBlock,
            //            VarType = VarType.Bit,
            //            DB = 1,
            //            BitAdr = 4,
            //            Count = 1,
            //            StartByteAdr = 205,
            //            Value = true
            //        });

            //        s7Protocol.WriteToPlc(dataItems);
            //    });
            //}
            await Task.Run(() =>
            {
                List<DataItem> dataItems = new List<DataItem>();
                dataItems.Add(new DataItem
                {
                    DataType = DataType.DataBlock,
                    VarType = VarType.Bit,
                    DB = 1,
                    BitAdr = 6,
                    Count = 1,
                    StartByteAdr = 205,
                    Value = true
                });

                dataItems.Add(new DataItem
                {
                    DataType = DataType.DataBlock,
                    VarType = VarType.Bit,
                    DB = 1,
                    BitAdr = 4,
                    Count = 1,
                    StartByteAdr = 205,
                    Value = true
                });

                s7Protocol.WriteToPlc(dataItems);
            });
        }

        //public async void WriteUpArrowOffAsync()
        //{
        //    upArrowOffDone = false;

        //    List<DataItem> dataItems = new List<DataItem>();
        //    dataItems.Add(new DataItem
        //    {
        //        DataType = DataType.DataBlock,
        //        VarType = VarType.Bit,
        //        DB = 1,
        //        BitAdr = 6,
        //        Count = 1,
        //        StartByteAdr = 205,
        //        Value = false
        //    });

        //    dataItems.Add(new DataItem
        //    {
        //        DataType = DataType.DataBlock,
        //        VarType = VarType.Bit,
        //        DB = 1,
        //        BitAdr = 4,
        //        Count = 1,
        //        StartByteAdr = 205,
        //        Value = false
        //    });

        //    upArrowOffDone = await s7Protocol.WriteToPlcAsync(dataItems);
        //}

        public async Task WriteUpArrowOff()
        {
            //upArrowOffFlag = true;

            await Task.Run(() =>
            {
                Thread.Sleep(200);
                List<DataItem> dataItems = new List<DataItem>();
                dataItems.Add(new DataItem
                {
                    DataType = DataType.DataBlock,
                    VarType = VarType.Bit,
                    DB = 1,
                    BitAdr = 6,
                    Count = 1,
                    StartByteAdr = 205,
                    Value = false
                });

                dataItems.Add(new DataItem
                {
                    DataType = DataType.DataBlock,
                    VarType = VarType.Bit,
                    DB = 1,
                    BitAdr = 4,
                    Count = 1,
                    StartByteAdr = 205,
                    Value = false
                });

                s7Protocol.WriteToPlc(dataItems);
                //Thread.Sleep(100);
            });

            //upArrowOffFlag = false;
        }

        public async Task WriteDownArrowOn()
        {
            await Task.Run(() =>
            {
                List<DataItem> dataItems = new List<DataItem>();
                dataItems.Add(new DataItem
                {
                    DataType = DataType.DataBlock,
                    VarType = VarType.Bit,
                    DB = 1,
                    BitAdr = 6,
                    Count = 1,
                    StartByteAdr = 205,
                    Value = true
                });

                dataItems.Add(new DataItem
                {
                    DataType = DataType.DataBlock,
                    VarType = VarType.Bit,
                    DB = 1,
                    BitAdr = 5,
                    Count = 1,
                    StartByteAdr = 205,
                    Value = true
                });

                s7Protocol.WriteToPlc(dataItems);
            });
        }

        public async Task WriteDownArrowOff()
        {
            await Task.Run(() =>
            {
                Thread.Sleep(200);
                List<DataItem> dataItems = new List<DataItem>();
                dataItems.Add(new DataItem
                {
                    DataType = DataType.DataBlock,
                    VarType = VarType.Bit,
                    DB = 1,
                    BitAdr = 6,
                    Count = 1,
                    StartByteAdr = 205,
                    Value = false
                });

                dataItems.Add(new DataItem
                {
                    DataType = DataType.DataBlock,
                    VarType = VarType.Bit,
                    DB = 1,
                    BitAdr = 5,
                    Count = 1,
                    StartByteAdr = 205,
                    Value = false
                });

                s7Protocol.WriteToPlc(dataItems);
                //Thread.Sleep(100);
            });
        }
    }
}
