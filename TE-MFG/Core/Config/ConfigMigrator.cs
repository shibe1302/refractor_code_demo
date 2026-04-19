using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace TE_MFG.Core.Config
{
    /// <summary>
    /// Chuyển đổi 2 chiều giữa INI ↔ JSON.
    /// Dùng để migrate dần dần, có backup, có verify.
    /// </summary>
    public static class ConfigMigrator
    {
        // ── INI → JSON ────────────────────────────────────────────────────────
        /// <summary>
        /// Đọc file .ini, ghi ra file .json.
        /// Không xóa file .ini cũ (giữ backup).
        /// </summary>
        public static MigrationResult IniToJson(string iniPath, string jsonOutputPath = null)
        {
            if (!File.Exists(iniPath))
                return MigrationResult.Fail($"INI file not found: {iniPath}");

            jsonOutputPath = jsonOutputPath ?? Path.ChangeExtension(iniPath, ".json");

            try
            {
                // Backup INI trước
                string iniBackup = iniPath + ".migration_backup";
                File.Copy(iniPath, iniBackup, overwrite: true);

                // Parse INI thủ công (không dùng P/Invoke)
                var sections = ParseIniFile(iniPath);

                // Ghi JSON
                using (var writer = new Newtonsoft.Json.JsonTextWriter(
                    new StreamWriter(jsonOutputPath, false, Encoding.UTF8)))
                {
                    writer.Formatting = Newtonsoft.Json.Formatting.Indented;
                    writer.WriteStartObject();
                    foreach (var section in sections)
                    {
                        writer.WritePropertyName(section.Key);
                        writer.WriteStartObject();
                        foreach (var kv in section.Value)
                        {
                            writer.WritePropertyName(kv.Key);
                            writer.WriteValue(kv.Value);
                        }
                        writer.WriteEndObject();
                    }
                    writer.WriteEndObject();
                }

                // Verify: đọc lại JSON và so sánh số lượng key
                int iniKeyCount = CountIniKeys(sections);
                int jsonKeyCount = CountJsonKeys(jsonOutputPath);

                if (iniKeyCount != jsonKeyCount)
                    return MigrationResult.Fail(
                        $"Verify FAILED: INI có {iniKeyCount} keys, JSON có {jsonKeyCount} keys. " +
                        $"Backup INI tại: {iniBackup}");

                return MigrationResult.Ok(
                    $"Migration thành công: {iniKeyCount} keys.\n" +
                    $"  INI backup: {iniBackup}\n" +
                    $"  JSON output: {jsonOutputPath}");
            }
            catch (Exception ex)
            {
                return MigrationResult.Fail($"Exception: {ex.Message}");
            }
        }

        // ── JSON → INI ────────────────────────────────────────────────────────
        /// <summary>
        /// Đọc file .json, ghi ra file .ini (rollback nếu cần).
        /// </summary>
        public static MigrationResult JsonToIni(string jsonPath, string iniOutputPath = null)
        {
            if (!File.Exists(jsonPath))
                return MigrationResult.Fail($"JSON file not found: {jsonPath}");

            iniOutputPath = iniOutputPath ?? Path.ChangeExtension(jsonPath, ".ini");

            try
            {
                string jsonBackup = jsonPath + ".migration_backup";
                File.Copy(jsonPath, jsonBackup, overwrite: true);

                string jsonText = File.ReadAllText(jsonPath, Encoding.UTF8);
                var root = Newtonsoft.Json.Linq.JObject.Parse(jsonText);

                var sb = new StringBuilder();
                foreach (var section in root)
                {
                    sb.AppendLine($"[{section.Key}]");
                    if (section.Value is Newtonsoft.Json.Linq.JObject sectionObj)
                    {
                        foreach (var kv in sectionObj)
                            sb.AppendLine($"{kv.Key}={kv.Value}");
                    }
                    sb.AppendLine();
                }

                File.WriteAllText(iniOutputPath, sb.ToString(), Encoding.UTF8);

                return MigrationResult.Ok(
                    $"Rollback thành công: {iniOutputPath}\n" +
                    $"  JSON backup: {jsonBackup}");
            }
            catch (Exception ex)
            {
                return MigrationResult.Fail($"Exception: {ex.Message}");
            }
        }

        // ── Helpers nội bộ ─────────────────────────────────────────────────────
        private static Dictionary<string, Dictionary<string, string>> ParseIniFile(string iniPath)
        {
            var result = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
            string currentSection = "_DEFAULT";
            result[currentSection] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (string rawLine in File.ReadAllLines(iniPath, Encoding.Default))
            {
                string line = rawLine.Trim();
                if (string.IsNullOrEmpty(line) || line.StartsWith(";") || line.StartsWith("#"))
                    continue;

                if (line.StartsWith("[") && line.EndsWith("]"))
                {
                    currentSection = line.Substring(1, line.Length - 2).Trim();
                    if (!result.ContainsKey(currentSection))
                        result[currentSection] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    continue;
                }

                int eq = line.IndexOf('=');
                if (eq > 0)
                {
                    string key = line.Substring(0, eq).Trim();
                    string value = line.Substring(eq + 1).Trim();
                    result[currentSection][key] = value;
                }
            }
            return result;
        }

        private static int CountIniKeys(Dictionary<string, Dictionary<string, string>> sections)
        {
            int count = 0;
            foreach (var s in sections.Values) count += s.Count;
            return count;
        }

        private static int CountJsonKeys(string jsonPath)
        {
            string jsonText = File.ReadAllText(jsonPath, Encoding.UTF8);
            var root = Newtonsoft.Json.Linq.JObject.Parse(jsonText);
            int count = 0;
            foreach (var section in root)
                if (section.Value is Newtonsoft.Json.Linq.JObject obj)
                    count += obj.Count;
            return count;
        }
    }

    // ── Result object ──────────────────────────────────────────────────────────
    public class MigrationResult
    {
        public bool Success { get; private set; }
        public string Message { get; private set; }

        private MigrationResult() { }

        public static MigrationResult Ok(string msg) => new MigrationResult { Success = true, Message = msg };
        public static MigrationResult Fail(string msg) => new MigrationResult { Success = false, Message = msg };

        public override string ToString() => (Success ? "[OK]  " : "[FAIL]") + " " + Message;
    }
}
