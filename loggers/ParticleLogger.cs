using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace NefariousWuckleMod.Loggers
{
    public static class ParticleLogger
    {
        public static void Dump()
        {
            var particles = Resources
                .FindObjectsOfTypeAll<ParticleSystem>()
                .Where(p => p != null)
                .ToArray();

            var groups = particles.GroupBy(p => p.transform.root).OrderBy(g => g.Key.name);

            StringBuilder output = new StringBuilder();

            output.AppendLine("=== PARTICLE SYSTEM DUMP ===");
            output.AppendLine($"Total Systems: {particles.Length}");
            output.AppendLine($"Total Roots: {groups.Count()}");
            output.AppendLine();

            foreach (var group in groups)
            {
                output.AppendLine($"ROOT: {group.Key.name}");
                output.AppendLine($"Systems: {group.Count()}");

                foreach (var ps in group.OrderBy(p => p.name))
                {
                    var main = ps.main;

                    output.AppendLine(
                        $"  - {ps.name} | "
                            + $"Loop: {main.loop} | "
                            + $"Duration: {main.duration:F2}s | "
                            + $"Active: {ps.gameObject.activeInHierarchy}"
                    );
                }

                output.AppendLine("--------------------------------");
            }

            AssetDumpUtility.Save(
                "ParticleLogger",
                "AssetDumps",
                "ParticleDump.txt",
                output.ToString()
            );
        }
    }
}
