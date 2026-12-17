using HarmonyLib;
using UnityEngine;

namespace PersonalMedkit
{
    /// <summary>Adds the mod's components to Duplicant prefabs.</summary>
    public static class MedkitSetup
    {
        /// <summary>Live Duplicants (standard and bionic). Called after the vanilla prefab is built, so
        /// the medkit is added after every vanilla Storage.</summary>
        public static void ConfigureMinion(GameObject go)
        {
            MedkitStorage.AddTo(go);
            go.AddOrGet<MedkitLoadout>();
            go.AddOrGet<MedkitStoredMinionExtension>();
            go.AddOrGet<MedkitStatus>();
            go.AddOrGetDef<MedkitUseMonitor.Def>();
            go.AddOrGetDef<MedkitRestockMonitor.Def>();
        }

        /// <summary>StoredMinionIdentity objects (Duplicants stored in a module).</summary>
        public static void ConfigureStoredMinion(GameObject go)
        {
            var storage = MedkitStorage.AddTo(go);
            storage.deleteContentsOnDestroy = true;
            go.AddOrGet<MedkitLoadout>();
        }
    }

    [HarmonyPatch(typeof(MinionConfig), nameof(MinionConfig.CreatePrefab))]
    public static class MinionConfig_CreatePrefab_Patch
    {
        public static void Postfix(GameObject __result) => MedkitSetup.ConfigureMinion(__result);
    }

    [HarmonyPatch(typeof(BionicMinionConfig), nameof(BionicMinionConfig.CreatePrefab))]
    public static class BionicMinionConfig_CreatePrefab_Patch
    {
        public static void Postfix(GameObject __result) => MedkitSetup.ConfigureMinion(__result);
    }

    /// <summary>
    /// Vanilla only adds the bionic extension storages to stored minions (and none at all without
    /// the Bionic Booster Pack). Runs per instance, before the save data is applied.
    /// </summary>
    [HarmonyPatch(typeof(StoredMinionConfig), nameof(StoredMinionConfig.OnPrefabInit))]
    public static class StoredMinionConfig_OnPrefabInit_Patch
    {
        public static void Postfix(GameObject go) => MedkitSetup.ConfigureStoredMinion(go);
    }

    /// <summary>Stored minions live at the map origin: delete their pills instead of dropping them there.</summary>
    [HarmonyPatch(typeof(Storage), "OnQueueDestroyObject")]
    public static class Storage_OnQueueDestroyObject_Patch
    {
        public static void Prefix(Storage __instance)
        {
            if (__instance is MedkitStorage kit && kit.deleteContentsOnDestroy && kit.Count > 0)
                kit.DeleteContents();
        }
    }

    [HarmonyPatch(typeof(Game), "OnPrefabInit")]
    public static class Game_OnPrefabInit_Patch
    {
        public static void Postfix() => PersonalMedkitMod.ReloadSettings();
    }
}
