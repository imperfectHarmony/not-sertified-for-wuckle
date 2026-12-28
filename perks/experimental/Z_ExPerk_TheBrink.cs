using System.Reflection;
using DG.Tweening;
using HarmonyLib;
using NefariousWuckleMod.Functions;
using NefariousWuckleMod.Patches;
using NefariousWuckleMod.Perks.Debuffs;
using UnityEngine;

namespace NefariousWuckleMod.Perks.Experimentals
{
    public static class TheBrink
    {
        private static ExperimentalDefinition? instance;

        // private static string RhoColor = "#ED4040";
        private static string EntityColor = "#54FFBD";
        private static readonly WeightedItem[] ItemPool =
        {
            new WeightedItem("item_blinkeye", 15f),
            new WeightedItem("item_injector", 40f),
            new WeightedItem("item_pillbottle", 30f),
            // new WeightedItem("item_trinket_moonrock", 5f),
        };

        private static readonly WeightedItem[] transmutationPool =
        {
            new WeightedItem(
                "item_beans_periphery",
                10f,
                "item_beans",
                "item_blinkeye",
                "item_injector"
            ),
            new WeightedItem(
                "item_floppy_lost",
                20f,
                "item_floppy_t2",
                "item_blinkeye",
                "item_pillbottle"
            ),
            new WeightedItem(
                "item_trinket_moonrock",
                5f,
                "item_rhostone",
                "item_beans",
                "item_blinkeye"
            ),
            new WeightedItem(
                "item_cleaver",
                5f,
                "item_blinkeye",
                "item_blinkeye",
                "item_hammer",
                "item_pillbottle"
            ),
        };

        private const string BRINK_TAG = "nefariouswucklemod_thebrink_itemtag";
        private const string BRINK_MODIFIED_TAG = "nefariouswucklemod_thebrink_modified_itemtag";

        public static ExperimentalDefinition Create()
        {
            if (instance != null)
                return instance;

            Perk perk = ScriptableObject.CreateInstance<Perk>();
            perk.title = "Interstitium";
            perk.id = "nefariouswucklemod_thebrink_experimental";
            perk.description = """
                (+)Hold Drop with each hand to transpose them into <color=#54FFBD><shimmer s=0.1> ṯ̴̂h̸̢͠ĕ̶̯ ̵̥̋p̸̗̚ę̸̈́r̷͓͘i̶̖͋p̵͙̎h̷̰͘e̷̞̽ŕ̵̫ỹ̶̲.</shimmer></color>
                (+)Contact may elicit minor transmutative effects.
                <color=#ED4040>(-)Unprotected exposure temporarily compromises physical faculties.</color>
                """;
            perk.flavorText =
                "Traversal between worlds is always painful the first time round. And the second, the third...";
            perk.perkType = Perk.PerkType.delta;
            perk.canStack = true;
            perk.stackMax = 1;
            perk.useBuff = false;
            perk.spawnInEndless = false;

            PerkDefinition.FetchVanillaPerkAssets("Perk_U_TX_TeleporterMalfunction", perk);

            PerkModule_HoldDrop_TheBrink exchangeModule = new PerkModule_HoldDrop_TheBrink
            {
                possibleItems = new List<WeightedItem>(),
                holdTimeRequirement = 2f,
                recoveryWait = NefariousPlugin.TheBrinkCooldown.Value,
            };

            perk.modules = new List<PerkModule> { exchangeModule };

            Debug.Log(
                $"[NefariousWuckleMod] [Brink] Create(): Module list count: "
                    + $"{exchangeModule.possibleItems.Count}"
            );

            Debug.Log(
                $"[NefariousWuckleMod] [Brink] Created module instance: {exchangeModule.GetHashCode()}"
            );

            perk.tags.Add("unstable-item");

            DescriptionRegistry.Register("peripheral_dosing_brink", player =>
                player != null && player.HasPerk("nefariouswucklemod_thebrink_experimental")
                    ? "The Brink - Reduces the severity of <color=#54FFBD><shimmer s=0.1>Peripheral Whiplash</shimmer></color>."
                    : ""
            );

            DescriptionRegistry.RegisterPerkDescription("Perk_U_T3_PeripheralBinding", player =>
                player != null && player.HasPerk("nefariouswucklemod_peripheraldosing_perk")
                    ? "The Brink - Reduces the severity of <color=#54FFBD><shimmer s=0.1>Peripheral Whiplash</shimmer></color>."
                    : ""
            );
            instance = new ExperimentalDefinition(perk);
            return instance;
        }

        [HarmonyPatch(typeof(Perk), nameof(Perk.CanSpawn))]
        public static class TheBrinkGenPatch
        {
            [HarmonyPostfix]
            static void Postfix(Perk __instance, ref bool __result)
            {
                if (instance == null || __instance == null)
                    return;

                if (__instance.id != instance.Perk.id)
                    return;

                FieldInfo field = typeof(Perk).GetField(
                    "player",
                    BindingFlags.Instance | BindingFlags.NonPublic
                );

                // unsure if this works
                ENT_Player? player = CL_GameManager.gMan?.localPlayer;

                if (player == null)
                {
                    Debug.Log("[NefariousWuckleMod] [Brink] Can't find player");
                    return;
                }

                if (
                    player.HasPerk("Perk_AutotomousSkeleton")
                    || player.HasPerk("Perk_AutotomousSkeleton_Piton")
                    || player.HasPerk("Perk_AutotomousAwakening")
                    || player.HasPerk("Perk_PartialAwakening")
                )
                {
                    Debug.Log(
                        "[NefariousWuckleMod] [Brink] Conflicting drop perk detected. Preventing spawn."
                    );
                    __result = false;
                }
            }
        }

        [HarmonyPatch(typeof(Perk), nameof(Perk.CanSpawn))]
        public static class TheBrinkAntiConflictPatch
        {
            [HarmonyPostfix]
            static void Postfix(Perk __instance, ref bool __result)
            {
                if (instance == null || __instance == null)
                    return;

                if (
                    __instance.id != "Perk_AutotomousSkeleton"
                    && __instance.id != "Perk_PartialAwakening"
                    && __instance.id != "Perk_AutotomousSkeleton_Piton"
                    && __instance.id != "Perk_AutotomousAwakening"
                )
                    return;

                FieldInfo field = typeof(Perk).GetField(
                    "player",
                    BindingFlags.Instance | BindingFlags.NonPublic
                );

                // unsure if this works
                ENT_Player? player = CL_GameManager.gMan?.localPlayer;

                if (player == null)
                {
                    Debug.Log("[NefariousWuckleMod] [Brink] Can't find player");
                    return;
                }

                if (player.HasPerk("nefariouswucklemod_thebrink_experimental"))
                {
                    Debug.Log(
                        "[NefariousWuckleMod] [Brink] The Brink detected. Preventing spawn of Autotomous Skeleton"
                    );
                    __result = false;
                }
            }
        }

        [HarmonyPatch(typeof(Item), nameof(Item.InitializeInHand))]
        public static class Item_InitializeInHand_Patch
        {
            [HarmonyPostfix]
            public static void Postfix(Item __instance)
            {
                if (!__instance.HasTag(BRINK_TAG))
                    return;

                if (__instance.HasTag(BRINK_MODIFIED_TAG))
                    return;

                switch (__instance.GetHandItem())
                {
                    case HandItem_Buff buffItem:
                        ApplyBuffModifications(buffItem);
                        break;
                }

                __instance.itemTags ??= new List<string>();

                if (!__instance.itemTags.Contains(BRINK_MODIFIED_TAG))
                    __instance.itemTags.Add(BRINK_MODIFIED_TAG);
            }

            private static void ApplyBuffModifications(HandItem_Buff buffItem)
            {
                if (buffItem.buff != null)
                {
                    buffItem.buff = CloneBuffContainer(buffItem.buff);
                    buffItem.buff.loseRate *= 2f;
                }

                if (buffItem.secondaryBuffs != null)
                {
                    buffItem.secondaryBuffs = buffItem
                        .secondaryBuffs.Where(buff => buff != null)
                        .Select(buff =>
                        {
                            BuffContainer clone = CloneBuffContainer(buff);
                            clone.loseRate *= 2f;
                            return clone;
                        })
                        .ToList();
                }

                Debug.Log("[Brink] Applied independent half-duration buff modifications.");
            }
        }

        private static BuffContainer CloneBuffContainer(BuffContainer original)
        {
            return new BuffContainer
            {
                id = original.id,
                desc = original.desc,

                loseRate = original.loseRate,
                loseRateEffectedByPerks = original.loseRateEffectedByPerks,

                buffTime = original.buffTime,
                loseOverTime = original.loseOverTime,
                unscaledTime = original.unscaledTime,

                multiplier = original.multiplier,

                buffs =
                    original.buffs == null
                        ? new List<BuffContainer.Buff>()
                        : original
                            .buffs.Where(buff => buff != null)
                            .Select(buff => new BuffContainer.Buff
                            {
                                id = buff.id,
                                idHash = buff.idHash,
                                maxAmount = buff.maxAmount,
                                amount = buff.amount,
                            })
                            .ToList(),
            };
        }

        private class PerkModule_HoldDrop_TheBrink : PerkModule_HoldDrop
        {
            public List<WeightedItem> possibleItems = new List<WeightedItem>();

            public float holdTimeRequirement = 1f;
            public float recoveryWait = 1f;

            private float[] holdTime = new float[2];

            private float[] recoveryTime = new float[2];

            private bool[] holding = new bool[2];

            private GameObject?[] holdParticles = new GameObject?[2];

            private const string holdParticlePath =
                "Item_Artifact_Timepiece/Reverse_Effect/BlinkTargetEffect";

            private BuffContainer? chargeBuff = null;

            private float chargeAmount = 0f;

            private const float MaxChargeAmount = 0.4f;
            private const float ChargeDecayRate = 3f;

            public List<AudioClip> acceptSounds = new List<AudioClip>();
            public List<AudioClip> denySounds = new List<AudioClip>();

            private ENT_Player? player;

            private Perk? perk;

            private readonly string[] denyMessages =
            {
                "Not yet, I'm afraid.",
                "I need a little more time.",
                "Please, be patient.",
                "I cannot reach you just yet.",
                "I wish I could give you more.",
                "Just a little longer.",
                "The passage is not ready.",
                "I'm sorry. Not yet.",
                "Please, don't strain yourself.",
                "Soon. I promise.",
                "I haven't forgotten you.",
            };

            private readonly string[] acceptMessages =
            {
                "Here. It may help.",
                "It's not much, but take it.",
                "A little something for you.",
                "I hope this serves you well.",
                "Take this. Please.",
                "I managed to find something.",
                "Perhaps this will make things easier.",
                "I wish I could offer more.",
                "Here, a small kindness.",
                "May this help you along.",
                "It's all I can spare.",
                "There. Be careful with it.",
            };

            public override void Initialize(Perk p, bool firstTime)
            {
                base.Initialize(p, firstTime);

                if (p != null)
                {
                    perk = p;
                }

                Debug.Log(
                    $"[NefariousWuckleMod] [Brink] Initialize(): Module list count: "
                        + $"{possibleItems?.Count ?? -1}"
                );

                player = ENT_Player.GetPlayer();

                possibleItems = BuildItemPool();

                Debug.Log(
                    $"[NefariousWuckleMod] [Brink] Initialize complete. "
                        + $"Module: {GetHashCode()} | "
                        + $"Items: {possibleItems.Count}"
                );

                string[] acceptSoundIDs = { "item_artifact_return_rebar_throw" };

                string[] denySoundIDs = { "item_peripheralEye_use", "eye_useTeleport" };

                foreach (string id in acceptSoundIDs)
                {
                    AudioClip? clip = null;

                    foreach (AudioClip loadedClip in Resources.FindObjectsOfTypeAll<AudioClip>())
                    {
                        if (loadedClip != null && loadedClip.name == id)
                        {
                            clip = loadedClip;
                            break;
                        }
                    }

                    if (clip != null)
                    {
                        acceptSounds.Add(clip);
                        Debug.Log($"[NefariousWuckleMod] [Brink] Added accept sound: {id}");
                    }
                    else
                    {
                        Debug.LogWarning(
                            $"[NefariousWuckleMod] [Brink] Missing accept sound: {id}"
                        );
                    }
                }

                foreach (string id in denySoundIDs)
                {
                    AudioClip? clip = null;

                    foreach (AudioClip loadedClip in Resources.FindObjectsOfTypeAll<AudioClip>())
                    {
                        if (loadedClip != null && loadedClip.name == id)
                        {
                            clip = loadedClip;
                            break;
                        }
                    }

                    if (clip != null)
                    {
                        denySounds.Add(clip);
                        Debug.Log($"[NefariousWuckleMod] [Brink] Added deny sound: {id}");
                    }
                    else
                    {
                        Debug.LogWarning($"[NefariousWuckleMod] [Brink] Missing deny sound: {id}");
                    }
                }

                foreach (AudioClip clip in acceptSounds)
                {
                    Debug.Log(
                        $"[NefariousWuckleMod] [Brink] Clip: {clip.name} | "
                            + $"Instance ID: {clip.GetInstanceID()} | "
                            + $"Length: {clip.length}"
                    );
                }

                foreach (AudioClip clip in denySounds)
                {
                    Debug.Log(
                        $"[NefariousWuckleMod] [Brink] Clip: {clip.name} | "
                            + $"Instance ID: {clip.GetInstanceID()} | "
                            + $"Length: {clip.length}"
                    );
                }

                chargeBuff = new BuffContainer
                {
                    id = "nefariouswucklemod_charge_buff",
                    loseOverTime = false,
                    loseRate = 0f,
                    buffTime = 1f,
                    multiplier = 1f,
                    loseRateEffectedByPerks = false,
                    buffs = new List<BuffContainer.Buff>
                    {
                        new BuffContainer.Buff
                        {
                            id = "unbound",
                            maxAmount = 0f,
                            amount = 0f,
                        },
                    },
                };

                if (player != null)
                    player.AddNewBuff(chargeBuff);
            }

            public override void Update()
            {
                base.Update();

                if (perk == null)
                    return;

                float remainingCooldown = Mathf.Max(recoveryTime[0], recoveryTime[1]);

                float progress = recoveryWait > 0f ? 1f - remainingCooldown / recoveryWait : 1f;

                perk.SetBarValue(Mathf.Clamp01(progress));

                bool charging = holding[0] || holding[1];

                chargeAmount = Mathf.MoveTowards(
                    chargeAmount,
                    charging ? MaxChargeAmount : 0f,
                    (charging ? MaxChargeAmount / holdTimeRequirement : ChargeDecayRate)
                        * Time.deltaTime
                );

                if (chargeBuff?.buffs != null)
                {
                    foreach (BuffContainer.Buff buff in chargeBuff.buffs)
                    {
                        buff.maxAmount = chargeAmount;
                        buff.amount = chargeAmount;
                    }
                }
            }

            public override void UpdateHand(ENT_Player.Hand hand)
            {
                base.UpdateHand(hand);

                if (player == null)
                    return;

                var dropButton = InputManager.GetButton(hand.throwButton);

                if (!player.IsLocked() && hand.IsFree())
                {
                    if (dropButton.Pressed)
                    {
                        if (!holding[hand.id])
                        {
                            holding[hand.id] = true;
                            StartHoldParticle(hand.id);
                        }

                        holdTime[hand.id] = Mathf.Clamp(
                            holdTime[hand.id] + Time.deltaTime,
                            0f,
                            holdTimeRequirement
                        );
                        hand.AddGripStrength(0f - Time.deltaTime);

                        hand.ShakeHand(0.1f * Time.deltaTime);
                        hand.SetCanInteract(b: false);
                    }
                    else
                    {
                        StopHoldParticle(hand.id);

                        holdTime[hand.id] = Mathf.Clamp(
                            holdTime[hand.id] - Time.deltaTime * 2f,
                            0f,
                            holdTimeRequirement
                        );
                    }
                }
                else
                {
                    holding[hand.id] = false;
                    StopHoldParticle(hand.id);
                    hand.SetCanInteract(b: true);
                }

                if (holding[hand.id] && holdTime[hand.id] == 0f)
                {
                    holding[hand.id] = false;
                    hand.SetCanInteract(b: true);
                }

                recoveryTime[hand.id] = Mathf.Clamp(
                    recoveryTime[hand.id] - Time.deltaTime,
                    0f,
                    recoveryWait
                );

                if (holdTime[hand.id] >= holdTimeRequirement)
                {
                    if (recoveryTime[hand.id] > 0f)
                    {
                        StopHoldParticle(hand.id);
                        ShowRandomDenyNotice();

                        player.Damage(Damageable.DamageInfo.CreateDamageInfo(0.1f, "nonlethal"));

                        if (denySounds.Count > 0)
                        {
                            AudioClip selected = denySounds[
                                UnityEngine.Random.Range(0, denySounds.Count)
                            ];

                            AudioManager.PlaySound(selected, player.transform.position);
                        }

                        hand.SetCanInteract(b: true);

                        holding[hand.id] = false;
                    }
                    else
                    {
                        StopHoldParticle(hand.id);
                        GenerateBoon(hand);
                    }

                    holdTime[hand.id] = 0f;
                }
            }

            private static List<WeightedItem> BuildItemPool()
            {
                List<WeightedItem> items = new();

                // regular item pool
                foreach (WeightedItem entry in ItemPool)
                {
                    Item_Object obj = CL_AssetManager.GetItemObjectPrefab(entry.itemID);

                    if (obj != null && obj.itemData != null && entry.weight > 0f)
                    {
                        items.Add(new WeightedItem(obj, entry.weight));
                    }
                }

                // transmute pool
                foreach (WeightedItem entry in transmutationPool)
                {
                    Item_Object obj = CL_AssetManager.GetItemObjectPrefab(entry.itemID);

                    if (obj == null || obj.itemData == null || entry.weight <= 0f)
                        continue;

                    List<Item_Object> prerequisites = new();
                    bool valid = true;

                    foreach (string prerequisiteID in entry.prerequisiteItemIDs)
                    {
                        Item_Object prerequisite = CL_AssetManager.GetItemObjectPrefab(
                            prerequisiteID
                        );

                        if (prerequisite == null || prerequisite.itemData == null)
                        {
                            valid = false;
                            Debug.LogWarning(
                                $"[Brink] Missing transmutation prerequisite: {prerequisiteID}"
                            );
                            break;
                        }

                        prerequisites.Add(prerequisite);
                    }

                    if (!valid)
                        continue;

                    items.Add(
                        new WeightedItem(obj, entry.weight, entry.prerequisiteItemIDs)
                        {
                            prerequisiteItems = prerequisites,
                        }
                    );
                }

                Debug.Log($"[NefariousWuckleMod] [Brink] Built runtime item pool: {items.Count}");

                return items;
            }

            private void GenerateBoon(ENT_Player.Hand hand)
            {
                if (player == null)
                    return;

                Perk? backlash = player.GetPerk("nefariouswucklemod_peripheralwhiplash_debuff");

                // look for transmutation if we can, else normal item
                WeightedItem? selectedItem = GetBrinkReward(possibleItems, player);

                if (selectedItem == null)
                {
                    Debug.LogWarning("[NefariousWuckleMod] [Brink] No valid item reward!");
                    return;
                }

                // spawn item
                WeightedItem? spawnedItem = GenerateItem(
                    new List<WeightedItem> { selectedItem },
                    hand
                );

                if (spawnedItem == null)
                {
                    Debug.LogWarning("[NefariousWuckleMod] [Brink] Failed to spawn selected item!");
                    return;
                }

                Debug.Log($"[NefariousWuckleMod] [Brink] Spawned: {spawnedItem.itemID}");

                // cd + debuffing
                recoveryTime[hand.id] = recoveryWait;

                hand.SetCanInteract(b: true);
                holding[hand.id] = false;

                Perk? updatedBacklash = player.GetPerk(
                    "nefariouswucklemod_peripheralwhiplash_debuff"
                );

                // faustianCount = updatedBacklash?.GetStackAmount() ?? 0;

                if (acceptSounds.Count > 0)
                {
                    AudioManager.PlaySound(
                        acceptSounds[UnityEngine.Random.Range(0, acceptSounds.Count)],
                        player.transform.position
                    );
                }

                // accepted
                ShowRandomAcceptNotice();
            }

            public override void OnDestroy(Perk p)
            {
                base.OnDestroy(p);
            }

            private void ShowRandomDenyNotice()
            {
                if (denyMessages == null || denyMessages.Length == 0)
                    return;

                string message = denyMessages[UnityEngine.Random.Range(0, denyMessages.Length)];

                NoticeFunction.ShowNotice(
                    $"<shimmer s=0.1>{message}</shimmer>",
                    color: EntityColor,
                    visibleDuration: 2f,
                    fontSize: 25
                );
            }

            private void ShowRandomAcceptNotice()
            {
                if (acceptMessages == null || acceptMessages.Length == 0)
                    return;

                string message = acceptMessages[UnityEngine.Random.Range(0, acceptMessages.Length)];

                NoticeFunction.ShowNotice(
                    $"<shimmer s=0.1>{message}</shimmer>",
                    color: EntityColor,
                    visibleDuration: 2f,
                    fontSize: 25
                );
            }

            private static WeightedItem? GetWeightedRandomItem(List<WeightedItem> possibleItems)
            {
                if (possibleItems == null || possibleItems.Count == 0)
                    return null;

                float totalWeight = 0f;

                foreach (WeightedItem entry in possibleItems)
                {
                    if (entry.item != null && entry.item.itemData != null && entry.weight > 0f)
                    {
                        totalWeight += entry.weight;
                    }
                }

                if (totalWeight <= 0f)
                    return null;

                float roll = UnityEngine.Random.Range(0f, totalWeight);

                foreach (WeightedItem entry in possibleItems)
                {
                    if (entry.item == null || entry.item.itemData == null || entry.weight <= 0f)
                        continue;

                    roll -= entry.weight;

                    if (roll < 0f)
                        return entry;
                }

                return null;
            }

            private static void KillPlayer(ENT_Player player)
            {
                Debug.Log("[NefariousWuckleMod] [Brink] KILLING PLAYER IN 5 SECONDS");

                NoticeFunction.ShowNotice(
                    "<shimmer s=0.1><shake a=0.02><b>That probably wasn't a good idea...</b></shake></shimmer>",
                    color: EntityColor,
                    visibleDuration: 3f,
                    fontSize: 24
                );

                player.AddNewBuff(
                    new BuffContainer
                    {
                        id = "nefariouswucklemod_periphery_overload_buff",
                        loseOverTime = false,
                        loseRate = 0f,
                        buffTime = 1f,
                        multiplier = 1f,
                        loseRateEffectedByPerks = false,
                        buffs = new List<BuffContainer.Buff>
                        {
                            new BuffContainer.Buff
                            {
                                id = "roided",
                                maxAmount = 5f,
                                amount = 0f,
                            },
                        },
                    }
                );

                DOVirtual.DelayedCall(5f, () =>
                {
                    if (player != null)
                        player.Kill("peripheralwhiplash");
                });
                return;
            }

            private static WeightedItem? GenerateItem(
                List<WeightedItem> possibleItems,
                ENT_Player.Hand hand
            )
            {
                Perk peripheralWhiplash = PeripheralWhiplash.Create().Perk;

                ENT_Player? player = ENT_Player.GetPlayer();

                if (possibleItems == null || possibleItems.Count == 0)
                {
                    Debug.LogWarning("[NefariousWuckleMod] [Brink] No items available!");
                    return null;
                }

                WeightedItem? selectedItem = GetWeightedRandomItem(possibleItems);

                if (selectedItem?.item?.itemData == null)
                {
                    Debug.LogWarning(
                        "[NefariousWuckleMod] [Brink] Selected item has no item data!"
                    );
                    return null;
                }

                Item clone = selectedItem.item.itemData.GetClone();

                if (clone == null)
                {
                    Debug.LogWarning("[NefariousWuckleMod] [Brink] Failed to clone item!");
                    return null;
                }

                clone.worth = 0;

                clone.itemTags ??= new List<string>();

                if (!clone.itemTags.Contains(BRINK_TAG))
                    clone.itemTags.Add(BRINK_TAG);

                if (clone.handItemAsset is HandItem_BlinkEye)
                {
                    clone.SetFirstDataStringsofType("uses", "1");
                }

                if (selectedItem.IsTransmutation)
                {
                    List<Item> inventoryItems = new(Inventory.instance.GetItems(true, true, true));

                    List<Item> prerequisitesToConsume = new();

                    foreach (Item_Object prerequisite in selectedItem.prerequisiteItems)
                    {
                        Item? found = inventoryItems.FirstOrDefault(x =>
                            x != null && x.prefabName == prerequisite.itemData.prefabName
                        );

                        if (found == null)
                        {
                            Debug.LogWarning($"[Brink] Missing prerequisite: {prerequisite.name}");
                            return null;
                        }

                        prerequisitesToConsume.Add(found);
                        inventoryItems.Remove(found);
                    }

                    Inventory.instance.AddItemToHand(clone, hand);

                    foreach (Item prerequisite in prerequisitesToConsume)
                    {
                        RemoveInventoryItem(prerequisite);

                        Debug.Log($"[Brink] Consumed prerequisite: {prerequisite.prefabName}");
                    }

                    player.AddPerk(peripheralWhiplash, 2);
                }
                else
                {
                    Inventory.instance.AddItemToHand(clone, hand);
                    player.AddPerk(peripheralWhiplash);
                }

                return selectedItem;
            }

            private static List<WeightedItem> GetAvailableTransmutations(
                List<WeightedItem> possibleItems,
                ENT_Player player
            )
            {
                List<WeightedItem> available = new();

                List<Item> inventoryItems = Inventory.instance.GetItems(true, true, true);

                foreach (WeightedItem entry in possibleItems)
                {
                    if (!entry.IsTransmutation)
                        continue;

                    List<Item> remainingItems = new(inventoryItems);

                    bool hasAllPrerequisites = true;

                    foreach (Item_Object prerequisite in entry.prerequisiteItems)
                    {
                        Item? found = remainingItems.FirstOrDefault(x =>
                            x != null && x.prefabName == prerequisite.itemData.prefabName
                        );

                        if (found == null)
                        {
                            hasAllPrerequisites = false;
                            break;
                        }

                        remainingItems.Remove(found);
                    }

                    if (hasAllPrerequisites)
                        available.Add(entry);
                }

                return available;
            }

            private static void RemoveInventoryItem(Item item)
            {
                if (item == null || item.hasBeenDestroyed)
                    return;

                item.Destroy();
            }

            private static WeightedItem? GetBrinkReward(
                List<WeightedItem> possibleItems,
                ENT_Player player
            )
            {
                // transmute check
                List<WeightedItem> transmutations = GetAvailableTransmutations(
                    possibleItems,
                    player
                );

                if (transmutations.Count > 0)
                {
                    Debug.Log(
                        "[NefariousWuckleMod] [Brink] Eligible transmutation found. Prioritising transmutation."
                    );

                    return GetWeightedRandomItem(transmutations);
                }

                // regular pool check
                List<WeightedItem> normalItems = possibleItems
                    .Where(x => !x.IsTransmutation)
                    .ToList();

                Debug.Log(
                    "[NefariousWuckleMod] [Brink] No eligible transmutations. Falling back to normal item pool."
                );

                return GetWeightedRandomItem(normalItems);
            }

            private void StartHoldParticle(int handID)
            {
                if (holdParticles[handID] != null)
                    return;

                if (player == null)
                    return;

                var particle = UtilFunctions.SpawnParticle(
                    holdParticlePath,
                    player.transform.position
                );

                if (particle == null)
                    return;

                holdParticles[handID] = particle;
                particle.transform.SetParent(player.transform, true);
            }

            private void StopHoldParticle(int handID)
            {
                GameObject? particle = holdParticles[handID];

                if (particle == null)
                    return;

                foreach (
                    ParticleSystem ps in particle.GetComponentsInChildren<ParticleSystem>(true)
                )
                {
                    ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                }

                UnityEngine.Object.Destroy(particle);

                holdParticles[handID] = null;
            }
        }

        public class WeightedItem
        {
            public string itemID;
            public Item_Object? item;
            public float weight;

            public List<string> prerequisiteItemIDs = new();
            public List<Item_Object> prerequisiteItems = new();

            public WeightedItem(string id, float itemWeight)
            {
                itemID = id;
                weight = itemWeight;
            }

            public WeightedItem(string id, float itemWeight, params string[] prerequisiteIDs)
            {
                itemID = id;
                weight = itemWeight;
                prerequisiteItemIDs = prerequisiteIDs.ToList();
            }

            public WeightedItem(Item_Object itemObject, float itemWeight)
            {
                item = itemObject;
                itemID = itemObject.name;
                weight = itemWeight;
            }

            public WeightedItem(
                Item_Object itemObject,
                float itemWeight,
                List<string> prerequisiteIDs
            )
            {
                item = itemObject;
                itemID = itemObject.name;
                weight = itemWeight;
                prerequisiteItemIDs = new List<string>(prerequisiteIDs);
            }

            public bool IsTransmutation => prerequisiteItemIDs.Count > 0;
        }
    }
}
