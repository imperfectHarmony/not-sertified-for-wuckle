using System.Collections;
using System.Reflection;
using HarmonyLib;
using NefariousWuckleMod.MonoBehaviours;
using UnityEngine;

namespace NefariousWuckleMod.Perks.Standards
{
    public static class CatalyticMembrane
    {
        private static PerkDefinition? instance;

        private const string PerkID = "nefariouswucklemod_catalyticmembrane_perk";

        public static PerkDefinition Create()
        {
            if (instance != null)
                return instance;

            Perk perk = ScriptableObject.CreateInstance<Perk>();
            perk.title = "Catalytic Membrane";
            perk.id = PerkID;
            perk.description = """
                (+)Adds an additional stack of a random perk you own.
                (+)Taking extra stacks of this perk will repeat the effect.
                (+)When you gain a perk, gain a random permanent buff.
                (-){cmembrane_stamina%}% reduced stamina.
                """;
            perk.flavorText =
                "WARNING: Use of synthetic P-Biology is still under experimental testing.";
            perk.perkType = Perk.PerkType.orange;
            perk.canStack = true;
            perk.stackMax = 3;
            perk.useBuff = true;
            perk.buffMultiplier = 1f;
            perk.multiplierCurve = AnimationCurve.Constant(0f, 1f, 0f);
            perk.modules = new List<PerkModule>
            {
                new CatalyticMembranePerkModule(),
                new CatalyticMembraneDescriptionModule(),
            };

            perk.buff = new BuffContainer
            {
                id = "nefariouswucklemod_catalyticmembrane_stamina_buff",
                loseOverTime = false,
                loseRate = 0f,
                buffTime = 1f,
                multiplier = 1f,
                loseRateEffectedByPerks = false,
                buffs = new List<BuffContainer.Buff>
                {
                    new BuffContainer.Buff
                    {
                        id = "addStamina",
                        maxAmount = -0.1f,
                        amount = -0.1f,
                    },
                },
            };

            perk.cost = 12;

            PerkDefinition.FetchVanillaPerkAssets("Perk_SystemReorganization", perk);

            instance = new PerkDefinition(perk);
            return instance;
        }

        private static List<(Perk Owned, Perk Original)> GetValidTargets(ENT_Player player)
        {
            var database = CL_AssetManager.GetFullCombinedAssetDatabase();

            var candidates = new List<(Perk Owned, Perk Original)>();

            if (database?.perkAssets == null)
                return candidates;

            foreach (Perk owned in player.perks)
            {
                if (owned == null || owned.id == instance?.Perk.id)
                    continue;

                bool isTrinket = owned.perkType == Perk.PerkType.trinket;
                bool isBinding = owned.perkType == Perk.PerkType.binding;

                if (isTrinket && !NefariousPlugin.CatalyticMembraneTrinkets.Value)
                    continue;

                if (isBinding && !NefariousPlugin.CatalyticMembraneBindings.Value)
                    continue;

                if (owned.tags.Intersect(new[] { "injury", "debuff" }).Any())
                    continue;

                Perk original = database.perkAssets.FirstOrDefault(asset =>
                    asset != null && asset.id == owned.id
                );

                if (original == null)
                    continue;

                if (owned.stackAmount >= original.stackMax)
                    continue;

                candidates.Add((owned, original));
            }

            return candidates;
        }

        private static int CountStandardPerks(ENT_Player player)
        {
            return player
                .perks.Where(perk =>
                    perk != null
                    && perk.id != instance?.Perk.id
                    && perk.perkType != Perk.PerkType.trinket
                    && perk.perkType != Perk.PerkType.binding
                )
                .Sum(perk => perk.stackAmount);
        }

        [HarmonyPatch(typeof(Perk), nameof(Perk.CanSpawn))]
        public static class CatalyticMembraneGenPatch
        {
            [HarmonyPostfix]
            static void Postfix(Perk __instance, ref bool __result)
            {
                if (instance == null || __instance == null)
                    return;

                if (__instance.id != instance.Perk.id)
                    return;

                // FieldInfo field = typeof(Perk).GetField(
                //     "player",
                //     BindingFlags.Instance | BindingFlags.NonPublic
                // );

                // unsure if this works
                ENT_Player? player = CL_GameManager.gMan?.localPlayer;

                if (player == null)
                {
                    Debug.Log("[NefariousWuckleMod] Can't find player");
                    return;
                }

                var candidates = GetValidTargets(player);

                if (candidates.Count == 0)
                {
                    Debug.Log(
                        "[NefariousWuckleMod] [Catalytic Membrane] No valid duplication targets. Preventing spawn."
                    );
                    __result = false;
                }
            }
        }

        [HarmonyPatch(
            typeof(SpawnTable.SpawnSettings),
            nameof(SpawnTable.SpawnSettings.GetEffectiveSpawnChance)
        )]
        public static class CatalyticMembraneSpawnChancePatch
        {
            [HarmonyPostfix]
            static void Postfix(SpawnTable.SpawnSettings __instance, ref float __result)
            {
                if (instance == null || __instance == null)
                    return;

                if (__instance != instance.Perk.spawnSettings)
                    return;

                ENT_Player? player = CL_GameManager.gMan?.localPlayer;

                if (player == null)
                    return;

                int standardPerks = CountStandardPerks(player);

                if (standardPerks == 1)
                {
                    Debug.Log("[NefariousWuckleMod] [Catalytic Membrane] Spawn rate boosted");
                    __result *= 10f;
                }
            }
        }

        [System.Serializable]
        public class CatalyticMembraneDescriptionModule : PerkModule
        {
            public override float GetStatBuff(string key, bool total = false)
            {
                if (key != "cmembrane_stamina")
                    return float.NaN;

                ENT_Player player = ENT_Player.GetPlayer();

                Perk? perk = player?.GetPerk("nefariouswucklemod_catalyticmembrane_perk");

                float multiplier =
                    perk == null ? 1f
                    : total ? perk.GetStackEvaluationMultiplier()
                    : PerkDefinition.GetProjectedStackMultiplier(perk);

                switch (key)
                {
                    case "cmembrane_stamina":
                        return 0.1f * multiplier;
                    default:
                        return float.NaN;
                }
            }
        }

        public class CatalyticMembranePerkModule : PerkModule
        {
            private Perk membranePerk = null!;

            private Dictionary<string, float> awardedBuffs = new();

            private const string PermanentBuffID = "nefariouswucklemod_catalyticmembrane_permanent";
            private static readonly Dictionary<string, float> RandomBuffPool = new()
            {
                { "addStamina", 0.05f },
                { "addClimb", 0.05f },
                { "addSpeed", 0.05f },
                { "addJump", 0.05f },
                { "addStaminaRegen", 0.05f },
            };

            private ENT_Player? GetPlayer(Perk p)
            {
                FieldInfo field = typeof(Perk).GetField(
                    "player",
                    BindingFlags.Instance | BindingFlags.NonPublic
                );

                return field?.GetValue(p) as ENT_Player;
            }

            public override void Initialize(Perk p, bool firstTime)
            {
                base.Initialize(p, firstTime);

                membranePerk = p;

                Debug.Log(
                    "[Nefarious Wuckle Mod] [Catalytic Membrane] Initialize called: " + firstTime
                );
            }

            public override void AddModule(int amount = 1, bool firstTime = true)
            {
                base.AddModule(amount, firstTime);

                Debug.Log(
                    $"[Nefarious Wuckle Mod] [Catalytic Membrane] AddModule called: {amount}, {firstTime}"
                );

                if (!firstTime || amount <= 0)
                    return;

                if (CatMembraneCoroutineRunner.Instance == null)
                {
                    Debug.LogError(
                        "[Nefarious Wuckle Mod] [Catalytic Membrane] COROUTINE RUNNER IS NULL!"
                    );
                    return;
                }

                Debug.Log(
                    "[Nefarious Wuckle Mod] [Catalytic Membrane] Starting duplication coroutine!"
                );

                CatMembraneCoroutineRunner.Instance.Run(DelayedActivation());
            }

            private IEnumerator DelayedActivation()
            {
                Debug.Log("[Catalytic Membrane] Coroutine started!");

                yield return null;

                Debug.Log("[Catalytic Membrane] Coroutine resumed!");

                ActivateMembrane(membranePerk);
            }

            private void ActivateMembrane(Perk p)
            {
                ENT_Player? player = GetPlayer(p);

                if (player == null)
                    return;

                var database = CL_AssetManager.GetFullCombinedAssetDatabase();

                if (database?.perkAssets == null)
                {
                    Debug.LogWarning(
                        "[Nefarious Wuckle Mod] [Catalytic Membrane] Perk database unavailable!"
                    );
                    return;
                }

                var candidates = GetValidTargets(player);

                if (candidates.Count == 0)
                {
                    Debug.LogWarning(
                        "[Nefarious Wuckle Mod] [Catalytic Membrane] No eligible perks found!"
                    );
                    return;
                }

                var selected = candidates[UnityEngine.Random.Range(0, candidates.Count)];

                player.AddPerk(selected.Original, 1);

                Debug.Log(
                    $"[Nefarious Wuckle Mod] [Catalytic Membrane] Reworked {selected.Owned.id}: "
                        + $"{selected.Owned.stackAmount} stacks"
                );
            }

            public void GiveRandomBuff(ENT_Player player)
            {
                if (RandomBuffPool.Count == 0)
                    return;

                var options = RandomBuffPool.ToList();

                var selected = options[UnityEngine.Random.Range(0, options.Count)];

                if (awardedBuffs.ContainsKey(selected.Key))
                    awardedBuffs[selected.Key] += selected.Value;
                else
                    awardedBuffs[selected.Key] = selected.Value;

                UpdateMembraneBuff(player);

                Debug.Log(
                    $"[NefariousWuckleMod] [Catalytic Membrane] "
                        + $"Awarded {selected.Key}: {selected.Value}"
                );
            }

            private void UpdateMembraneBuff(ENT_Player player)
            {
                if (player.curBuffs.HasBuffContainer(PermanentBuffID))
                    player.curBuffs.RemoveBuffContainer(PermanentBuffID);

                if (awardedBuffs.Count == 0)
                {
                    player.curBuffs.UpdateBuffs();
                    return;
                }

                BuffContainer container = new BuffContainer
                {
                    id = PermanentBuffID,
                    loseOverTime = false,
                    loseRate = 0f,
                    buffTime = 1f,
                    multiplier = 1f,
                    loseRateEffectedByPerks = false,
                    buffs = awardedBuffs
                        .Select(kvp => new BuffContainer.Buff
                        {
                            id = kvp.Key,
                            amount = kvp.Value,
                            maxAmount = kvp.Value,
                        })
                        .ToList(),
                };

                player.AddNewBuff(container);
                player.curBuffs.UpdateBuffs();
            }

            public override List<string> GetSaveData()
            {
                return awardedBuffs
                    .Select(kvp =>
                        $"{kvp.Key}:{kvp.Value.ToString(
                System.Globalization.CultureInfo.InvariantCulture
            )}"
                    )
                    .ToList();
            }

            public override void LoadSaveData(PerkModuleSaveInfo m)
            {
                awardedBuffs.Clear();

                if (m?.data != null)
                {
                    foreach (string entry in m.data)
                    {
                        string[] parts = entry.Split(':');

                        if (parts.Length != 2)
                            continue;

                        if (
                            float.TryParse(
                                parts[1],
                                System.Globalization.NumberStyles.Float,
                                System.Globalization.CultureInfo.InvariantCulture,
                                out float amount
                            )
                        )
                        {
                            awardedBuffs[parts[0]] = amount;
                        }
                    }
                }

                if (membranePerk == null)
                    return;

                ENT_Player? player = GetPlayer(membranePerk);

                if (player != null)
                    UpdateMembraneBuff(player);
            }
        }

        [HarmonyPatch(typeof(ENT_Player), nameof(ENT_Player.AddPerk))]
        public static class CatalyticMembraneAddPerkPatch
        {
            [HarmonyPostfix]
            public static void Postfix(
                ENT_Player __instance,
                Perk perk,
                bool firstTime,
                Perk __result
            )
            {
                if (__instance == null || perk == null || __result == null)
                    return;

                if (!firstTime)
                    return;

                if (perk.id == PerkID)
                    return;

                Perk? membrane = __instance.perks.FirstOrDefault(p => p != null && p.id == PerkID);

                if (membrane == null)
                    return;

                var module = membrane
                    .modules.OfType<CatalyticMembranePerkModule>()
                    .FirstOrDefault();

                module?.GiveRandomBuff(__instance);
            }
        }
    }
}
