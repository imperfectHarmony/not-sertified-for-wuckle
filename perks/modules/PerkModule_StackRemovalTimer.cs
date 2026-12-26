using System;
using HarmonyLib;
using NefariousWuckleMod.Functions;
using UnityEngine;

namespace NefariousWuckleMod.Perks.Modules
{
    [Serializable]
    public class PerkModule_StackRemovalTimer : PerkModule
    {
        public enum StackTimerDisplayType
        {
            minutes,
            seconds,
            fuzzy,
            rough,
            meter,
            none,
        }

        public float duration = 120f;

        public StackTimerDisplayType removalTimerDisplayType = StackTimerDisplayType.rough;

        public bool playHalfTimerSound = true;
        public AudioClip? halfTimerSound;

        public bool playRemovalSound = true;
        public AudioClip? removalSound;

        public string removalTimerPrefix = "<size=1.0><color=#9c372f>";

        private List<float> stackTimers = new();
        private List<bool> halfwayTicks = new();

        private bool hasLoaded;

        private Perk? perk;

        public override void Initialize(Perk p, bool firstTime)
        {
            base.Initialize(p, firstTime);

            if (p == null)
                return;

            perk = p;

            if (halfTimerSound == null)
                halfTimerSound = UtilFunctions.FindAudioClip("perk_loss");

            if (removalSound == null)
                removalSound = UtilFunctions.FindAudioClip("player_injury_healed");

            if (!hasLoaded)
            {
                stackTimers.Clear();
                halfwayTicks.Clear();

                for (int i = 0; i < p.GetStackAmount(); i++)
                {
                    stackTimers.Add(duration);
                    halfwayTicks.Add(false);
                }
            }

            SynchronizeStacks();
        }

        public override void AddModule(int amount = 1, bool firstTime = true)
        {
            base.AddModule(amount, firstTime);

            for (int i = 0; i < amount; i++)
            {
                stackTimers.Add(duration);
                halfwayTicks.Add(false);
            }

            SynchronizeStacks();
        }

        public override void Update()
        {
            base.Update();

            if (perk == null || CL_GameManager.gMan == null || CL_GameManager.gMan.isPaused)
                return;

            SynchronizeStacks();

            ENT_Player player = ENT_Player.GetPlayer();

            if (player == null)
                return;

            if (removalTimerDisplayType == StackTimerDisplayType.meter)
            {
                if (stackTimers.Count > 0)
                {
                    float remaining = stackTimers.Min();

                    perk.SetBarValue(1f - Mathf.Clamp01(remaining / duration));
                }
                else
                {
                    perk.SetBarValue(1f);
                }
            }

            for (int i = stackTimers.Count - 1; i >= 0; i--)
            {
                stackTimers[i] -= Time.deltaTime;

                if (!halfwayTicks[i] && stackTimers[i] <= duration / 2f)
                {
                    halfwayTicks[i] = true;

                    if (playHalfTimerSound)
                    {
                        if (halfTimerSound == null)
                            ENT_Player.playerObject.clipHandler.PlaySound("perk:timerhalf");
                        else
                            AudioManager.PlayUISound(halfTimerSound);
                    }
                }

                if (stackTimers[i] > 0f)
                    continue;

                stackTimers.RemoveAt(i);
                halfwayTicks.RemoveAt(i);

                player.RemovePerk(perk, removeAll: false);

                if (playRemovalSound)
                {
                    if (removalSound != null)
                        AudioManager.PlayUISound(removalSound);
                    else
                        PlayDefaultSound("perk:loss");
                }
            }
        }

        private static void PlayDefaultSound(string sound)
        {
            if (ENT_Player.playerObject == null)
                return;

            if (ENT_Player.playerObject.clipHandler == null)
                return;

            ENT_Player.playerObject.clipHandler.PlaySound(sound);
        }

        private void SynchronizeStacks()
        {
            if (perk == null)
                return;

            while (halfwayTicks.Count > stackTimers.Count)
                halfwayTicks.RemoveAt(halfwayTicks.Count - 1);

            while (halfwayTicks.Count < stackTimers.Count)
                halfwayTicks.Add(false);

            int actualStacks = perk.GetStackAmount();

            while (stackTimers.Count > actualStacks)
            {
                stackTimers.RemoveAt(stackTimers.Count - 1);
                halfwayTicks.RemoveAt(halfwayTicks.Count - 1);
            }

            while (stackTimers.Count < actualStacks)
            {
                stackTimers.Add(duration);
                halfwayTicks.Add(false);
            }
        }

        public override List<string> GetSaveData()
        {
            List<string> data = new();

            data.Add(stackTimers.Count.ToString());

            for (int i = 0; i < stackTimers.Count; i++)
            {
                data.Add(
                    stackTimers[i].ToString(System.Globalization.CultureInfo.InvariantCulture)
                );

                data.Add(halfwayTicks[i] ? "1" : "0");
            }

            return data;
        }

        public override void LoadSaveData(PerkModule.PerkModuleSaveInfo m)
        {
            base.LoadSaveData(m);

            if (m.data == null || m.data.Count == 0)
                return;

            stackTimers.Clear();
            halfwayTicks.Clear();

            if (!int.TryParse(m.data[0], out int count))
                return;

            for (int i = 0; i < count; i++)
            {
                int timerIndex = 1 + i * 2;

                if (timerIndex + 1 >= m.data.Count)
                    break;

                if (
                    !float.TryParse(
                        m.data[timerIndex],
                        System.Globalization.NumberStyles.Float,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out float remaining
                    )
                )
                    continue;

                bool halfway = m.data[timerIndex + 1] == "1";

                stackTimers.Add(Mathf.Max(0f, remaining));
                halfwayTicks.Add(halfway);
            }

            hasLoaded = true;
        }

        public override string GetCounterString()
        {
            if (stackTimers.Count == 0)
                return "";

            float remaining = Mathf.Max(0f, stackTimers[0]);

            foreach (float timer in stackTimers)
                remaining = Mathf.Min(remaining, timer);

            if (removalTimerDisplayType == StackTimerDisplayType.minutes)
            {
                return removalTimerPrefix + TimeSpan.FromSeconds(remaining).ToString(@"mm\:ss");
            }

            if (removalTimerDisplayType == StackTimerDisplayType.seconds)
            {
                return removalTimerPrefix + Mathf.CeilToInt(remaining);
            }

            if (removalTimerDisplayType == StackTimerDisplayType.fuzzy)
            {
                if (remaining < 10f)
                    return removalTimerPrefix + "<10";
                if (remaining < 30f)
                    return removalTimerPrefix + "<30";
                if (remaining < 60f)
                    return removalTimerPrefix + "<60";

                return removalTimerPrefix + ">60";
            }

            if (removalTimerDisplayType == StackTimerDisplayType.rough)
            {
                if (remaining < 10f)
                    return removalTimerPrefix + "Soon";
                if (remaining < 30f)
                    return removalTimerPrefix + "A Bit";
                if (remaining < 60f)
                    return removalTimerPrefix + "A While";

                return removalTimerPrefix + "A Long Time";
            }

            if (removalTimerDisplayType == StackTimerDisplayType.meter)
                return "";

            return "";
        }
    }
}
