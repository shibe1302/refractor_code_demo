using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TE_MFG.Core.Models
{
    /// <summary>
    /// Kết quả cuối cùng của 1 lần test.
    /// </summary>
    public class EndInfo
    {
        public bool Finished { get; set; } = false;
        public bool Result { get; set; } = false;
        public bool ResultPass { get; set; } = false;
        public bool ResultFail { get; set; } = false;
        public bool ResultGolden { get; set; } = false;
        public string ErrorCode { get; set; } = "";

        public void Reset()
        {
            Finished = Result = ResultPass = ResultFail = ResultGolden = false;
            ErrorCode = "";
        }
    }
}
