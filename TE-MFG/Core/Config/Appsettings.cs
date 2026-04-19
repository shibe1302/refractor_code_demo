using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TE_MFG.Infrastructure;

namespace TE_MFG.Core.Config
{
    /// <summary>
    /// Strongly-typed config cho toàn bộ ứng dụng.
    /// Thay vì gọi ini.ReadString("LC_PARAM","FTU_Window","") rải khắp code,
    /// chỉ cần đọc AppSettings.Instance.FtuWindow.
    /// 
    /// Cách dùng:
    ///   AppSettings.Load();                      // gọi 1 lần khi app khởi động
    ///   string model = AppSettings.Instance.Model;
    ///   AppSettings.Instance.FtuCurrent = "1.23";
    ///   AppSettings.Save();                      // sau khi ghi
    /// </summary>
    public sealed class AppSettings
    {
        // ── Singleton ─────────────────────────────────────────────────────────
        private static AppSettings _instance;
        private static IConfigProvider _provider;

        public static AppSettings Instance
        {
            get
            {
                if (_instance == null)
                    throw new InvalidOperationException("AppSettings chưa được Load(). Gọi AppSettings.Load() trước.");
                return _instance;
            }
        }

        // ── Load / Save ────────────────────────────────────────────────────────
        public static void Load(IConfigProvider provider = null)
        {
            _provider = provider ?? ConfigProviderFactory.CreateSetupConfig();
            _instance = new AppSettings();
            _instance.ReadAll(_provider);
        }

        public static void Save()
        {
            _instance?.WriteAll(_provider);
            _provider?.Save();
        }

        // ── Properties (ánh xạ 1-1 với stpInfo + các section INI) ─────────────

        // [MAIN]
        public string Model { get; set; }
        public string Station { get; set; }
        public string StationNo { get; set; }

        public string testShiba { get; set; }

        // [LC_PARAM] – paths & versions
        public string LocalLogPath { get; set; }
        public string LocalLogPathNoSfc { get; set; }
        public string ServerLogPath { get; set; }
        public string ServerProgramPath { get; set; }
        public string BomVersion { get; set; }
        public string FwVersion { get; set; }
        public string FcdVersion { get; set; }
        public string CountryCode { get; set; }
        public string Region { get; set; }

        // [LC_PARAM] – COM ports
        public string ComFix { get; set; }
        public string ComDut { get; set; }
        public string ComSfis { get; set; }
        public string ComLed { get; set; }
        public string ComRs485 { get; set; }
        public string ComRs232 { get; set; }

        // [LC_PARAM] – log paths
        public string LogPass { get; set; }
        public string LogFail { get; set; }
        public string LogTem { get; set; }
        public string LogBurn { get; set; }
        public string LogCal { get; set; }

        // [LC_PARAM] – FTU
        public string FtuWindow { get; set; }
        public string FtuExe { get; set; }
        public string FtuKill { get; set; }
        public string FtuCurrent { get; set; }
        public string FtuTruoc { get; set; }
        public string FtuSau { get; set; }

        // [LC_PARAM] – misc
        public int SfisMode { get; set; }
        public string NustreamWindows { get; set; }
        public string ModelFileName { get; set; }
        public string DConfPathName { get; set; }
        public string CConfPathName { get; set; }
        public string GoldenSn1 { get; set; }
        public string NgSn1 { get; set; }
        public string Ne6000Path { get; set; }
        public string Ne6000Window { get; set; }
        public string MoCurrent { get; set; }

        // [Camero]
        public string CameraEnable { get; set; }
        public int VideoNameScanHh { get; set; }
        public int VideoNameLed { get; set; }
        public int Led1X { get; set; }
        public int Led1Y { get; set; }
        public int Led1Xx { get; set; }
        public int Led1Yy { get; set; }
        public int Led2X { get; set; }
        public int Led2Y { get; set; }
        public int Led2Xx { get; set; }
        public int Led2Yy { get; set; }
        public int Led3X { get; set; }
        public int Led3Y { get; set; }
        public int Led3Xx { get; set; }
        public int Led3Yy { get; set; }

        // ── ReadAll / WriteAll (ánh xạ từ provider vào properties) ────────────
        private void ReadAll(IConfigProvider p)
        {
            Model = p.ReadString("MAIN", "Model", "EMS00000T02");
            Station = p.ReadString("MAIN", "Station", "DEBUG");
            StationNo = p.ReadString("MAIN", "StationNO", "DEBUG-01");
            testShiba = p.ReadString("MAIN", "testShiba", "testShiba");

            LocalLogPath = p.ReadString("LC_PARAM", "LocalLogPath", "");
            LocalLogPathNoSfc = p.ReadString("LC_PARAM", "LocalLogPathNoSFC", "");
            ServerLogPath = p.ReadString("LC_PARAM", "ServerLogPath", "");
            ServerProgramPath = p.ReadString("LC_PARAM", "ServerProgramPath", "");
            BomVersion = p.ReadString("LC_PARAM", "BOMVersion", "");
            FwVersion = p.ReadString("LC_PARAM", "FWVersion", "");
            FcdVersion = p.ReadString("LC_PARAM", "FCDVersion", "");
            Region = p.ReadString("LC_PARAM", "Region", "");

            ComFix = p.ReadString("LC_PARAM", "COM_FIX", "");
            ComDut = p.ReadString("LC_PARAM", "COM_DUT", "");
            ComSfis = p.ReadString("LC_PARAM", "COM_SFIS", "");
            ComLed = p.ReadString("LC_PARAM", "COM_LED", "");
            ComRs485 = p.ReadString("LC_PARAM", "COM_RS485", "");
            ComRs232 = p.ReadString("LC_PARAM", "COM_RS232", "");

            LogPass = p.ReadString("LC_PARAM", "logPASS", "");
            LogFail = p.ReadString("LC_PARAM", "LogFAIL", "");
            LogTem = p.ReadString("LC_PARAM", "logtem", "");
            LogBurn = p.ReadString("LC_PARAM", "logBURN", "");
            LogCal = p.ReadString("LC_PARAM", "LogCAL", "");

            FtuWindow = p.ReadString("LC_PARAM", "FTU_Window", "");
            FtuExe = p.ReadString("LC_PARAM", "FTUEXE", "");
            FtuKill = p.ReadString("LC_PARAM", "FTU_Kill", "");
            FtuCurrent = p.ReadString("LC_PARAM", "FTU_Current", "");
            FtuTruoc = p.ReadString("LC_PARAM", "FTU_truoc", "");
            FtuSau = p.ReadString("LC_PARAM", "FTU_Sau", "");

            SfisMode = p.ReadInt("LC_PARAM", "SFISMode", 0);
            NustreamWindows = p.ReadString("LC_PARAM", "NustreamWindows", "");
            ModelFileName = p.ReadString("LC_PARAM", "ModelFileName", "");
            DConfPathName = p.ReadString("LC_PARAM", "DConfPathName", "");
            CConfPathName = p.ReadString("LC_PARAM", "CConfPathName", "");
            GoldenSn1 = p.ReadString("LC_PARAM", "Golden_SN1", "");
            NgSn1 = p.ReadString("LC_PARAM", "NG_SN1", "");
            Ne6000Path = p.ReadString("LC_PARAM", "NE6000_path", "");
            Ne6000Window = p.ReadString("LC_PARAM", "NE6000_Window", "");
            MoCurrent = p.ReadString("LC_PARAM", "Mo_Current", "");

            CameraEnable = p.ReadString("Camero", "Enable", "");
            VideoNameScanHh = p.ReadInt("Camero", "VideoName_Scan_HH", 0);
            VideoNameLed = p.ReadInt("Camero", "VideoName_LED", 0);
            Led1X = p.ReadInt("Camero", "LED1_X", 0);
            Led1Y = p.ReadInt("Camero", "LED1_Y", 0);
            Led1Xx = p.ReadInt("Camero", "LED1_XX", 0);
            Led1Yy = p.ReadInt("Camero", "LED1_YY", 0);
            Led2X = p.ReadInt("Camero", "LED2_X", 0);
            Led2Y = p.ReadInt("Camero", "LED2_Y", 0);
            Led2Xx = p.ReadInt("Camero", "LED2_XX", 0);
            Led2Yy = p.ReadInt("Camero", "LED2_YY", 0);
            Led3X = p.ReadInt("Camero", "LED3_X", 0);
            Led3Y = p.ReadInt("Camero", "LED3_Y", 0);
            Led3Xx = p.ReadInt("Camero", "LED3_XX", 0);
            Led3Yy = p.ReadInt("Camero", "LED3_YY", 0);
        }

        private void WriteAll(IConfigProvider p)
        {
            p.WriteString("MAIN", "Model", Model);
            p.WriteString("MAIN", "Station", Station);
            p.WriteString("MAIN", "StationNO", StationNo);

            p.WriteString("LC_PARAM", "FTU_Current", FtuCurrent);
            p.WriteString("LC_PARAM", "Mo_Current", MoCurrent);
            p.WriteString("LC_PARAM", "Region", Region);
            // Thêm các field write-back khác nếu cần
        }
    }

    /// <summary>
    /// Config cho bộ đếm (Count.dat / Count.json).
    /// </summary>
    public sealed class CountSettings
    {
        private static CountSettings _instance;
        private static IConfigProvider _provider;

        public static CountSettings Instance => _instance
            ?? throw new InvalidOperationException("CountSettings chưa được Load().");

        public int PowerConnectNum { get; set; }
        public int Rj45Num { get; set; }
        public int ContinueFailNum { get; set; }

        public static void Load(IConfigProvider provider = null)
        {
            _provider = provider ?? ConfigProviderFactory.CreateCountConfig();
            _instance = new CountSettings();
            _instance.PowerConnectNum = _provider.ReadInt("COUNT", "PowerConnect", 0);
            _instance.Rj45Num = _provider.ReadInt("COUNT", "RJ45", 0);
            _instance.ContinueFailNum = _provider.ReadInt("COUNT", "FailNum", 0);
        }

        public static void Save()
        {
            if (_instance == null || _provider == null) return;
            _provider.WriteInt("COUNT", "PowerConnect", _instance.PowerConnectNum);
            _provider.WriteInt("COUNT", "RJ45", _instance.Rj45Num);
            _provider.WriteInt("COUNT", "FailNum", _instance.ContinueFailNum);
            _provider.Save();
        }
    }
}
