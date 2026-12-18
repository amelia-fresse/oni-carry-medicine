using System.Collections.Generic;
using System.Runtime.Serialization;
using HarmonyLib;
using KSerialization;

namespace PersonalMedkit
{
    /// <summary>
    /// Colony-wide (per save) medkit defaults: what newly printed Duplicants start with. Edited from
    /// the Default row of the Consumables screen, like the vanilla food permissions. Stored on the
    /// SaveGame object, so each save has its own.
    /// </summary>
    [SerializationConfig(MemberSerialization.OptIn)]
    public class MedkitSettings : KMonoBehaviour
    {
        public static MedkitSettings Instance { get; private set; }

        [Serialize]
        private Dictionary<string, int> defaultTargets = new Dictionary<string, int>();

        [Serialize]
        private bool defaultDowntimeOnly = true;

        /// <summary>Defaults before the player changes anything: one of each curative, no boosters
        /// (boosters are re-taken as soon as their effect ends, which would drain stocks).</summary>
        public static int BuiltInDefault(string id)
        {
            return id == BasicCureConfig.ID || id == AntihistamineConfig.ID ? 1 : 0;
        }

        public static int DefaultTarget(Tag tag)
        {
            if (Instance != null && Instance.defaultTargets != null && Instance.defaultTargets.TryGetValue(tag.Name, out int value))
                return value;
            return BuiltInDefault(tag.Name);
        }

        public static void SetDefaultTarget(Tag tag, int value)
        {
            if (Instance == null)
                return;
            Instance.defaultTargets[tag.Name] = MedkitLoadout.Clamp(value);
        }

        public static bool DefaultDowntimeOnly
        {
            get => Instance == null || Instance.defaultDowntimeOnly;
            set
            {
                if (Instance != null)
                    Instance.defaultDowntimeOnly = value;
            }
        }

        protected override void OnPrefabInit()
        {
            base.OnPrefabInit();
            Instance = this;
        }

        protected override void OnCleanUp()
        {
            if (Instance == this)
                Instance = null;
            base.OnCleanUp();
        }

        [OnDeserialized]
        private void OnDeserialized()
        {
            if (defaultTargets == null)
                defaultTargets = new Dictionary<string, int>();
        }
    }

    [HarmonyPatch(typeof(SaveGame), "OnPrefabInit")]
    public static class SaveGame_OnPrefabInit_Patch
    {
        public static void Postfix(SaveGame __instance) => __instance.gameObject.AddOrGet<MedkitSettings>();
    }
}
