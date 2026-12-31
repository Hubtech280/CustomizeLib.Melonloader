using HarmonyLib;
using UnityEngine;

namespace CustomizeLib.MelonLoader;

[HarmonyPatch(typeof(PlantCardPackageBuilder))]
public static class PlantCardPackageBuilderPatch
{
	[HarmonyPatch("Start")]
	[HarmonyPostfix]
	public static void PostStart(PlantCardPackageBuilder __instance)
	{
		// 4.3 has a native group builder and searchable 63-card pages.
        // Register mod plants in that system, not a clone of its live grid.
        try
        {
            const string group = "Mods";
            if (__instance.groups != null && !__instance.groups.ContainsKey(group))
            {
                var custom = new Il2CppSystem.Collections.Generic.List<PlantType>();
                var seen = new System.Collections.Generic.HashSet<PlantType>();
                foreach (var type in SelectCustomPlants.GetPlants())
                    if (seen.Add(type)) custom.Add(type);
                if (custom.Count > 0)
                {
                    __instance.RegisterGroup(group, custom);
                    if (__instance.groups.ContainsKey(group) && __instance.currentGroup != group)
                        __instance.groups[group].gameObject.SetActive(false);
                    CustomCore.CLogger.LogInfo("[4.3] Native Mods sandbox category registered: " + custom.Count);
                }
            }
        }
        catch (System.Exception exception)
        {
            CustomCore.CLogger.LogWarning("[4.3] Sandbox Mods category registration: " + exception);
        }
		PatchMgr.ShowCustomCards((MonoBehaviour)(object)__instance);
	}
}
