using DG.Tweening;
using TMPro;
using UnityEngine;

namespace NefariousWuckleMod.Functions
{
    public static class UtilFunctions
    {
        public static TMP_FontAsset GetFont(string name)
        {
            foreach (TMP_FontAsset font in Resources.FindObjectsOfTypeAll<TMP_FontAsset>())
            {
                if (font.name == name)
                    return font;
            }

            return TMP_Settings.defaultFontAsset;
        }

        public static Color Hex(string hex)
        {
            if (ColorUtility.TryParseHtmlString(hex, out Color color))
                return color;

            return Color.magenta;
        }

        public static AudioClip? FindAudioClip(string clipName)
        {
            foreach (AudioClip clip in Resources.FindObjectsOfTypeAll<AudioClip>())
            {
                if (clip != null && clip.name == clipName)
                    return clip;
            }

            Debug.LogWarning(
                $"[NefariousWuckleMod] [StackRemovalTimer] Could not find audio clip: {clipName}"
            );

            return null;
        }

        public static GameObject? SpawnParticle(
            string particlePath,
            Vector3 position,
            float emissionDuration = 5f
        )
        {
            Debug.Log(
                $"[NefariousWuckleMod] [ParticleSpawner] Attempting to spawn: {particlePath}"
            );

            ParticleSystem? particle = Resources
                .FindObjectsOfTypeAll<ParticleSystem>()
                .FirstOrDefault(p => p != null && GetPath(p.transform) == particlePath);

            if (particle == null)
            {
                Debug.LogWarning(
                    $"[NefariousWuckleMod] [ParticleSpawner] NOT FOUND: {particlePath}"
                );
                return null;
            }

            Debug.Log($"[NefariousWuckleMod] [ParticleSpawner] Found: {particle.name}");
            Debug.Log(
                $"[NefariousWuckleMod] [ParticleSpawner] Original active: {particle.gameObject.activeInHierarchy}"
            );

            GameObject instance = UnityEngine.Object.Instantiate(
                particle.gameObject,
                position,
                Quaternion.identity
            );

            instance.SetActive(true);

            ParticleSystem[] systems = instance.GetComponentsInChildren<ParticleSystem>(true);

            Debug.Log(
                $"[NefariousWuckleMod] [ParticleSpawner] Instantiated {systems.Length} particle systems."
            );

            foreach (ParticleSystem ps in systems)
            {
                ps.Play(true);
                Debug.Log($"[NefariousWuckleMod] [ParticleSpawner] Playing: {ps.name}");
            }

            DOVirtual.DelayedCall(emissionDuration, () =>
            {
                if (instance == null)
                    return;

                foreach (ParticleSystem ps in systems)
                {
                    if (ps != null)
                        ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                }

                DOVirtual.DelayedCall(5f, () =>
                {
                    if (instance != null)
                        UnityEngine.Object.Destroy(instance);
                });
            });

            return instance;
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
