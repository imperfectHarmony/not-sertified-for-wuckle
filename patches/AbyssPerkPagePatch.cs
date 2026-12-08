using HarmonyLib;
using UnityEngine;

namespace NefariousWuckleMod.Patches
{
    public static class AbyssPerkPagePatch
    {
        static bool enabled = NefariousPlugin.AbyssPerkPage.Value;

        [HarmonyPatch(typeof(OS_Filesystem), "Initialize")]
        private static class AbyssInitPatch
        {
            private static void Postfix(OS_Filesystem __instance, OS_Manager o)
            {
                Debug.Log("[NefariousWuckleMod] [AbyssPerkPage] Initialize postfix starting...");

                if (!enabled)
                {
                    Debug.Log(
                        "[NefariousWuckleMod] [AbyssPerkPage] Config option disabled, leaving..."
                    );
                    return;
                }

                Debug.Log(
                    "[NefariousWuckleMod] [AbyssPerkPage] Config option enabled, continuing."
                );

                Debug.Log("[NefariousWuckleMod] [AbyssPerkPage] Filesystem: " + __instance);
                Debug.Log("[NefariousWuckleMod] [AbyssPerkPage] Desktop: " + __instance.desktop);
                Debug.Log("[NefariousWuckleMod] [AbyssPerkPage] Manager: " + o);
                Debug.Log(
                    "[NefariousWuckleMod] [AbyssPerkPage] World Interface: " + o.worldInterface
                );

                if (
                    o.worldInterface.gameObject.transform.parent.gameObject.name
                    != "Prop_UpgradeConsole_ScreenAndDisk Variant"
                )
                {
                    Debug.Log(
                        "[NefariousWuckleMod] [AbyssPerkPage] Not the right terminal, leaving..."
                    );
                    return;
                }

                foreach (var existing in __instance.desktop.subFiles)
                {
                    if (existing.name == "Perks & Upgrades")
                    {
                        Debug.Log(
                            "[NefariousWuckleMod] [AbyssPerkPage] Perk Page exists, leaving..."
                        );
                        return;
                    }
                }

                App_PerkPage? original = null;

                foreach (App_PerkPage page in Resources.FindObjectsOfTypeAll<App_PerkPage>())
                {
                    Debug.Log(
                        $"[NefariousWuckleMod] [AbyssPerkPage] {page.name} : {page.perkPageType}"
                    );
                    if (page.perkPageType == App_PerkPage.PerkPageType.regular)
                    {
                        original = page;
                        break;
                    }
                }

                if (original == null)
                {
                    Debug.LogWarning("[AbyssPerkPage] Unstable page prefab not found!");
                    return;
                }

                GameObject clone = UnityEngine.Object.Instantiate(original.gameObject);

                clone.name = "AbyssPerkPage";

                App_PerkPage perkPage = clone.GetComponent<App_PerkPage>();

                clone.AddComponent<AbyssPerkPageMarker>();

                perkPage.perkPageType = App_PerkPage.PerkPageType.regular;

                OS_Filesystem.FileInfo file = new OS_Filesystem.FileInfo
                {
                    name = "Perks & Upgrades",
                    type = OS_Filesystem.FileInfo.fileType.program,
                    useCustomFiletype = true,
                    position = new Vector2(-150f, -200f),
                    windowAsset = clone.GetComponent<OS_Window>(),
                    data = "",
                };

                OS_Filesystem.IconType icon = __instance.GetIcon("document");

                file.icon = icon.icon;
                file.openIcon = icon.openIcon;

                __instance.CreateFile(file, __instance.desktop);

                Debug.Log("[NefariousWuckleMod] [AbyssPerkPage] Finished");
            }
        }

        [HarmonyPatch(typeof(App_PerkPage), "PurchaseSelected")]
        public static class AbyssPerkPurchasePatch
        {
            [HarmonyPrefix]
            private static void Prefix(
                App_PerkPage __instance,
                out App_PerkPage.PerkPageType __state
            )
            {
                __state = __instance.perkPageType;

                if (__instance.GetComponent<AbyssPerkPageMarker>() != null)
                {
                    Debug.Log(
                        "[NefariousWuckleMod] [AbyssPerkPage] Switching to unstable purchase sequence."
                    );

                    __instance.perkPageType = App_PerkPage.PerkPageType.unstable;
                }
            }

            private static void Postfix(App_PerkPage __instance, App_PerkPage.PerkPageType __state)
            {
                if (__instance.GetComponent<AbyssPerkPageMarker>() != null)
                {
                    __instance.perkPageType = __state;
                }
            }
        }
    }

    public class AbyssPerkPageMarker : MonoBehaviour { }
}
