using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TE_MFG.Core.Models
{
    public enum StatusFlag
    {
        Run = 0,
        Pass = 1,
        Fail = 2,
        Error = 3,
        Stop = 4,
        Standby = 5,
        Rescan = 6,
    }
}
