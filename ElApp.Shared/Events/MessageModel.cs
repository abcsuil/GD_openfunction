using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElApp.Shared.Events
{
    public class MessageModel
    {
        public int Code { get; set; }

        public string Message { get; set; } = default!;

        public string Data { get; set; } = default!;
    }
}
