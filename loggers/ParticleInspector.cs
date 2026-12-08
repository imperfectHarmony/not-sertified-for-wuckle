using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace NefariousWuckleMod.Loggers
{
    public static class ParticleInspector
    {
        public static void Dump()
        {
            var particles = Resources
                .FindObjectsOfTypeAll<ParticleSystem>()
                .Where(p => p != null)
                .ToArray();

            var groups = particles
                .GroupBy(p => p.transform.root)
                .OrderBy(g => g.Key.name)
                .ToArray();

            StringBuilder output = new StringBuilder();

            output.AppendLine("========================================");
            output.AppendLine("       NEFARIOUS WUCKLE PARTICLE INSPECTOR");
            output.AppendLine("========================================");
            output.AppendLine($"Total Systems: {particles.Length}");
            output.AppendLine($"Total Roots: {groups.Length}");
            output.AppendLine();

            foreach (var group in groups)
            {
                output.AppendLine("########################################");
                output.AppendLine($"ROOT: {group.Key.name}");
                output.AppendLine($"SYSTEM COUNT: {group.Count()}");
                output.AppendLine($"ROOT PATH: {GetPath(group.Key)}");
                output.AppendLine("########################################");

                foreach (var ps in group.OrderBy(p => GetPath(p.transform)))
                {
                    var main = ps.main;
                    var emission = ps.emission;
                    var renderer = ps.GetComponent<ParticleSystemRenderer>();

                    output.AppendLine();
                    output.AppendLine("----------------------------------------");
                    output.AppendLine($"NAME: {ps.name}");
                    output.AppendLine($"PATH: {GetPath(ps.transform)}");
                    output.AppendLine($"ACTIVE: {ps.gameObject.activeInHierarchy}");
                    output.AppendLine($"LOOP: {main.loop}");
                    output.AppendLine($"DURATION: {main.duration}");
                    output.AppendLine($"PLAYING: {ps.isPlaying}");
                    output.AppendLine($"CHILDREN: {ps.transform.childCount}");

                    output.AppendLine(
                        $"LIFETIME: {main.startLifetime.constantMin} - {main.startLifetime.constantMax}"
                    );

                    output.AppendLine(
                        $"SPEED: {main.startSpeed.constantMin} - {main.startSpeed.constantMax}"
                    );

                    output.AppendLine(
                        $"SIZE: {main.startSize.constantMin} - {main.startSize.constantMax}"
                    );

                    output.AppendLine($"START COLOR: {main.startColor.color}");

                    output.AppendLine($"EMISSION RATE: {emission.rateOverTime.constantMax}");

                    output.AppendLine($"EMISSION BURSTS: {emission.burstCount}");

                    output.AppendLine($"SUB EMITTERS: {ps.subEmitters.enabled}");

                    if (renderer != null)
                    {
                        output.AppendLine($"RENDER MODE: {renderer.renderMode}");
                        output.AppendLine($"MATERIAL COUNT: {renderer.sharedMaterials.Length}");

                        foreach (var material in renderer.sharedMaterials)
                        {
                            if (material != null)
                            {
                                output.AppendLine($"MATERIAL: {material.name}");
                                output.AppendLine(
                                    $"SHADER: {(material.shader != null ? material.shader.name : "None")}"
                                );

                                if (material.mainTexture != null)
                                {
                                    output.AppendLine($"TEXTURE: {material.mainTexture.name}");
                                }
                            }
                        }
                    }

                    output.AppendLine("CHILD PARTICLE SYSTEMS:");

                    foreach (var child in ps.GetComponentsInChildren<ParticleSystem>(true))
                    {
                        if (child != ps)
                        {
                            output.AppendLine($"  {child.name} | {GetPath(child.transform)}");
                        }
                    }
                }

                output.AppendLine();
            }

            AssetDumpUtility.Save(
                "ParticleInspector",
                "AssetDumps",
                "ParticleInspector.txt",
                output.ToString()
            );

            Debug.Log(
                $"[NefariousWuckleMod] Particle inspection complete. Found {particles.Length} systems."
            );
        }

        private static string GetPath(Transform t)
        {
            string path = t.name;

            while (t.parent != null)
            {
                t = t.parent;
                path = t.name + "/" + path;
            }

            return path;
        }
    }
}
