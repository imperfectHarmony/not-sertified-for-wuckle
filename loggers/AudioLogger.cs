using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NefariousWuckleMod.Loggers
{
    public static class AudioLogger
    {
        public static void Dump(params string[] searchTerms)
        {
            AudioClip[] clips = Resources.FindObjectsOfTypeAll<AudioClip>();

            StringBuilder output = new StringBuilder();

            output.AppendLine("========== LOADED AUDIO DATABASE ==========");
            output.AppendLine($"TOTAL DISCOVERED: {clips.Length}");
            output.AppendLine();

            int total = 0;

            Dictionary<string, List<AudioClip>> categories = new Dictionary<
                string,
                List<AudioClip>
            >(StringComparer.OrdinalIgnoreCase);

            if (searchTerms != null)
            {
                foreach (string term in searchTerms)
                {
                    if (!string.IsNullOrWhiteSpace(term) && !categories.ContainsKey(term))
                    {
                        categories.Add(term, new List<AudioClip>());
                    }
                }
            }

            List<AudioClip> unsorted = new List<AudioClip>();

            foreach (AudioClip clip in clips)
            {
                if (clip == null)
                    continue;

                total++;

                bool matched = false;

                foreach (var category in categories)
                {
                    if (clip.name.IndexOf(category.Key, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        category.Value.Add(clip);
                        matched = true;
                    }
                }

                if (!matched)
                    unsorted.Add(clip);
            }

            void WriteClips(string title, List<AudioClip> audioClips)
            {
                output.AppendLine($"========== {title.ToUpper()} ==========");

                foreach (AudioClip clip in audioClips)
                {
                    output.AppendLine(
                        $"{clip.name} | "
                            + $"{clip.length:F2}s | "
                            + $"{clip.frequency}Hz | "
                            + $"{clip.channels} channels"
                    );
                }

                output.AppendLine($"TOTAL: {audioClips.Count}");
                output.AppendLine();
            }

            WriteClips("Unsorted", unsorted);

            int relevant = 0;

            foreach (var category in categories)
            {
                WriteClips(category.Key, category.Value);
                relevant += category.Value.Count;
            }

            output.AppendLine("========== SUMMARY ==========");
            output.AppendLine($"TOTAL CLIPS: {total}");
            output.AppendLine($"UNSORTED CLIPS: {unsorted.Count}");
            output.AppendLine($"MATCHES (including duplicates): {relevant}");

            AssetDumpUtility.Save("AudioLogger", "AssetDumps", "AudioDumps.txt", output.ToString());
        }
    }
}
