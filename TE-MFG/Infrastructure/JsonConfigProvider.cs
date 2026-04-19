using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TE_MFG.Infrastructure
{
    /// <summary>
    /// IConfigProvider dùng file .json.
    /// Cấu trúc JSON gương với INI: { "SectionName": { "Key": "Value" } }
    /// Ví dụ:
    /// {
    ///   "MAIN": { "Model": "EMS00000T02", "Station": "FT1" },
    ///   "LC_PARAM": { "LocalLogPath": "D:\\logs", ... }
    /// }
    /// </summary>
    public sealed class JsonConfigProvider : IConfigProvider
    {
        private JObject _root;
        private bool _dirty;

        public string FilePath { get; }

        // ── Constructor ───────────────────────────────────────────────────────
        public JsonConfigProvider(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentNullException(nameof(filePath));

            FilePath = filePath;

            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath, Encoding.UTF8);
                _root = JObject.Parse(json);
            }
            else
            {
                // Tạo file mới rỗng
                _root = new JObject();
                Save();
            }
        }

        // ── Helpers nội bộ ────────────────────────────────────────────────────
        private JObject GetOrCreateSection(string section)
        {
            if (_root[section] is JObject sec)
                return sec;

            var newSec = new JObject();
            _root[section] = newSec;
            return newSec;
        }

        private string GetRaw(string section, string key, string defaultValue)
        {
            if (_root[section] is JObject sec && sec[key] != null)
                return sec[key].ToString();
            return defaultValue;
        }

        private void SetRaw(string section, string key, string value)
        {
            GetOrCreateSection(section)[key] = value;
            _dirty = true;
        }

        // ── Đọc ──────────────────────────────────────────────────────────────
        public string ReadString(string section, string key, string defaultValue = "")
            => GetRaw(section, key, defaultValue);

        public int ReadInt(string section, string key, int defaultValue = 0)
        {
            string val = GetRaw(section, key, null);
            return (val != null && int.TryParse(val, out int r)) ? r : defaultValue;
        }

        public bool ReadBool(string section, string key, bool defaultValue = false)
        {
            string val = GetRaw(section, key, null);
            if (val == null) return defaultValue;
            if (val == "1" || val.Equals("true", StringComparison.OrdinalIgnoreCase)) return true;
            if (val == "0" || val.Equals("false", StringComparison.OrdinalIgnoreCase)) return false;
            return defaultValue;
        }

        public double ReadDouble(string section, string key, double defaultValue = 0.0)
        {
            string val = GetRaw(section, key, null);
            return (val != null && double.TryParse(val, out double r)) ? r : defaultValue;
        }

        // ── Ghi ──────────────────────────────────────────────────────────────
        public void WriteString(string section, string key, string value) => SetRaw(section, key, value);
        public void WriteInt(string section, string key, int value) => SetRaw(section, key, value.ToString());
        public void WriteBool(string section, string key, bool value) => SetRaw(section, key, value ? "1" : "0");
        public void WriteDouble(string section, string key, double value) => SetRaw(section, key, value.ToString());

        // ── Tiện ích ──────────────────────────────────────────────────────────
        /// <summary>
        /// Lưu xuống đĩa. JSON provider gom ghi – gọi Save() sau mỗi batch thay đổi.
        /// Tự động gọi backup trước khi ghi đè.
        /// </summary>
        public void Save()
        {
            // Backup file hiện tại trước khi ghi đè
            if (File.Exists(FilePath))
            {
                string backup = FilePath + ".bak";
                File.Copy(FilePath, backup, overwrite: true);
            }

            string json = _root.ToString(Formatting.Indented);
            File.WriteAllText(FilePath, json, Encoding.UTF8);
            _dirty = false;
        }

        public void Reload()
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath, Encoding.UTF8);
                _root = JObject.Parse(json);
                _dirty = false;
            }
        }

        public bool HasKey(string section, string key)
            => _root[section] is JObject sec && sec[key] != null;

        public void Dispose()
        {
            if (_dirty)
                Save();
        }
    }
}
