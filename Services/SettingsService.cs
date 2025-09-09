using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SalesManagerApp.Services
{
    public class LlmSettings
    {
        public string EncryptedApiKey { get; set; } = string.Empty;
        public string Model { get; set; } = "gpt-4o-mini";
        public double Temperature { get; set; } = 0.2;
        public int MaxTokens { get; set; } = 800;
    // Endpoint for LLM provider (OpenRouter/OpenAI compatible). Can be overridden by user.
    public string Endpoint { get; set; } = "https://api.openrouter.ai/v1/chat/completions";
    // Provider selection: OpenRouter, OpenAI, Azure
    public string Provider { get; set; } = "OpenRouter";
    }

    public class SettingsService
    {
        private readonly string _path;
        private LlmSettings _settings = new();

        // Default constructor uses roaming AppData path
        public SettingsService()
        {
            var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SalesManagerApp");
            Directory.CreateDirectory(dir);
            _path = Path.Combine(dir, "settings.json");
            Load();
        }

        // Allow explicit path (used by App startup)
        public SettingsService(string path)
        {
            _path = path;
            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            Load();
        }

        public LlmSettings Settings => _settings;

        public void Save()
        {
            var json = JsonSerializer.Serialize(_settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_path, json, Encoding.UTF8);
        }

        public void Load()
        {
            if (!File.Exists(_path))
            {
                _settings = new LlmSettings();
                Save();
                return;
            }

            var json = File.ReadAllText(_path, Encoding.UTF8);
            try
            {
                _settings = JsonSerializer.Deserialize<LlmSettings>(json) ?? new LlmSettings();
            }
            catch
            {
                _settings = new LlmSettings();
            }
        }

        public void SetApiKeyPlain(string key)
        {
            _settings.EncryptedApiKey = EncryptString(key);
            Save();
        }

        public string GetApiKeyPlain()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_settings.EncryptedApiKey)) return string.Empty;
                return DecryptString(_settings.EncryptedApiKey);
            }
            catch
            {
                return string.Empty;
            }
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Interoperability", "CA1416:Validate platform compatibility", Justification = "Windows-specific feature for a Windows desktop application.")]
        private static string EncryptString(string plain)
        {
            var bytes = Encoding.UTF8.GetBytes(plain);
            var encrypted = ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser);
            return Convert.ToBase64String(encrypted);
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Interoperability", "CA1416:Validate platform compatibility", Justification = "Windows-specific feature for a Windows desktop application.")]
        private static string DecryptString(string cipher)
        {
            var bytes = Convert.FromBase64String(cipher);
            var decrypted = ProtectedData.Unprotect(bytes, null, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(decrypted);
        }
    }
}
