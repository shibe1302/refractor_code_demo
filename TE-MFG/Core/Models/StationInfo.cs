using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TE_MFG.Core.Config;

namespace TE_MFG.Core.Models
{
    /// <summary>
    /// Thông tin cấu hình của station — load 1 lần khi khởi động.
    /// Thay thế struct STATIONINFO cũ.
    /// </summary>
    public class StationInfo
    {
        // ── Identity ──────────────────────────────────────────────────
        public string Model { get; set; } = "";
        public string Station { get; set; } = "";
        public string StationNo { get; set; } = "";
        public string Hostname { get; set; } = "";
        public string StationName { get; set; } = "";
        public string IpAdd1 { get; set; } = "";
        public string IpAdd2 { get; set; } = "";

        // ── Paths ─────────────────────────────────────────────────────
        public string LocalLog { get; set; } = "";
        public string LocalLogNoSfc { get; set; } = "";
        public string ServerLog { get; set; } = "";
        public string ServerProgram { get; set; } = "";
        public string LogPass { get; set; } = "";
        public string LogFail { get; set; } = "";
        public string LogTem { get; set; } = "";
        public string LogBurn { get; set; } = "";
        public string LogCal { get; set; } = "";

        // ── COM ports ────────────────────────────────────────────────
        public string FixCom { get; set; } = "";
        public string DutCom { get; set; } = "";
        public string SfisCom { get; set; } = "";
        public string ComLed { get; set; } = "";
        public string Rs485Com { get; set; } = "";
        public string Rs232Com { get; set; } = "";

        // ── Versions ─────────────────────────────────────────────────
        public string FwVersion { get; set; } = "";
        public string FcdVersion { get; set; } = "";
        public string BomVersion { get; set; } = "";
        public string CountryCode { get; set; } = "";
        public string Region { get; set; } = "";

        // ── FTU ──────────────────────────────────────────────────────
        public string FtuWindow { get; set; } = "";
        public string FtuExe { get; set; } = "";
        public string FtuKill { get; set; } = "";
        public string FtuCurrent { get; set; } = "";
        public string FtuTruoc { get; set; } = "";
        public string FtuSau { get; set; } = "";
        public string MoCurrent { get; set; } = "";

        // ── SFIS ─────────────────────────────────────────────────────
        public int SfisMode { get; set; } = 0;

        // ── Counter (runtime, không load từ config) ──────────────────
        public int RJ45Num { get; set; } = 0;
        public int PowerConnectNum { get; set; } = 0;
        public int ContinueFailNum { get; set; } = 0;
        public int TestPassNum { get; set; } = 0;
        public int TestFailNum { get; set; } = 0;

        // ── Camera ───────────────────────────────────────────────────
        public string CameraEnable { get; set; } = "";
        public int VideoNameScanHh { get; set; } = 0;
        public int VideoNameLed { get; set; } = 0;
        public int Led1X, Led1Y, Led1Xx, Led1Yy;
        public int Led2X, Led2Y, Led2Xx, Led2Yy;
        public int Led3X, Led3Y, Led3Xx, Led3Yy;

        // ── SSH feedback (runtime) ───────────────────────────────────
        public bool DoRead { get; set; } = false;
        public string SshFeedback { get; set; } = "";
        public object SshLock { get; set; } = new object();

        // ── Misc ─────────────────────────────────────────────────────
        public string NustreamWindows { get; set; } = "";
        public string ModelFileName { get; set; } = "";
        public string Ne6000Path { get; set; } = "";
        public string Ne6000Window { get; set; } = "";
        public string GoldenSn1 { get; set; } = "";
        public string NgSn1 { get; set; } = "";

        // ── Load từ AppSettings (1 lần khi khởi động) ───────────────
        public static StationInfo FromAppSettings()
        {
            var cfg = AppSettings.Instance; // namespace TE_MFG.Config
            return new StationInfo
            {
                Model = cfg.Model,
                Station = cfg.Station,
                StationNo = cfg.StationNo,
                LocalLog = cfg.LocalLogPath,
                LocalLogNoSfc = cfg.LocalLogPathNoSfc,
                ServerLog = cfg.ServerLogPath,
                ServerProgram = cfg.ServerProgramPath,
                FixCom = cfg.ComFix,
                DutCom = cfg.ComDut,
                SfisCom = cfg.ComSfis,
                ComLed = cfg.ComLed,
                Rs485Com = cfg.ComRs485,
                Rs232Com = cfg.ComRs232,
                LogPass = cfg.LogPass,
                LogFail = cfg.LogFail,
                LogTem = cfg.LogTem,
                LogBurn = cfg.LogBurn,
                LogCal = cfg.LogCal,
                FwVersion = cfg.FwVersion,
                FcdVersion = cfg.FcdVersion,
                BomVersion = cfg.BomVersion,
                Region = cfg.Region,
                FtuWindow = cfg.FtuWindow,
                FtuExe = cfg.FtuExe,
                FtuKill = cfg.FtuKill,
                FtuCurrent = cfg.FtuCurrent,
                FtuTruoc = cfg.FtuTruoc,
                FtuSau = cfg.FtuSau,
                MoCurrent = cfg.MoCurrent,
                SfisMode = cfg.SfisMode,
                NustreamWindows = cfg.NustreamWindows,
                ModelFileName = cfg.ModelFileName,
                Ne6000Path = cfg.Ne6000Path,
                Ne6000Window = cfg.Ne6000Window,
                GoldenSn1 = cfg.GoldenSn1,
                NgSn1 = cfg.NgSn1,
                CameraEnable = cfg.CameraEnable,
                VideoNameScanHh = cfg.VideoNameScanHh,
                VideoNameLed = cfg.VideoNameLed,
                Led1X = cfg.Led1X,
                Led1Y = cfg.Led1Y,
                Led1Xx = cfg.Led1Xx,
                Led1Yy = cfg.Led1Yy,
                Led2X = cfg.Led2X,
                Led2Y = cfg.Led2Y,
                Led2Xx = cfg.Led2Xx,
                Led2Yy = cfg.Led2Yy,
                Led3X = cfg.Led3X,
                Led3Y = cfg.Led3Y,
                Led3Xx = cfg.Led3Xx,
                Led3Yy = cfg.Led3Yy,
            };
        }
    }
}
