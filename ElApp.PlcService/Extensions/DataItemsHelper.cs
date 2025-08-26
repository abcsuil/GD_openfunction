using S7.Net;
using S7.Net.Types;

namespace ElApp.PlcService.Extensions
{
    public static class DataItemsHelper
    {
        public static List<DataItem> dataItems = new()
        {
           // 0
            new DataItem()
            {
                DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 50,
                StartByteAdr = 0,
                Value = new object()
            },

            // 1
            new DataItem()
            {
                DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 4,
                StartByteAdr = 100,
                Value = new object()
            },

            // 2
            new DataItem()
            {
                DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 4,
                StartByteAdr = 120,
                Value = new object()
            },

            // 3
            new DataItem()
            {
                DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 2,
                StartByteAdr = 155,
                Value = new object()
            },

            // 4
            new DataItem()
            {
                DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 8,
                StartByteAdr = 250,
                Value = new object()
            },

            // 5
            new DataItem()
            {
                DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 24,
                StartByteAdr = 302,
                Value = new object()
            },

            // 6
            new DataItem()
            {
                DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 4,
                StartByteAdr = 388,
                Value = new object()
            },

            // 7
            new DataItem()
            {
                DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 4,
                StartByteAdr = 424,
                Value = new object()
            },

            // 8
            new DataItem()
            {
                DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 4,
                StartByteAdr = 438,
                Value = new object()
            },
            //9
new DataItem()
{
    DataType = DataType.DataBlock,
    VarType = VarType.Byte,
    DB = 1,
    Count = 50,
    StartByteAdr = 3900,
    Value = new object()
},

        };

        public static List<DataItem> dataItems2 = new()
        {
            // 0
            new DataItem()
            {
                DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 28,
                StartByteAdr = 500,
                Value = new object()
            },

            // 1
            new DataItem()
            {
                DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 4,
                StartByteAdr = 640,
                Value = new object()
            },

            // 2
            new DataItem()
            {
                DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 4,
                StartByteAdr = 650,
                Value = new object()
            },

            // 3
            new DataItem()
            {
            DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 2,
                StartByteAdr = 662,
                Value = new object()
            },

            // 4
            new DataItem()
            {
            DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 28,
                StartByteAdr = 2200,
                Value = new object()
            },

            // 5
            new DataItem()
            {
            DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 2,
                StartByteAdr = 2250,
                Value = new object()
            },

            // 6
            new DataItem()
            {
            DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 8,
                StartByteAdr = 2300,
                Value = new object()
            },

            // 7
            new DataItem()
            {
            DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 2,
                StartByteAdr = 2403,
                Value = new object()
            },

            // 8
            new DataItem()
            {
            DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 18,
                StartByteAdr = 2500,
                Value = new object()
            },

            // 9
            new DataItem()
            {
                DataType = DataType.Input,
                VarType = VarType.Byte,
                DB = 0,
                Count = 3,
                StartByteAdr = 0,
                Value = new object()
            },

            // 10
            new DataItem()
            {
                DataType = DataType.Output,
                VarType = VarType.Byte,
                DB = 0,
                Count = 2,
                StartByteAdr = 0,
                Value = new object()
            },
        };
    }
}
