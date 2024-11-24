using S7.Net;
using S7.Net.Types;

namespace ElApp.PlcService.Extensions
{
    public static class DataItemsHelper
    {
        public static List<DataItem> dataItems = new()
        {
            new DataItem()
            {
                DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 720,
                StartByteAdr = 0,
                Value = new object()
            },

            new DataItem()
            {
                DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 20,
                StartByteAdr = 2200,
                Value = new object()
            },

            new DataItem()
            {
                DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 2,
                StartByteAdr = 2250,
                Value = new object()
            },

            new DataItem()
            {
                DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 8,
                StartByteAdr = 2300,
                Value = new object()
            },

            new DataItem()
            {
                DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 8,
                StartByteAdr = 2400,
                Value = new object()
            },

            new DataItem()
            {
                DataType = DataType.Input,
                VarType = VarType.Byte,
                Count = 3,
                StartByteAdr = 0,
                Value = new object()
            },

            new DataItem()
            {
                DataType = DataType.Output,
                VarType = VarType.Byte,
                Count = 2,
                StartByteAdr = 0,
                Value = new object()
            },

            new DataItem()
            {
                DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 20,
                StartByteAdr = 2500,
                Value = new object()
            }
        };
    }
}
