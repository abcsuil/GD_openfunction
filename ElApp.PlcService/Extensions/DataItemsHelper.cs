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
                Count = 1,
                StartByteAdr = 2200,
                Value = new object()
            },

            new DataItem()
            {
                DataType = DataType.DataBlock,
                VarType = VarType.Byte,
                DB = 1,
                Count = 1,
                StartByteAdr = 2403,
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
        };
    }
}
