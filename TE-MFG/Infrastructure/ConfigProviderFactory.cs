using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TE_MFG.Infrastructure
{
    /// <summary>
    /// Factory tạo IConfigProvider.
    /// Đổi giữa INI ↔ JSON chỉ cần thay 1 dòng ở đây (hoặc đọc từ env/registry).
    /// </summary>
    public static class ConfigProviderFactory
    {
        /// <summary>
        /// Chế độ config đang dùng.
        /// Mặc định: Ini (an toàn, backward compat).
        /// Sau khi migrate xong, chuyển sang Json.
        /// </summary>
        public static ConfigMode Mode { get; set; } = ConfigMode.Ini;

        /// <summary>
        /// Tạo provider cho file Setup (config chính).
        /// </summary>
        public static IConfigProvider CreateSetupConfig()
            => Create(".\\Setup.ini", ".\\Setup.json");

        /// <summary>
        /// Tạo provider cho file Count (bộ đếm).
        /// </summary>
        public static IConfigProvider CreateCountConfig()
            => Create(".\\Count.dat", ".\\Count.json");

        /// <summary>
        /// Tạo provider cho bất kỳ file config nào.
        /// </summary>
        public static IConfigProvider Create(string iniPath, string jsonPath = null)
        {
            switch (Mode)
            {
                case ConfigMode.Json:
                    string jp = jsonPath ?? Path.ChangeExtension(iniPath, ".json");
                    return new JsonConfigProvider(jp);

                case ConfigMode.Ini:
                default:
                    return new IniConfigProvider(iniPath);
            }
        }
    }

    public enum ConfigMode
    {
        /// <summary>Dùng file .ini (legacy, an toàn)</summary>
        Ini,
        /// <summary>Dùng file .json (mới, dễ đọc hơn)</summary>
        Json
    }
}
