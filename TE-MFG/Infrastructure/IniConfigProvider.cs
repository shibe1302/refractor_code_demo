using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TE_MFG.Infrastructure
{
    /// <summary>
    /// IConfigProvider dùng file .ini (giữ tương thích hoàn toàn với code cũ).
    /// Wrapper mỏng quanh class IniFile sẵn có của project.
    /// </summary>
    public sealed class IniConfigProvider : IConfigProvider
    {
        private IniFile _ini;

        public string FilePath { get; }

        public IniConfigProvider(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentNullException(nameof(filePath));

            FilePath = filePath;

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Config file not found: {filePath}", filePath);

            _ini = new IniFile(filePath);
        }

        // ── Đọc ──────────────────────────────────────────────────────────────
        public string ReadString(string section, string key, string defaultValue = "")
            => _ini.ReadString(section, key, defaultValue);

        public int ReadInt(string section, string key, int defaultValue = 0)
            => _ini.ReadInt(section, key, defaultValue);

        public bool ReadBool(string section, string key, bool defaultValue = false)
        {
            string val = _ini.ReadString(section, key, defaultValue ? "1" : "0");
            return val == "1" || val.Equals("true", StringComparison.OrdinalIgnoreCase);
        }

        public double ReadDouble(string section, string key, double defaultValue = 0.0)
        {
            string val = _ini.ReadString(section, key, defaultValue.ToString());
            return double.TryParse(val, out double result) ? result : defaultValue;
        }

        // ── Ghi ──────────────────────────────────────────────────────────────
        public void WriteString(string section, string key, string value)
            => _ini.WriteString(section, key, value);

        public void WriteInt(string section, string key, int value)
            => _ini.WriteString(section, key, value.ToString());

        public void WriteBool(string section, string key, bool value)
            => _ini.WriteString(section, key, value ? "1" : "0");

        public void WriteDouble(string section, string key, double value)
            => _ini.WriteString(section, key, value.ToString());

        // ── Tiện ích ──────────────────────────────────────────────────────────
        /// <summary>INI ghi tức thì qua P/Invoke → Save() là no-op.</summary>
        public void Save() { /* INI writes are immediate */ }

        public void Reload()
        {
            _ini = new IniFile(FilePath);
        }

        public bool HasKey(string section, string key)
        {
            string sentinel = "__NOT_FOUND_" + Guid.NewGuid().ToString("N") + "__";
            return _ini.ReadString(section, key, sentinel) != sentinel;
        }

        public void Dispose() { /* nothing to dispose */ }
    }
}
