using Microsoft.EntityFrameworkCore.Storage.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.Extensions
{
    public class TrendModel
    {
        public int Index { get; set; }
        public ushort Value { get; set; }
    }
}
