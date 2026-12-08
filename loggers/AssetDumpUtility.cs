using System;
using System.IO;
using BepInEx;
using UnityEngine;

namespace NefariousWuckleMod.Loggers
{
    public static class AssetDumpUtility
    {
        public static void Save(
            string loggerName,
            string directoryName,
            string fileName,
            string content
        )
        {
            try
            {
                string directory = Path.Combine(Paths.PluginPath, directoryName);

                Directory.CreateDirectory(directory);

                string path = Path.Combine(directory, fileName);

                File.WriteAllText(path, content);

                Debug.Log($"[{loggerName}] Dump saved: {path}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[{loggerName}] Dump failed:\n{ex}");
            }
        }
    }
}
