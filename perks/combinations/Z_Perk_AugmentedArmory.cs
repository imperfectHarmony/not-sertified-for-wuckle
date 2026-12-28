using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;

namespace NefariousWuckleMod.Perks.Combinations
{
    public static class AugmentedArmory
    {
        private static ComboDefinition? instance;
        private static readonly float baseChance = NefariousPlugin.AugmentedArmoryBaseChance.Value;
        private static readonly bool UseAmmoAddition = NefariousPlugin
            .AugmentedArmoryAmmoAddition
            .Value;

        private static readonly float animSpeedBonus = 0.2f;

        public static ComboDefinition Create()
        {
            if (instance != null)
                return instance;

            Perk perk = ScriptableObject.CreateInstance<Perk>();
            perk.title = "Augmented Armory";
            perk.id = "nefariouswucklemod_rambo_perk";

            if (UseAmmoAddition)
            {
                perk.description = """
                    (+)Gives you two magazines and a pistol.
                    (+)Firearms are now fully automatic.  
                    (+){rambo_animspeed%}% faster reload speed.
                    (+)Weapons have {rambo_chance%}% more rounds per magazine.
                    (+)Reduces penalties from using heavy weaponry.
                    """;
            }
            else
            {
                perk.description = """
                    (+)Gives you two magazines and a pistol.
                    (+)Firearms are now fully automatic.  
                    (+){rambo_animspeed%}% faster reload speed.
                    (+)Weapons have a {rambo_chance%}% chance to conserve ammunition.
                    (+)Reduces penalties from using heavy weaponry.
                    """;
            }

            perk.flavorText = "Stick some iron in your mouth 'n' pull the trigger!";
            perk.perkType = Perk.PerkType.standard;
            perk.canStack = false;
            perk.stackMax = 1;
            perk.useBuff = true;
            perk.buff = new BuffContainer
            {
                id = "nefariouswucklemod_rambo_animspeed_buff",
                loseOverTime = false,
                loseRate = 0f,
                buffTime = 1f,
                multiplier = animSpeedBonus,
                loseRateEffectedByPerks = false,
                buffs = new List<BuffContainer.Buff>
                {
                    new BuffContainer.Buff
                    {
                        id = "addThrow",
                        maxAmount = 1f,
                        amount = 1f,
                    },
                },
            };
            perk.multiplierCurve = AnimationCurve.Constant(0f, 1f, 0f);
            perk.buffMultiplier = 1f;

            PerkModule_ItemAdder gunAdder = new PerkModule_ItemAdder
            {
                itemsToAdd = new List<Item_Object>(),
            };

            Debug.Log("[NefariousWuckleMod] [AugmentedArmory] Searching for item_handgun");

            Item_Object pistol = CL_AssetManager.GetItemObjectPrefab("item_handgun");

            Debug.Log(
                "[NefariousWuckleMod] [AugmentedArmory] Result: "
                    + (pistol == null ? "NULL" : pistol.name)
            );

            if (pistol != null)
            {
                Debug.Log("[NefariousWuckleMod] [AugmentedArmory] Found Pistol!");

                gunAdder.itemsToAdd.Add(pistol);
            }
            else
            {
                Debug.LogError(
                    "[NefariousWuckleMod] [AugmentedArmory] Pistol not found! "
                        + "Asset manager may not be initialized."
                );
            }

            Debug.Log("[NefariousWuckleMod] [AugmentedArmory] Searching for item_10mm_ammo");

            Item_Object mags = CL_AssetManager.GetItemObjectPrefab("item_10mm_ammo");

            Debug.Log(
                "[NefariousWuckleMod] [AugmentedArmory] Result: "
                    + (mags == null ? "NULL" : mags.name)
            );

            if (mags != null)
            {
                Debug.Log("[NefariousWuckleMod] [AugmentedArmory] Found Mags!");

                gunAdder.itemsToAdd.Add(mags);
                gunAdder.itemsToAdd.Add(mags);
            }
            else
            {
                Debug.LogError(
                    "[NefariousWuckleMod] [AugmentedArmory] Mags not found! "
                        + "Asset manager may not be initialized."
                );
            }
            ;

            perk.modules = new List<PerkModule>
            {
                gunAdder,
                new RamboDescriptionModule(),
                new RamboWeightModule(),
            };

            perk.cost = 0;

            PerkDefinition.FetchVanillaPerkAssets("Perk_U_T2_PhysicsGraduate", perk);

            instance = new ComboDefinition(
                perk,
                new[] { "Perk_HeavyStrike", "Perk_U_T1_MartialPatch" },
                new[] { "Perk_AmmoSpiracles" },
                new[] { "Perk_AmmoSpiracles" }
            );
            return instance;
        }

        private static bool IsEligibleWeapon(HandItem_Shoot weapon)
        {
            if (weapon == null)
                return false;

            return weapon.GetType() == typeof(HandItem_Shoot);
        }

        [Serializable]
        public class RamboDescriptionModule : PerkModule
        {
            public override float GetStatBuff(string key, bool total = false)
            {
                if (key != "rambo_chance" && key != "rambo_animspeed")
                    return float.NaN;

                ENT_Player player = ENT_Player.GetPlayer();

                Perk? perk = player?.GetPerk("nefariouswucklemod_rambo_perk");

                float multiplier =
                    perk == null ? 1f
                    : total ? perk.GetStackEvaluationMultiplier()
                    : PerkDefinition.GetProjectedStackMultiplier(perk);

                switch (key)
                {
                    case "rambo_chance":
                        return baseChance * multiplier;

                    case "rambo_animspeed":
                        return animSpeedBonus * multiplier;
                    default:
                        return float.NaN;
                }
            }
        }

        [Serializable]
        public class RamboWeightModule : PerkModule
        {
            private const string CounterBuffID = "nefariouswucklemod_rambo_counterbuff_buff";

            private const string HeavyPerkID = "Perk_Item_Heavy";

            private Perk? perk;
            private ENT_Player? player;
            private float playerCheckTimer;

            public override void Initialize(Perk p, bool firstTime)
            {
                base.Initialize(p, firstTime);

                perk = p;
                player = ENT_Player.GetPlayer();
                playerCheckTimer = 0f;
            }

            public override void Update()
            {
                if (perk == null)
                    return;

                playerCheckTimer += Time.deltaTime;

                if (player == null || playerCheckTimer >= 1f)
                {
                    ENT_Player newPlayer = ENT_Player.GetPlayer();

                    if (newPlayer != player)
                        player = newPlayer;

                    playerCheckTimer = 0f;
                }

                if (player == null || player.curBuffs == null)
                    return;

                Perk? heavyPerk = player.GetPerk(HeavyPerkID);

                int stacks = heavyPerk?.stackAmount ?? 0;

                BuffContainer? counterBuff = player.curBuffs.GetBuffContainer(CounterBuffID);

                if (heavyPerk == null || heavyPerk.stackAmount <= 0)
                {
                    if (counterBuff != null)
                        player.RemoveBuff(CounterBuffID);

                    return;
                }

                if (counterBuff == null)
                {
                    counterBuff = new BuffContainer
                    {
                        id = CounterBuffID,
                        loseOverTime = false,
                        loseRate = 0f,
                        buffTime = 1f,
                        buffs = new List<BuffContainer.Buff>
                        {
                            new() { id = "addGravity" },
                            new() { id = "addSlow" },
                            new() { id = "divideSensitivity" },
                            new() { id = "addLookSmooth" },
                            new() { id = "addLimp" },
                        },
                    };

                    player.curBuffs.AddBuff(counterBuff);
                }

                float multiplier = heavyPerk.GetStackEvaluationMultiplier();

                float gravity = -0.05f * multiplier;
                float slow = -2f * multiplier;
                float sensitivity = -1f * multiplier;
                float lookSmooth = -2f * multiplier;
                float limp = -0.25f * multiplier;

                SetBuffAmount(counterBuff, "addGravity", gravity);
                SetBuffAmount(counterBuff, "addSlow", slow);
                SetBuffAmount(counterBuff, "divideSensitivity", sensitivity);
                SetBuffAmount(counterBuff, "addLookSmooth", lookSmooth);
                SetBuffAmount(counterBuff, "addLimp", limp);
            }

            private static void SetBuffAmount(BuffContainer container, string id, float amount)
            {
                foreach (BuffContainer.Buff buff in container.buffs)
                {
                    if (buff.id != id)
                        continue;

                    buff.amount = amount;
                    buff.maxAmount = amount;
                    return;
                }
            }

            public override void OnDestroy(Perk p)
            {
                if (player != null)
                    player.RemoveBuff(CounterBuffID);

                player = null;
            }
        }

        [HarmonyPatch(typeof(HandItem_Shoot), nameof(HandItem_Shoot.Update))]
        public static class RamboSpeedPatch
        {
            [HarmonyPostfix]
            static void Postfix(HandItem_Shoot __instance)
            {
                if (__instance == null)
                    return;

                if (__instance.anim == null || __instance.hand == null)
                    return;

                if (!IsEligibleWeapon(__instance))
                    return;

                ENT_Player player = ENT_Player.GetPlayer();

                if (player == null || player.curBuffs == null)
                    return;

                BuffContainer buff = player.curBuffs.GetBuffContainer(
                    "nefariouswucklemod_rambo_animspeed_buff"
                );

                if (buff == null)
                    return;

                __instance.anim.speed = 1f + animSpeedBonus;
            }
        }

        [HarmonyPatch(typeof(HandItem_Shoot), nameof(HandItem_Shoot.Use))]
        public static class RamboAutoPatch
        {
            private const float MinimumFireInterval = 0.1f;

            private static readonly Dictionary<string, float> WeaponFireIntervals = new()
            {
                { "Item_Hands_Crossbow", 0f },
                { "Item_Hands_Icegun", 0f },
                { "Item_Hands_Machinegun", 0.05f },
                { "Item_Hands_Flashgun", 0.66f },
                { "Item_Hands_Flaregun", 1f },
                { "Item_Hands_Handgun", 0.3f },
            };

            private static readonly ConditionalWeakTable<
                HandItem_Shoot,
                OriginalSettings
            > originalSettings = new();

            private class OriginalSettings
            {
                public HandItem_Shoot.FireMode fireMode;
                public float fireRate;

                public OriginalSettings(HandItem_Shoot weapon)
                {
                    fireMode = weapon.fireMode;
                    fireRate = weapon.fireRate;
                }
            }

            [HarmonyPrefix]
            static void Prefix(HandItem_Shoot __instance)
            {
                Debug.Log(
                    $"[AugmentedArmory] Use called: "
                        + $"{(__instance == null ? "NULL" : __instance.GetType().FullName)}"
                );

                if (__instance == null || __instance.hand == null)
                    return;

                if (__instance.useChargeShot || __instance.shootOnStopUse)
                    return;

                if (!IsEligibleWeapon(__instance))
                    return;

                ENT_Player player = __instance.hand.GetPlayer();

                Debug.Log($"Checking weapon {__instance.item.prefabName}");

                if (player == null || !player.HasPerk("nefariouswucklemod_rambo_perk"))
                    return;

                if (!originalSettings.TryGetValue(__instance, out _))
                {
                    originalSettings.Add(__instance, new OriginalSettings(__instance));
                }

                __instance.fireMode = HandItem_Shoot.FireMode.FullAuto;
                string weaponID = __instance.item.prefabName;

                __instance.fireRate = WeaponFireIntervals.TryGetValue(
                    weaponID,
                    out float configuredRate
                )
                    ? Mathf.Max(configuredRate, MinimumFireInterval)
                    : MinimumFireInterval;
            }

            [HarmonyPatch(typeof(HandItem_Shoot), nameof(HandItem_Shoot.StopUse))]
            [HarmonyPostfix]
            static void StopUsePostfix(HandItem_Shoot __instance)
            {
                if (__instance == null)
                    return;

                if (originalSettings.TryGetValue(__instance, out OriginalSettings settings))
                {
                    __instance.fireMode = settings.fireMode;
                    __instance.fireRate = settings.fireRate;

                    originalSettings.Remove(__instance);
                }
            }
        }

        [HarmonyPatch(typeof(HandItem_Shoot), nameof(HandItem_Shoot.GetMaxAmmo))]
        public static class RamboAmmoCapacityPatch
        {
            [HarmonyPostfix]
            static void Postfix(HandItem_Shoot __instance, ref int __result)
            {
                if (__instance == null || __instance.hand == null)
                    return;

                if (!IsEligibleWeapon(__instance))
                    return;

                if (!NefariousPlugin.AugmentedArmoryAmmoAddition.Value)
                    return;

                ENT_Player player = __instance.hand.GetPlayer();

                if (player == null || !player.HasPerk("nefariouswucklemod_rambo_perk"))
                    return;

                __result = Mathf.CeilToInt(__result * (1f + baseChance));
            }
        }

        [HarmonyPatch(typeof(HandItem_Shoot), nameof(HandItem_Shoot.StartShoot))]
        public static class RamboReloadPatch
        {
            private static readonly FieldInfo reloadingAmmoField = AccessTools.Field(
                typeof(HandItem_Shoot),
                "reloadingAmmo"
            );

            private static readonly FieldInfo reloadAmmoField = AccessTools.Field(
                typeof(HandItem_Shoot),
                "reloadAmmo"
            );

            [HarmonyPrefix]
            static bool Prefix(HandItem_Shoot __instance)
            {
                if (__instance == null || __instance.hand == null)
                    return true;

                if (!IsEligibleWeapon(__instance))
                    return true;

                ENT_Player player = __instance.hand.GetPlayer();

                if (player == null || !player.HasPerk("nefariouswucklemod_rambo_perk"))
                    return true;

                if (!__instance.useAmmo || !__instance.canReload)
                    return true;

                if (__instance.GetAmmo() > 0)
                    return true;

                List<Item> availableAmmo = Inventory.instance.GetItemsByTag(
                    __instance.ammoTag,
                    checkBag: true,
                    checkHands: true,
                    allowInUse: false
                );

                if (availableAmmo == null || availableAmmo.Count == 0)
                    return true;

                Item ammoItem = availableAmmo[0];

                ammoItem.itemTags.Add("inuse");

                if (!__instance.canPocketWhileReloading)
                    ammoItem.Destroy();

                reloadAmmoField.SetValue(__instance, __instance.GetMaxAmmo());

                reloadingAmmoField.SetValue(__instance, new List<Item> { ammoItem });

                __instance.StartReload();

                return false;
            }
        }

        [HarmonyPatch(typeof(HandItem_Shoot), nameof(HandItem_Shoot.StartShoot))]
        public static class RamboAmmoConPatch
        {
            private static readonly FieldInfo ammoField = AccessTools.Field(
                typeof(HandItem_Shoot),
                "ammo"
            );

            [HarmonyPrefix]
            static void Prefix(HandItem_Shoot __instance, out int __state)
            {
                __state = 0;

                if (__instance == null || ammoField == null)
                    return;

                __state = (int)ammoField.GetValue(__instance);
            }

            [HarmonyPostfix]
            static void Postfix(HandItem_Shoot __instance, int __state)
            {
                if (NefariousPlugin.AugmentedArmoryAmmoAddition.Value)
                    return;

                if (__instance == null || ammoField == null)
                    return;

                if (!IsEligibleWeapon(__instance))
                    return;

                ENT_Player? player = __instance.hand.GetPlayer();

                if (player == null || player.HasInfiniteAmmo())
                    return;

                int ammoLeft = __instance.GetAmmo();
                int ammoUsed = __state - ammoLeft;

                if (ammoUsed <= 0)
                    return;

                if (ammoLeft <= 0)
                    return;

                if (!player.HasPerk("nefariouswucklemod_rambo_perk"))
                    return;

                float adjustedChance = baseChance;

                if (__instance.maxAmmo > 1)
                {
                    adjustedChance *= (float)__instance.maxAmmo / (__instance.maxAmmo - 1);
                }

                adjustedChance = Mathf.Clamp01(adjustedChance);

                if (UnityEngine.Random.value < adjustedChance)
                {
                    Debug.Log($"[NefariousWuckleMod] [AugmentedArmory] Refunding {ammoUsed} ammo");

                    int refundedAmmo = ammoLeft + ammoUsed;

                    ammoField.SetValue(__instance, refundedAmmo);

                    __instance.item.SetFirstDataStringsofType("ammo", refundedAmmo.ToString());
                }
            }
        }

        [HarmonyPatch(typeof(HandItem_Shoot), nameof(HandItem_Shoot.Initialize))]
        public static class RamboInitPatch
        {
            private const string InitFlag = "rambo_initialized";

            [HarmonyPostfix]
            static void Postfix(HandItem_Shoot __instance)
            {
                if (__instance == null || __instance.hand == null)
                    return;

                if (!IsEligibleWeapon(__instance))
                    return;

                if (!NefariousPlugin.AugmentedArmoryAmmoAddition.Value)
                    return;

                ENT_Player player = __instance.hand.GetPlayer();

                if (player == null || !player.HasPerk("nefariouswucklemod_rambo_perk"))
                    return;

                Item item = __instance.item;

                if (item.GetFirstDataStringByType(InitFlag).SequenceEqual("true"))
                    return;

                int maxAmmo = __instance.GetMaxAmmo();

                __instance.GetType();

                AccessTools.Field(typeof(HandItem_Shoot), "ammo").SetValue(__instance, maxAmmo);

                item.SetFirstDataStringsofType("ammo", maxAmmo.ToString());
                item.SetFirstDataStringsofType(InitFlag, "true");
            }
        }
    }
}
