using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using NefariousWuckleMod.Functions;
using UnityEngine;

namespace NefariousWuckleMod.Patches
{
    public static class DoubleJumpOverridePatch
    {
        private static readonly HashSet<MethodBase> PatchedMethods = new();

        public static int PatchAll(Harmony harmony)
        {
            int count = 0;

            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type[] types;

                try
                {
                    types = assembly.GetTypes();
                }
                catch (ReflectionTypeLoadException exception)
                {
                    types = exception.Types.Where(type => type != null).Cast<Type>().ToArray();
                }

                foreach (Type type in types)
                {
                    if (
                        type == null
                        || type == typeof(PerkModule)
                        || !typeof(PerkModule).IsAssignableFrom(type)
                    )
                        continue;

                    MethodInfo method = type.GetMethod(
                        "AttemptDoubleJump",
                        BindingFlags.Instance
                            | BindingFlags.Public
                            | BindingFlags.NonPublic
                            | BindingFlags.DeclaredOnly,
                        null,
                        new[] { typeof(bool).MakeByRefType() },
                        null
                    );

                    if (
                        method == null
                        || method.ReturnType != typeof(bool)
                        || !method.IsVirtual
                        || method.GetBaseDefinition().DeclaringType != typeof(PerkModule)
                    )
                        continue;

                    if (!PatchedMethods.Add(method))
                        continue;

                    harmony.Patch(
                        method,
                        postfix: new HarmonyMethod(
                            typeof(DoubleJumpOverridePatch).GetMethod(
                                nameof(Postfix),
                                BindingFlags.Static | BindingFlags.NonPublic
                            )
                        )
                    );

                    count++;
                    Debug.Log($"[ProprioceptiveDrift] Patched {type.FullName}.AttemptDoubleJump");
                }
            }

            Debug.Log($"[ProprioceptiveDrift] Patched {count} double-jump overrides.");

            return count;
        }

        private static void Postfix(bool __result)
        {
            if (!__result)
                return;

            ENT_Player player = ENT_Player.GetPlayer();

            if (player != null)
                JumpDetectionFunction.MarkPerkJump(player);
        }
    }
}
