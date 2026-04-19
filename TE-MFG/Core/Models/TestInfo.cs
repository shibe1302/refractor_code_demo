using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TE_MFG.Core.Models
{
    /// <summary>
    /// Dữ liệu runtime của 1 lần test — reset mỗi chu kỳ.
    /// Thay thế struct TESTINFO cũ.
    /// </summary>
    public class TestInfo
    {
        // ── Scan / DUT identity ──────────────────────────────────────
        public string ScanPsn { get; set; } = "";
        public string ScanMac { get; set; } = "";
        public string ScanCsn { get; set; } = "";
        public string LastPsn { get; set; } = "";
        public string DutMac { get; set; } = "";
        public string DutPsn { get; set; } = "";
        public string DutFw { get; set; } = "";
        public string DutMo { get; set; } = "";
        public string DutBom { get; set; } = "";
        public string DutFcd { get; set; } = "";

        // ── SFC info ─────────────────────────────────────────────────
        public string SfcPsn { get; set; } = "";
        public string SfcMac { get; set; } = "";
        public string SfcModel { get; set; } = "";
        public string SfcHwVer { get; set; } = "";
        public string SfcFw { get; set; } = "";
        public string SfcRecv { get; set; } = "";
        public string SfcOperatorId { get; set; } = "";

        // ── COM receive buffers ───────────────────────────────────────
        public string ComDutRecv { get; set; } = "";
        public string ComDutRecv16 { get; set; } = "";
        public string ComLedRecv { get; set; } = "";
        public string CsvLog { get; set; } = "";

        // ── Status flags ─────────────────────────────────────────────
        public bool OnTest { get; set; } = false;
        public bool SfcReply { get; set; } = false;
        public bool Rescan { get; set; } = false;
        public bool LoopTest { get; set; } = false;
        public bool ProcessStatus { get; set; } = false;

        // ── Counters ─────────────────────────────────────────────────
        public int PassNum { get; set; } = 0;
        public int FailNum { get; set; } = 0;
        public int CycleTime { get; set; } = 0;
        public int LoopPass { get; set; } = 0;
        public int LoopFail { get; set; } = 0;
        public int WaitSfc { get; set; } = 0;

        /// <summary>Reset về trạng thái ban đầu trước mỗi chu kỳ test mới.</summary>
        public void Reset()
        {
            ScanPsn = ScanMac = ScanCsn = "";
            DutMac = DutPsn = DutFw = DutMo = "";
            SfcPsn = SfcMac = SfcRecv = "";
            ComDutRecv = ComDutRecv16 = ComLedRecv = CsvLog = "";
            OnTest = SfcReply = Rescan = false;
            CycleTime = WaitSfc = 0;
        }
    }
}
