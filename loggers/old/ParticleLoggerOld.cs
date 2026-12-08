// using System.Linq;
// using System.Text;
// using UnityEngine;

// namespace NefariousWuckleMod.Loggers
// {
//     public static class ParticleLogger
//     {
//         public static void Dump()
//         {
//             var particles = Resources
//                 .FindObjectsOfTypeAll<ParticleSystem>()
//                 .Where(p => p != null)
//                 .OrderBy(p => p.name)
//                 .ToArray();

//             StringBuilder output = new StringBuilder();

//             output.AppendLine("=== PARTICLE SYSTEM DUMP ===");
//             output.AppendLine($"Total: {particles.Length}");
//             output.AppendLine();

//             foreach (var ps in particles)
//             {
//                 output.AppendLine($"Name: {ps.name}");
//                 output.AppendLine($"Active: {ps.gameObject.activeInHierarchy}");
//                 output.AppendLine($"Looping: {ps.main.loop}");
//                 output.AppendLine($"Duration: {ps.main.duration}");
//                 output.AppendLine($"Path: {GetPath(ps.transform)}");
//                 output.AppendLine("--------------------------------");
//             }

//             AssetDumpUtility.Save(
//                 "ParticleLogger",
//                 "AssetDumps",
//                 "ParticleDump.txt",
//                 output.ToString()
//             );
//         }

//         private static string GetPath(Transform t)
//         {
//             string path = t.name;

//             while (t.parent != null)
//             {
//                 t = t.parent;
//                 path = t.name + "/" + path;
//             }

//             return path;
//         }
//     }
// }
