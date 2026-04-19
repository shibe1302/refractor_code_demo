using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TE_MFG.Infrastructure
{
    /// <summary>
    /// Interface trừu tượng cho việc đọc/ghi config.
    /// Swap giữa INI ↔ JSON chỉ cần đổi implementation, không sửa code nghiệp vụ.
    /// </summary>
    public interface IConfigProvider:IDisposable
    {
        // ── Đọc ──────────────────────────────────────────────────────────────
        string ReadString(string section, string key, string defaultValue = "");
        int ReadInt(string section, string key, int defaultValue = 0);
        bool ReadBool(string section, string key, bool defaultValue = false);
        double ReadDouble(string section, string key, double defaultValue = 0.0);


        // ── Ghi ──────────────────────────────────────────────────────────────
        void WriteString(string section, string key, string value);
        void WriteInt(string section, string key, int value);
        void WriteBool(string section, string key, bool value);
        void WriteDouble(string section, string key, double value);


        // ── Tiện ích ──────────────────────────────────────────────────────────
        /// <summary>Lưu tất cả thay đổi xuống đĩa (dùng cho JSON; INI ghi tức thì).</summary>
        void Save();

        /// <summary>Reload lại từ file (hữu ích khi file bị chỉnh ngoài app).</summary>
        void Reload();

        /// <summary>Kiểm tra key có tồn tại không.</summary>
        bool HasKey(string section, string key);

        /// <summary>Tên/đường dẫn file đang dùng (dùng để log/debug).</summary>
        string FilePath { get; }

    }
}
