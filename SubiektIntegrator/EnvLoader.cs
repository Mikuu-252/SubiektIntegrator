using System;
using System.IO;


namespace SubiektIntegrator
{
    public static class EnvLoader
    {
        /// <summary>
        /// Tworzy zmienne środowiskowe z podanego pliku lub domyślnie z .env
        /// </summary>
        public static void Load(string filePath = ".env")
        {
            if (!File.Exists(filePath)) return;

            foreach (var line in File.ReadAllLines(filePath))
            {
                var trimmed = line.Trim();

                if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("#"))
                    continue;

                var parts = trimmed.Split(new[] { '=' }, 2);
                if (parts.Length == 2)
                {
                    string key = parts[0].Trim();
                    string value = parts[1].Trim().Trim('"', '\'');

                    Environment.SetEnvironmentVariable(key, value);
                }
            }
        }
    }
}
